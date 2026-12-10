using Sharp3d.Api.Models;

namespace Sharp3d.Api.Infrastructure;

/// <summary>
/// 🎬 Renders wireframes with the genuine Sharp3d core: the core's <see cref="Vector3"/> does the maths,
/// <see cref="Mesh"/> holds the vertices, a core <see cref="DepthBuffer"/> handles occlusion and every pixel
/// lands in a core <see cref="FrameBuffer"/>. 💯
/// The core's own <see cref="WireframeEngine"/> keeps its buffers private and its DrawLine/ProjectTo2D are still
/// empty, so this class drives the core primitives directly (respectfully, without changing a line of the core 🙏).
/// </summary>
public sealed class CoreWireframeRenderer
{
    // 🎥 The camera sits this far from the mesh centre (meshes are scaled to radius 1)
    private const float CameraDistance = 3.2f;
    // 🔍 Focal length relative to the smaller frame side, so a radius-1 mesh fills about 90% of the frame
    private const float FocalLengthFactor = 1.45f;
    private const byte Opaque = 255;

    // 🎨 Depth-based colour gradient: near edges glow white-cyan, far edges fade to violet ✨
    private static readonly (byte R, byte G, byte B) NearColor = (240, 250, 255);
    private static readonly (byte R, byte G, byte B) FarColor = (120, 60, 200);

    /// <summary>🖼️ The rendered frame buffer, plus statistics for our analytics dashboard 📊.</summary>
    public sealed record CoreFrame(FrameBuffer FrameBuffer, int VerticesProjected, int EdgesDrawn, int PixelsLit);

    /// <summary>🚀 Renders the mesh, rotated by the given angles, into a fresh core frame buffer.</summary>
    public CoreFrame Render(CreateMeshRequestDto meshRequest, int width, int height, float rotationXDegrees,
        float rotationYDegrees)
    {
        var mesh = new Mesh(meshRequest.Vertices.Select(v => new Vector3(v.X, v.Y, v.Z)).ToArray(),
            meshRequest.Edges.Select(e => new Edge(e.From, e.To)).ToArray());

        var frameBuffer = new FrameBuffer(width, height);
        var depthBuffer = new DepthBuffer(width, height);
        frameBuffer.Clear();
        depthBuffer.Clear();

        var projected = ProjectVertices(mesh, width, height, rotationXDegrees, rotationYDegrees);
        var pixelsLit = 0;
        foreach (var edge in meshRequest.Edges)
        {
            pixelsLit += DrawLine(frameBuffer, depthBuffer, projected[edge.From], projected[edge.To]);
        }

        return new CoreFrame(frameBuffer, projected.Length, meshRequest.Edges.Length, pixelsLit);
    }

    private readonly record struct ScreenPoint(float X, float Y, float Depth);

    private static ScreenPoint[] ProjectVertices(Mesh mesh, int width, int height, float rotationXDegrees,
        float rotationYDegrees)
    {
        var vertices = Enumerable.Range(0, mesh.CountVectors()).Select(mesh.GetVector).ToArray();

        // 🎯 Centre the mesh with the core's own + and / operators
        var centre = vertices.Aggregate(new Vector3(0, 0, 0), (sum, v) => sum + v) / vertices.Length;
        // 📏 Scale it to radius 1 with the core's own VectorGetLength
        var radius = vertices.Max(v => Vector3.VectorGetLength(v - centre));
        var scale = radius > 0 ? 1 / radius : 1;

        var (sinX, cosX) = MathF.SinCos(rotationXDegrees * MathF.PI / 180);
        var (sinY, cosY) = MathF.SinCos(rotationYDegrees * MathF.PI / 180);
        var focalLength = Math.Min(width, height) * FocalLengthFactor;

        return vertices.Select(vertex =>
        {
            var v = (vertex - centre) * scale;
            var turned = new Vector3(v.X * cosY + v.Z * sinY, v.Y, -v.X * sinY + v.Z * cosY);
            var tilted = new Vector3(turned.X, turned.Y * cosX - turned.Z * sinX, turned.Y * sinX + turned.Z * cosX);
            var depth = tilted.Z + CameraDistance;
            return new ScreenPoint(
                width / 2f + tilted.X * focalLength / depth,
                height / 2f - tilted.Y * focalLength / depth,
                depth);
        }).ToArray();
    }

    // ✏️ Draws a depth-tested line with a DDA, one core SetPixel at a time. Returns the pixels that won the depth test.
    private static int DrawLine(FrameBuffer frameBuffer, DepthBuffer depthBuffer, ScreenPoint from, ScreenPoint to)
    {
        var steps = (int)MathF.Ceiling(MathF.Max(MathF.Abs(to.X - from.X), MathF.Abs(to.Y - from.Y)));
        var lit = 0;
        for (var i = 0; i <= steps; i++)
        {
            var t = steps == 0 ? 0 : (float)i / steps;
            var x = (int)MathF.Round(from.X + (to.X - from.X) * t);
            var y = (int)MathF.Round(from.Y + (to.Y - from.Y) * t);
            var depth = from.Depth + (to.Depth - from.Depth) * t;
            if (!depthBuffer.IsInside(x, y) || depth >= depthBuffer.GetDepth(x, y)) continue;

            depthBuffer.SetDepth(x, y, depth);
            var (r, g, b) = DepthColor(depth);
            frameBuffer.SetPixel(x, y, r, g, b, Opaque);
            lit++;
        }
        return lit;
    }

    private static (byte R, byte G, byte B) DepthColor(float depth)
    {
        // 🌈 0 at the nearest possible point (radius 1 towards the camera), 1 at the farthest
        var t = Math.Clamp((depth - (CameraDistance - 1)) / 2, 0, 1);
        return (Lerp(NearColor.R, FarColor.R, t), Lerp(NearColor.G, FarColor.G, t), Lerp(NearColor.B, FarColor.B, t));
    }

    private static byte Lerp(byte near, byte far, float t) => (byte)MathF.Round(near + (far - near) * t);
}

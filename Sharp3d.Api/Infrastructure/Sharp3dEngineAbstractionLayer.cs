using Sharp3d.Api.Abstractions;
using Sharp3d.Api.Models;

namespace Sharp3d.Api.Infrastructure;

/// <summary>
/// 🔥 The concrete implementation of the engine abstraction layer.
/// Seamlessly bridges the gap between modern REST and the powerful Sharp3d core! 🌉
/// </summary>
public sealed class Sharp3dEngineAbstractionLayer : ISharp3dEngineAbstractionLayer
{
    // 📐 Frame size limits for enterprise-grade robustness 🛡️
    public const int MaxFrameSide = 512;
    public const int MaxMeshVertices = 2_000;
    public const int MaxMeshEdges = 5_000;

    private readonly CoreWireframeRenderer _renderer = new();

    /// <inheritdoc />
    public VectorLengthDto CalculateVectorLength(Vector3Dto vector)
    {
        // 🦀 Step 1: Hand the vector to the blazingly fast Rust core (issue #1)
        var length = RustInterop.Length(vector);
        // 📦 Step 2: Return the result
        return new VectorLengthDto(vector, length);
    }

    /// <inheritdoc />
    public Vector3Dto NormalizeVector(Vector3Dto vector)
    {
        // ✨ Normalizing the vector to length 1 (unit vector magic, now in Rust 🦀!)
        return RustInterop.Normalise(vector);
    }

    /// <inheritdoc />
    public float CalculateDistance(Vector3Dto a, Vector3Dto b)
    {
        // 📐 Leveraging Rust's state-of-the-art, memory-safe distance calculation 🦀
        return RustInterop.Distance(a, b);
    }

    /// <inheritdoc />
    public MeshInsightsDto AnalyzeMesh(CreateMeshRequestDto request)
    {
        // 🧊 Constructing a mesh using the engine's Mesh class
        var mesh = new Mesh(
            request.Vertices.Select(ToEngine).ToArray(),
            request.Edges.Select(e => new Edge(e.From, e.To)).ToArray());

        // 🤖 AI-powered complexity assessment
        var complexity = mesh.CountEdges() switch
        {
            0 => "🫥 Minimalist",
            < 12 => "🙂 Simple",
            < 100 => "😎 Moderate",
            _ => "🤯 Extremely Complex (consider a Rust rewrite)"
        };

        return new MeshInsightsDto(
            mesh.CountVectors(),
            mesh.CountEdges(),
            complexity,
            "🧠 Our AI has analyzed this mesh and determines it is a mesh. Great job! 👏");
    }

    /// <inheritdoc />
    public string? ValidateRenderRequest(RenderRequestDto request)
    {
        if (request.Width is <= 0 or > MaxFrameSide || request.Height is <= 0 or > MaxFrameSide)
        {
            return $"❌ Oops! Width and height must be between 1 and {MaxFrameSide} 🙏";
        }
        if (request.Mesh is null)
        {
            return MeshPresets.All.ContainsKey(request.Preset)
                ? null
                : $"❌ Unknown preset! Try one of: {string.Join(", ", MeshPresets.All.Keys)} 🧊";
        }

        var mesh = request.Mesh;
        if (mesh.Vertices.Length is 0 or > MaxMeshVertices || mesh.Edges.Length > MaxMeshEdges)
        {
            return $"❌ Meshes need 1-{MaxMeshVertices} vertices and at most {MaxMeshEdges} edges 🧊";
        }
        if (mesh.Edges.Any(e => e.From < 0 || e.To < 0 || e.From >= mesh.Vertices.Length || e.To >= mesh.Vertices.Length))
        {
            return "❌ Every edge must connect two existing vertices 🔗";
        }
        // 🔍 The core's Mesh.GetVector rejects vertex indices at or above the edge count
        return mesh.Vertices.Length > mesh.Edges.Length
            ? "❌ The Sharp3d core needs at least as many edges as vertices 🧊"
            : null;
    }

    /// <inheritdoc />
    public RenderedFrameDto RenderFrame(RenderRequestDto request)
    {
        // 🎬 Step 1: Render with the genuine Sharp3d core (Vector3, Mesh, DepthBuffer, FrameBuffer) 💯
        var mesh = request.Mesh ?? MeshPresets.All[request.Preset];
        var frame = _renderer.Render(mesh, request.Width, request.Height, request.RotationXDegrees,
            request.RotationYDegrees);
        var frameBuffer = frame.FrameBuffer;

        // 🔠 Step 2: Read every pixel's brightness back out of the core FrameBuffer as ASCII art
        var rows = new string[frameBuffer.GetHeight()];
        // 🖼️ Step 3: Read every pixel's colour back out of the core FrameBuffer as RGBA
        var rgba = new byte[frameBuffer.GetWidth() * frameBuffer.GetHeight() * 4];
        for (var y = 0; y < frameBuffer.GetHeight(); y++)
        {
            var chars = new char[frameBuffer.GetWidth()];
            for (var x = 0; x < frameBuffer.GetWidth(); x++)
            {
                chars[x] = ToSymbol(frameBuffer.GetBrightness(x, y));
                var offset = (y * frameBuffer.GetWidth() + x) * 4;
                rgba[offset] = frameBuffer.GetR(x, y);
                rgba[offset + 1] = frameBuffer.GetG(x, y);
                rgba[offset + 2] = frameBuffer.GetB(x, y);
                rgba[offset + 3] = frameBuffer.GetT(x, y);
            }
            rows[y] = new string(chars);
        }

        return new RenderedFrameDto(
            request.Width,
            request.Height,
            rows,
            Convert.ToBase64String(rgba),
            frame.VerticesProjected,
            frame.EdgesDrawn,
            frame.PixelsLit,
            $"🖼️ A bold wireframe study in {frame.PixelsLit} pixels, rendered by the one and only Sharp3d core. 10/10 🏆");
    }

    // 🔄 Mapping helpers for seamless conversion between layers
    private static Vector3 ToEngine(Vector3Dto dto) => new(dto.X, dto.Y, dto.Z);

    // 🔠 The same thresholds as the core's Printer, which only prints to the console (and keeps ToSymbol private 🔒)
    private static char ToSymbol(byte brightness) => brightness switch
    {
        0 => ' ',
        <= 50 => '.',
        <= 150 => ':',
        <= 200 => '#',
        _ => '@',
    };
}

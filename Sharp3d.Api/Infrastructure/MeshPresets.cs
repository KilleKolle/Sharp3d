using Sharp3d.Api.Models;

namespace Sharp3d.Api.Infrastructure;

/// <summary>
/// 🧊 A curated library of premium, hand-crafted meshes for the Sharp3d core to render. 🎨
/// Edges are kept next to the core <see cref="Mesh"/> because the core's <see cref="Edge"/> keeps its vertex ids private 🔒.
/// </summary>
public static class MeshPresets
{
    // ⚠️ Declared first: static fields initialise in order, and the presets below need it
    private static readonly (int From, int To)[] CubeEdges =
    [
        (0, 1), (1, 3), (3, 2), (2, 0),
        (4, 5), (5, 7), (7, 6), (6, 4),
        (0, 4), (1, 5), (2, 6), (3, 7),
    ];

    /// <summary>📋 Every preset by name, for blazingly fast O(1) lookup ⚡.</summary>
    public static readonly IReadOnlyDictionary<string, CreateMeshRequestDto> All = new Dictionary<string, CreateMeshRequestDto>
    {
        ["cube"] = Cube(1f, 0),
        ["pyramid"] = Pyramid(),
        ["octahedron"] = Octahedron(),
        ["tesseract"] = Tesseract(),
    };

    private static CreateMeshRequestDto Cube(float halfSize, int indexOffset)
    {
        var vertices = new List<Vector3Dto>();
        for (var i = 0; i < 8; i++)
        {
            vertices.Add(new Vector3Dto(
                (i & 1) == 0 ? -halfSize : halfSize,
                (i & 2) == 0 ? -halfSize : halfSize,
                (i & 4) == 0 ? -halfSize : halfSize));
        }
        var edges = CubeEdges.Select(e => new EdgeDto(e.From + indexOffset, e.To + indexOffset)).ToArray();
        return new CreateMeshRequestDto([.. vertices], edges);
    }

    // 🔺 The core's Mesh.GetVector only accepts indices below the edge count, so every preset has at least
    // as many edges as vertices (8 edges for 5 vertices here) ✅
    private static CreateMeshRequestDto Pyramid() => new(
        [new(-1, -1, -1), new(1, -1, -1), new(1, -1, 1), new(-1, -1, 1), new(0, 1, 0)],
        [new(0, 1), new(1, 2), new(2, 3), new(3, 0), new(0, 4), new(1, 4), new(2, 4), new(3, 4)]);

    private static CreateMeshRequestDto Octahedron()
    {
        Vector3Dto[] vertices = [new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1)];
        var edges = new List<EdgeDto>();
        for (var a = 0; a < vertices.Length; a++)
        {
            for (var b = a + 1; b < vertices.Length; b++)
            {
                // 📐 Opposite vertices (a pair along one axis) are not connected
                if (a / 2 != b / 2) edges.Add(new EdgeDto(a, b));
            }
        }
        return new CreateMeshRequestDto(vertices, [.. edges]);
    }

    // 🌌 A 4D hypercube, projected into 3D. Have you tried thinking in 4D? 🤖
    private static CreateMeshRequestDto Tesseract()
    {
        var outer = Cube(1f, 0);
        var inner = Cube(0.5f, 8);
        var connectors = Enumerable.Range(0, 8).Select(i => new EdgeDto(i, i + 8));
        return new CreateMeshRequestDto(
            [.. outer.Vertices, .. inner.Vertices],
            [.. outer.Edges, .. inner.Edges, .. connectors]);
    }
}

namespace Sharp3d.Api.Models;

// 📐 Data Transfer Objects (DTOs) for transferring data. They transfer data! 🚚

/// <summary>📍 Represents a 3D vector in 3D space (three dimensions!).</summary>
public sealed record Vector3Dto(float X, float Y, float Z);

/// <summary>🔗 Represents an edge connecting two vectors. Connections matter! 🤝</summary>
public sealed record EdgeDto(int From, int To);

/// <summary>🧊 Request to create a mesh with vertices and edges.</summary>
public sealed record CreateMeshRequestDto(Vector3Dto[] Vertices, EdgeDto[] Edges);

/// <summary>📊 Comprehensive insights about a mesh.</summary>
public sealed record MeshInsightsDto(int VertexCount, int EdgeCount, string Complexity, string AiAssessment);

/// <summary>📏 Result of a length calculation.</summary>
public sealed record VectorLengthDto(Vector3Dto Vector, float Length);

/// <summary>🧮 Request to compute the distance between two vectors.</summary>
public sealed record DistanceRequestDto(Vector3Dto A, Vector3Dto B);

/// <summary>
/// 🖼️ Request to render a frame with the Sharp3d core. Pick a preset or bring your own mesh (it wins if both are set).
/// </summary>
public sealed record RenderRequestDto(
    int Width = 64,
    int Height = 32,
    string Preset = "cube",
    float RotationXDegrees = 25,
    float RotationYDegrees = 35,
    CreateMeshRequestDto? Mesh = null);

/// <summary>🎨 A beautifully rendered frame: ASCII art and raw RGBA pixels, straight out of the core FrameBuffer.</summary>
public sealed record RenderedFrameDto(
    int Width,
    int Height,
    string[] AsciiArt,
    string RgbaBase64,
    int VerticesProjected,
    int EdgesDrawn,
    int PixelsLit,
    string ArtisticInterpretation);

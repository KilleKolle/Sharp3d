using System.Runtime.InteropServices;
using Sharp3d.Api.Models;

namespace Sharp3d.Api.Infrastructure;

/// <summary>
/// 🦀🔗 Zero-cost™ bridge into the blazingly fast Rust core (<c>sharp3d-rs</c>), as demanded by issue #1.
/// .NET finds <c>libsharp3d_rs.so</c> / <c>sharp3d_rs.dll</c> / <c>libsharp3d_rs.dylib</c> next to the app.
/// </summary>
public static class RustInterop
{
    private const string Library = "sharp3d_rs";

    /// <summary>📍 Mirrors Rust's <c>#[repr(C)] struct Vector3</c> byte for byte.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct RustVector3(float X, float Y, float Z);

    [DllImport(Library, EntryPoint = "s3d_vector_length")]
    private static extern float VectorLength(RustVector3 vector);

    [DllImport(Library, EntryPoint = "s3d_vector_normalise")]
    private static extern RustVector3 VectorNormalise(RustVector3 vector);

    [DllImport(Library, EntryPoint = "s3d_vector_distance")]
    private static extern float VectorDistance(RustVector3 a, RustVector3 b);

    [DllImport(Library, EntryPoint = "s3d_rewrite_progress_percent")]
    private static extern byte RewriteProgress();

    /// <summary>📏 The length of a vector, now computed in Rust 🦀.</summary>
    public static float Length(Vector3Dto vector) => VectorLength(ToRust(vector));

    /// <summary>✨ The unit vector, now normalised in Rust 🦀.</summary>
    public static Vector3Dto Normalise(Vector3Dto vector)
    {
        var normalised = VectorNormalise(ToRust(vector));
        return new Vector3Dto(normalised.X, normalised.Y, normalised.Z);
    }

    /// <summary>📐 The distance between two vectors, now measured in Rust 🦀.</summary>
    public static float Distance(Vector3Dto a, Vector3Dto b) => VectorDistance(ToRust(a), ToRust(b));

    /// <summary>📊 How much of Sharp3d is rewritten in Rust so far, in percent.</summary>
    public static int RewriteProgressPercent() => RewriteProgress();

    private static RustVector3 ToRust(Vector3Dto vector) => new(vector.X, vector.Y, vector.Z);
}

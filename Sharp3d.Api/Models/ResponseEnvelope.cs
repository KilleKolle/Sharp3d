namespace Sharp3d.Api.Models;

/// <summary>
/// 📦 A robust, scalable, enterprise-grade response envelope that wraps every response.
/// This ensures a consistent and delightful developer experience across all endpoints! ✨
/// </summary>
/// <typeparam name="T">The type of the data (this is generic for maximum flexibility 💪)</typeparam>
public sealed record ResponseEnvelope<T>(
    bool Success,
    T? Data,
    string Message,
    DateTimeOffset Timestamp,
    string PoweredBy,
    int SynergyLevel)
{
    /// <summary>✅ Creates a successful response. Success! 🎉</summary>
    public static ResponseEnvelope<T> Ok(T data, int synergyLevel, string message = "✅ Operation completed successfully! 🎉") =>
        new(true, data, message, DateTimeOffset.UtcNow, "Sharp3d AI-Powered Engine 🤖✨", synergyLevel);
}

using Sharp3d.Api.Models;

namespace Sharp3d.Api.Infrastructure;

/// <summary>
/// 💡 AI-Powered Motivation as a Service (MaaS)™.
/// Because developer wellbeing is a first-class concern in modern 3D engines. 🧘
/// </summary>
public sealed class MotivationService
{
    // 📈 Inspiration is always maximized, just like synergy
    private const int MaximumInspiration = 100;

    private static readonly (string Quote, string Author)[] Quotes =
    [
        ("🚀 A wireframe is just a mesh that believes in itself.", "AI 🤖"),
        ("🌍 The World class is empty, but your potential is not.", "AI 🤖"),
        ("📐 Normalise your vectors, not your dreams.", "AI 🤖"),
        ("🦀 Every great C# engine is just a Rust engine waiting to happen.", "Issue #1"),
        ("🖼️ An empty frame buffer is a canvas of infinite possibility.", "AI 🤖"),
        ("💯 Synergy is not a number. It is 100.", "Quantum Synergy Middleware™"),
    ];

    /// <summary>🎲 Generates a motivational quote using advanced randomness algorithms.</summary>
    public MotivationDto GetMotivation()
    {
        var (quote, author) = Quotes[Random.Shared.Next(Quotes.Length)];
        return new MotivationDto(quote, author, MaximumInspiration);
    }
}

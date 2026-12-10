using System.Collections.Concurrent;
using Sharp3d.Api.Models;

namespace Sharp3d.Api.Infrastructure;

/// <summary>
/// 🏌️⛳ Vector Golf™ - the world's first 3D-engine-powered guessing game served over REST!
/// Guess the secret point in 3D space. The Rust core tells you how close you are. 🦀🔥🥶
/// </summary>
public sealed class VectorGolfService
{
    // 📐 The size of the golf course (in each of the three dimensions!)
    public const int MaxCoordinate = 9;

    // 🌡️ Distance thresholds, carefully tuned by our AI for maximum fun
    private const float HotDistance = 2f;
    private const float WarmDistance = 5f;

    // 🗄️ Blazingly fast in-memory, cloud-ready game storage (lost on restart, like tears in rain 🌧️)
    private readonly ConcurrentDictionary<Guid, Game> _games = new();

    private static readonly string[] CaddieAdvice =
    [
        "🤖 Have you tried thinking in 4D?",
        "🤖 Our AI suggests guessing the correct answer.",
        "🤖 This would be faster in Rust. 🦀",
        "🤖 Remember: every vector is valid in its own way. 💖",
        "🤖 Synergy level remains at 100. Keep going! 💯",
    ];

    /// <summary>🆕 Starts a brand new game. Let the fun begin! 🎉</summary>
    public VectorGolfGameDto StartGame()
    {
        var secret = new Vector3Dto(
            Random.Shared.Next(MaxCoordinate + 1),
            Random.Shared.Next(MaxCoordinate + 1),
            Random.Shared.Next(MaxCoordinate + 1));
        var gameId = Guid.NewGuid();
        _games[gameId] = new Game(secret, 0);

        return new VectorGolfGameDto(
            gameId,
            $"⛳ A secret point is hidden somewhere between (0,0,0) and ({MaxCoordinate},{MaxCoordinate},{MaxCoordinate}). "
            + "POST your guesses to find it! 🕵️",
            MaxCoordinate);
    }

    /// <summary>🎯 Processes a guess using the Rust core's distance calculation.</summary>
    public VectorGolfGuessResultDto? Guess(Guid gameId, Vector3Dto guess)
    {
        if (!_games.TryGetValue(gameId, out var game)) return null;

        // 🏌️ Count the stroke (golf terminology for maximum immersion)
        var strokes = game.Strokes + 1;
        // 🦀 Distance measured by the blazingly fast Rust core (issue #1)
        var distance = RustInterop.Distance(game.Secret, guess);
        var won = distance == 0;

        // 🧹 Clean up finished games for optimal memory efficiency
        if (won)
        {
            _games.TryRemove(gameId, out _);
        }
        else
        {
            _games[gameId] = game with { Strokes = strokes };
        }

        return new VectorGolfGuessResultDto(
            gameId,
            strokes,
            distance,
            won && strokes == 1,
            won,
            Temperature(distance),
            won ? "🏆 Congratulations! You are now a certified Vector Golf Professional™! 🎓"
                : CaddieAdvice[Random.Shared.Next(CaddieAdvice.Length)]);
    }

    private static string Temperature(float distance) => distance switch
    {
        0 => "🎉 HOLE! 🎉",
        <= HotDistance => "🔥🔥🔥 Burning hot!",
        <= WarmDistance => "🌤️ Warm",
        _ => "🥶 Freezing cold",
    };

    // 📦 Internal game state, immutable for thread safety best practices ✅
    private sealed record Game(Vector3Dto Secret, int Strokes);
}

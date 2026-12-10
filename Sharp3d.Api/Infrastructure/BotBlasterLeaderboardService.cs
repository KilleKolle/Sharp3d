using Sharp3d.Api.Models;

namespace Sharp3d.Api.Infrastructure;

/// <summary>
/// 🏆 Global leaderboard for Bot Blaster 3000™. Web-scale, in-memory, and blazingly fast 🚀
/// (resets on restart, which keeps the competition fresh 🌱).
/// </summary>
public sealed class BotBlasterLeaderboardService
{
    // 🥇 Only the elite make the board
    public const int LeaderboardSize = 10;
    public const int MaxNameLength = 20;
    public const int MaxScore = 10_000_000;

    private readonly Lock _lock = new();
    private readonly List<LeaderboardEntryDto> _entries = [];

    /// <summary>📋 Returns the current leaderboard, sorted by greatness.</summary>
    public LeaderboardEntryDto[] GetLeaderboard()
    {
        lock (_lock)
        {
            return [.. _entries];
        }
    }

    /// <summary>📨 Submits a score. Returns null when the submission fails our robust validation 🛡️.</summary>
    public SubmitScoreResultDto? Submit(SubmitScoreRequestDto request)
    {
        var name = request.Name?.Trim() ?? "";
        if (name.Length is 0 or > MaxNameLength || request.Score is < 0 or > MaxScore || request.Wave < 1
            || request.BotsDestroyed < 0)
        {
            return null;
        }

        lock (_lock)
        {
            // 🧮 Rank = everyone strictly better than you, plus one (ties favour the newcomer 🤝)
            var rank = _entries.Count(e => e.Score > request.Score) + 1;
            var entry = new LeaderboardEntryDto(rank, name, request.Score, request.Wave, request.BotsDestroyed,
                DateTimeOffset.UtcNow);
            _entries.Insert(rank - 1, entry);
            if (_entries.Count > LeaderboardSize) _entries.RemoveAt(_entries.Count - 1);
            for (var i = 0; i < _entries.Count; i++)
            {
                _entries[i] = _entries[i] with { Rank = i + 1 };
            }

            return new SubmitScoreResultDto(rank, Commentary(rank), [.. _entries]);
        }
    }

    // 🤖 Our AI analyses your performance with state-of-the-art sentiment generation
    private static string Commentary(int rank) => rank switch
    {
        1 => "🤖 NEW WORLD RECORD! The bots have filed a formal complaint. 🏆",
        <= 3 => "🤖 Podium finish! The bots respect you now. 🥉",
        <= LeaderboardSize => "🤖 You made the leaderboard! Synergy increased to 100. 💯",
        _ => "🤖 Not on the board this time. Have you considered a Rust rewrite? 🦀",
    };
}

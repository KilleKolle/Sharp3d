namespace Sharp3d.Api.Models;

// 🤖🔫 DTOs for the Bot Blaster 3000™ competitive esports platform 🏆

/// <summary>📨 A score submission from a legendary bot blaster.</summary>
public sealed record SubmitScoreRequestDto(string Name, int Score, int Wave, int BotsDestroyed);

/// <summary>🥇 A single entry on the global leaderboard.</summary>
public sealed record LeaderboardEntryDto(int Rank, string Name, int Score, int Wave, int BotsDestroyed, DateTimeOffset AchievedAt);

/// <summary>📊 The result of a score submission, with AI-powered feedback.</summary>
public sealed record SubmitScoreResultDto(int Rank, string AiCommentary, LeaderboardEntryDto[] Leaderboard);

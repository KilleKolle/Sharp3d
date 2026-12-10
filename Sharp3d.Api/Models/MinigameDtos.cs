namespace Sharp3d.Api.Models;

// 🎮 DTOs for the next-generation gamification layer. Engagement is key! 🔑

/// <summary>🏌️ A freshly started round of Vector Golf.</summary>
public sealed record VectorGolfGameDto(Guid GameId, string Instructions, int MaxCoordinate);

/// <summary>🎯 The result of a guess. Every guess is a learning opportunity! 📚</summary>
public sealed record VectorGolfGuessResultDto(
    Guid GameId,
    int Strokes,
    float Distance,
    bool HoleInOne,
    bool Won,
    string Temperature,
    string AiCaddieAdvice);

/// <summary>💡 A motivational message, generated with cutting-edge randomness.</summary>
public sealed record MotivationDto(string Quote, string Author, int InspirationLevel);

using Sharp3d.Api.Abstractions;
using Sharp3d.Api.Infrastructure;
using Sharp3d.Api.Models;

namespace Sharp3d.Api.Endpoints;

/// <summary>🗺️ Extension methods that map our world-class endpoints.</summary>
public static class EndpointMappingExtensions
{
    // 🔢 API versioning for future-proof scalability
    private const string ApiPrefix = "/api/v1";

    /// <summary>❤️ Health check endpoints to ensure the engine is alive and thriving.</summary>
    public static void MapHealthEndpoints(this WebApplication app)
    {
        app.MapGet($"{ApiPrefix}/health", (ISynergyCalculationService synergy) =>
            ResponseEnvelope<string>.Ok("🚀 BLAZINGLY OPERATIONAL 🔥", synergy.CalculateSynergy()));
    }

    /// <summary>📐 Vector endpoints, exposing the engine's powerful linear algebra capabilities.</summary>
    public static void MapVectorEndpoints(this WebApplication app)
    {
        var vectors = app.MapGroup($"{ApiPrefix}/vectors");

        vectors.MapPost("/length", (Vector3Dto vector, IEngineAbstractionLayerFactoryProvider provider,
                ISynergyCalculationService synergy) =>
            ResponseEnvelope<VectorLengthDto>.Ok(
                Engine(provider).CalculateVectorLength(vector), synergy.CalculateSynergy()));

        vectors.MapPost("/normalize", (Vector3Dto vector, IEngineAbstractionLayerFactoryProvider provider,
                ISynergyCalculationService synergy) =>
            ResponseEnvelope<Vector3Dto>.Ok(
                Engine(provider).NormalizeVector(vector), synergy.CalculateSynergy()));

        vectors.MapPost("/distance", (DistanceRequestDto request, IEngineAbstractionLayerFactoryProvider provider,
                ISynergyCalculationService synergy) =>
            ResponseEnvelope<float>.Ok(
                Engine(provider).CalculateDistance(request.A, request.B), synergy.CalculateSynergy()));
    }

    /// <summary>🧊 Mesh endpoints for next-generation geometry management.</summary>
    public static void MapMeshEndpoints(this WebApplication app)
    {
        app.MapPost($"{ApiPrefix}/meshes/analyze", (CreateMeshRequestDto request,
                IEngineAbstractionLayerFactoryProvider provider, ISynergyCalculationService synergy) =>
            ResponseEnvelope<MeshInsightsDto>.Ok(
                Engine(provider).AnalyzeMesh(request), synergy.CalculateSynergy()));
    }

    /// <summary>🎬 Render endpoints. Pixels, delivered over HTTP. The future is now. 🌐</summary>
    public static void MapRenderEndpoints(this WebApplication app)
    {
        app.MapPost($"{ApiPrefix}/frames/render", (RenderRequestDto request,
                IEngineAbstractionLayerFactoryProvider provider, ISynergyCalculationService synergy) =>
        {
            // 🛡️ Robust input validation for enterprise-grade security
            var engine = Engine(provider);
            var error = engine.ValidateRenderRequest(request);
            return error is null
                ? Results.Ok(ResponseEnvelope<RenderedFrameDto>.Ok(engine.RenderFrame(request), synergy.CalculateSynergy()))
                : Results.BadRequest(new { Message = error });
        });

        app.MapGet($"{ApiPrefix}/meshes/presets", (ISynergyCalculationService synergy) =>
            ResponseEnvelope<string[]>.Ok([.. MeshPresets.All.Keys], synergy.CalculateSynergy(),
                "🧊 Premium hand-crafted meshes, ready to render! ✨"));
    }

    /// <summary>☀️ Raytracing endpoints, as requested in issue #1. We need Raytracing now!</summary>
    public static void MapRaytracingEndpoints(this WebApplication app)
    {
        app.MapPost($"{ApiPrefix}/raytracing/render", () =>
            Results.Json(new
            {
                Success = false,
                Message = $"🔜 Raytracing is coming soon! The Rust rewrite is already {RustInterop.RewriteProgressPercent()}% done 🦀🚀",
                Eta = "Q3 (of some year) 📅",
            }, statusCode: StatusCodes.Status501NotImplemented));
    }

    // 🏭 Resolves the engine through the factory provider through the factory. Clean! ✨
    private static ISharp3dEngineAbstractionLayer Engine(IEngineAbstractionLayerFactoryProvider provider) =>
        provider.GetFactory().Create();
}

/// <summary>🎮 Gamification and wellbeing endpoints for maximum developer engagement.</summary>
public static class FunEndpointMappingExtensions
{
    private const string ApiPrefix = "/api/v1";

    /// <summary>🏌️ Vector Golf™ endpoints. Who said 3D engines can't be fun? 🎉</summary>
    public static void MapMinigameEndpoints(this WebApplication app)
    {
        var golf = app.MapGroup($"{ApiPrefix}/minigames/vector-golf");

        golf.MapPost("/", (VectorGolfService games, ISynergyCalculationService synergy) =>
            ResponseEnvelope<VectorGolfGameDto>.Ok(games.StartGame(), synergy.CalculateSynergy(),
                "⛳ Game started! Good luck, champion! 🍀"));

        golf.MapPost("/{gameId:guid}/guesses", (Guid gameId, Vector3Dto guess, VectorGolfService games,
            ISynergyCalculationService synergy) =>
        {
            var result = games.Guess(gameId, guess);
            return result is null
                ? Results.NotFound(new { Message = "❌ Game not found! Maybe it was already won? 🏆" })
                : Results.Ok(ResponseEnvelope<VectorGolfGuessResultDto>.Ok(result, synergy.CalculateSynergy()));
        });
    }

    /// <summary>💡 Motivation endpoint. Feeling down? We've got you. 🤗</summary>
    public static void MapMotivationEndpoints(this WebApplication app)
    {
        app.MapGet($"{ApiPrefix}/ai/motivation", (MotivationService motivation, ISynergyCalculationService synergy) =>
            ResponseEnvelope<MotivationDto>.Ok(motivation.GetMotivation(), synergy.CalculateSynergy()));
    }
}

/// <summary>🔫 Bot Blaster 3000™ esports endpoints.</summary>
public static class BotBlasterEndpointMappingExtensions
{
    private const string ApiPrefix = "/api/v1";

    public static void MapBotBlasterEndpoints(this WebApplication app)
    {
        var scores = app.MapGroup($"{ApiPrefix}/minigames/bot-blaster/scores");

        scores.MapGet("/", (BotBlasterLeaderboardService leaderboard, ISynergyCalculationService synergy) =>
            ResponseEnvelope<LeaderboardEntryDto[]>.Ok(leaderboard.GetLeaderboard(), synergy.CalculateSynergy()));

        scores.MapPost("/", (SubmitScoreRequestDto request, BotBlasterLeaderboardService leaderboard,
            ISynergyCalculationService synergy) =>
        {
            var result = leaderboard.Submit(request);
            return result is null
                ? Results.BadRequest(new
                {
                    Message = $"❌ Invalid score! Names need 1-{BotBlasterLeaderboardService.MaxNameLength} characters "
                        + "and scores must be legit 🕵️",
                })
                : Results.Ok(ResponseEnvelope<SubmitScoreResultDto>.Ok(result, synergy.CalculateSynergy(),
                    "🏆 Score submitted to the global leaderboard! 🌍"));
        });
    }
}

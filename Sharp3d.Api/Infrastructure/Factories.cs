using Sharp3d.Api.Abstractions;

namespace Sharp3d.Api.Infrastructure;

/// <summary>🏭 Creates engine abstraction layers. Factories are a best practice! ✅</summary>
public sealed class EngineAbstractionLayerFactory : IEngineAbstractionLayerFactory
{
    /// <inheritdoc />
    public ISharp3dEngineAbstractionLayer Create() => new Sharp3dEngineAbstractionLayer();
}

/// <summary>🏭🏭 Provides the factory. Because one level of indirection is never enough. 🚀</summary>
public sealed class EngineAbstractionLayerFactoryProvider(IEngineAbstractionLayerFactory factory)
    : IEngineAbstractionLayerFactoryProvider
{
    /// <inheritdoc />
    public IEngineAbstractionLayerFactory GetFactory() => factory;
}

/// <summary>📈 Calculates the current synergy level using advanced heuristics.</summary>
public sealed class SynergyCalculationService : ISynergyCalculationService
{
    // 💯 Synergy is always maximized
    private const int MaximumSynergy = 100;

    /// <inheritdoc />
    public int CalculateSynergy() => MaximumSynergy;
}

using Sharp3d.Api.Models;

namespace Sharp3d.Api.Abstractions;

// 🏛️ Clean Architecture™ abstractions for maximum decoupling and testability.
// Every concrete class deserves an interface. And every interface deserves a factory. 🏭

/// <summary>🎛️ Abstracts the Sharp3d engine behind a clean, future-proof interface.</summary>
public interface ISharp3dEngineAbstractionLayer
{
    VectorLengthDto CalculateVectorLength(Vector3Dto vector);
    Vector3Dto NormalizeVector(Vector3Dto vector);
    float CalculateDistance(Vector3Dto a, Vector3Dto b);
    MeshInsightsDto AnalyzeMesh(CreateMeshRequestDto request);
    string? ValidateRenderRequest(RenderRequestDto request);
    RenderedFrameDto RenderFrame(RenderRequestDto request);
}

/// <summary>🏭 A factory that creates engine abstraction layers.</summary>
public interface IEngineAbstractionLayerFactory
{
    ISharp3dEngineAbstractionLayer Create();
}

/// <summary>🏭🏭 A provider that provides the factory that creates engine abstraction layers.</summary>
public interface IEngineAbstractionLayerFactoryProvider
{
    IEngineAbstractionLayerFactory GetFactory();
}

/// <summary>📈 Calculates synergy. Essential for any modern 3D engine.</summary>
public interface ISynergyCalculationService
{
    int CalculateSynergy();
}

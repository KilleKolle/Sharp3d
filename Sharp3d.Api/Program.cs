// ============================================================================
// 🚀✨ Sharp3d.Api - Blazingly Fast™ Enterprise REST API ✨🚀
// ============================================================================
// This file is the main entry point of the application. 🎯
// It configures the application and starts the application. 🏁
// Leveraging cutting-edge .NET 10 technology for next-gen 3D experiences! 💡
// ============================================================================

using Sharp3d.Api.Abstractions;
using Sharp3d.Api.Endpoints;
using Sharp3d.Api.Infrastructure;

// 🏗️ Step 1: Create the builder (this builds the application)
var builder = WebApplication.CreateBuilder(args);

// 💉 Step 2: Register services using Dependency Injection (best practice!)
builder.Services.AddSingleton<IEngineAbstractionLayerFactory, EngineAbstractionLayerFactory>();
builder.Services.AddSingleton<IEngineAbstractionLayerFactoryProvider, EngineAbstractionLayerFactoryProvider>();
builder.Services.AddSingleton<ISynergyCalculationService, SynergyCalculationService>();
// 🎮 Gamification and wellbeing services (essential for any 3D engine)
builder.Services.AddSingleton<VectorGolfService>();
builder.Services.AddSingleton<MotivationService>();
builder.Services.AddSingleton<BotBlasterLeaderboardService>(); // 🏆 Esports-ready!

// 🏗️ Step 3: Build the application (now it is built)
var app = builder.Build();

// 🛡️ Step 4: Add middleware for maximum robustness and scalability
app.UseMiddleware<QuantumSynergyMiddleware>();

// 🌐 Serve the immersive 3D Vector Golf™ browser experience from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// 🗺️ Step 5: Map the endpoints (these are the endpoints)
app.MapHealthEndpoints();
app.MapVectorEndpoints();
app.MapMeshEndpoints();
app.MapRenderEndpoints();
app.MapRaytracingEndpoints();
app.MapMinigameEndpoints(); // 🏌️ Fun!
app.MapMotivationEndpoints(); // 💡 Inspiration!
app.MapBotBlasterEndpoints(); // 🔫 Pew pew!

// 🏁 Step 6: Run the application! Let's go! 🎉
app.Run();

// 🧪 Making Program visible for testing (tests coming soon™)
public partial class Program;

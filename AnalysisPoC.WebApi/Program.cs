// Program.cs
using AnalysisPoC.Common;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Analiz endpoint'i
app.MapPost("/api/analysis/run-scenario", (PlatformScenarioRequest request) =>
{
    var stopwatch = Stopwatch.StartNew();

    // Veritabaný baðýmsýz (Stateless) Analiz Simülasyonu
    // Ýstekteki tüm sistemler için gemi platformu genelinde tek seferde analiz koþturulur.

    int processedCount = request.SubSystems?.Count ?? 0;
    string band = request.FrequencyBand ?? "Tanýmsýz";

    // Core algoritma mantýðýný simüle ediyoruz...
    System.Threading.Thread.Sleep(500); // 500ms iþlem süresi simülasyonu

    stopwatch.Stop();

    var response = new PlatformScenarioResponse
    {
        IsSuccess = true,
        TotalSystemsProcessed = processedCount,
        ExecutionTimeMs = stopwatch.ElapsedMilliseconds,
        SummaryMessage = $"{request.PlatformName} platformunun altýndaki tüm sistemler ({processedCount} adet) için {band} bandýnda senaryo analizi tek seferde baþarýyla çalýþtýrýldý."
    };

    return Results.Ok(response);
});

// Port çakýþmasýný önlemek için sabit bir portta baþlatýyoruz
app.Run("http://localhost:5000");
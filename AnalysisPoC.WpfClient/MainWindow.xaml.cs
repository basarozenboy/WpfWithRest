using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using AnalysisPoC.Common;

namespace AnalysisPoC.WpfClient
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _httpClient;

        public MainWindow()
        {
            InitializeComponent();
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5000/")
            };
        }

        private async void BtnRunAnalysis_Click(object sender, RoutedEventArgs e)
        {
            BtnRunAnalysis.IsEnabled = false;
            TxtResult.Text = "Analiz yapılıyor, lütfen bekleyin...";

            try
            {
                // 1. İstek Gövdesini (Payload) Zenginleştirme
                var requestPayload = new PlatformScenarioRequest
                {
                    PlatformName = "Gemi-01",
                    FrequencyBand = "V/UHF",
                    SubSystems = new List<string> { "Sistem A", "Sistem B", "Sistem C", "Sistem D" },
                    AmbientTemperature = 22.5,
                    IsActiveTrackingEnabled = true
                };

                // 2. Merkezi Web API'ye HTTP POST isteği atılması
                var response = await _httpClient.PostAsJsonAsync("api/analysis/run-scenario", requestPayload);
                response.EnsureSuccessStatusCode();

                // 3. Yanıtın (Response DTO) Deserialize edilerek okunması
                var result = await response.Content.ReadFromJsonAsync<PlatformScenarioResponse>();

                if (result != null && result.IsSuccess)
                {
                    TxtResult.Text = $"Durum: Başarılı\n\n" +
                                     $"Mesaj: {result.SummaryMessage}\n" +
                                     $"İşlenen Sistem Sayısı: {result.TotalSystemsProcessed}\n" +
                                     $"Analiz Süresi: {result.ExecutionTimeMs} ms";
                }
            }
            catch (Exception ex)
            {
                TxtResult.Text = $"Hata oluştu:\n{ex.Message}";
            }
            finally
            {
                BtnRunAnalysis.IsEnabled = true;
            }
        }
    }
}
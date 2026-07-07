namespace AnalysisPoC.Common
{
    public class PlatformScenarioRequest
    {
        public string PlatformName { get; set; }
        public string FrequencyBand { get; set; }
        public List<string> SubSystems { get; set; }

        // Zenginleştirilmiş veri: API'nin veritabanına gitmeden
        // işlem yapabilmesi için gereken in-memory çevre parametreleri
        public double AmbientTemperature { get; set; }
        public bool IsActiveTrackingEnabled { get; set; }
    }
}
namespace AnalysisPoC.Common
{
    public class PlatformScenarioResponse
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public int TotalSystemsProcessed { get; set; }
        public double ExecutionTimeMs { get; set; }
    }
}
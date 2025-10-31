
namespace SEC.Shred.Dtos;

public class EventAnalysisResultDto
{
    public string UserFriendlyExplanation { get; set; } = string.Empty;
    public string SuggestedAction { get; set; } = string.Empty;
    public int Priority { get; set; } = 1;
    public string Category { get; set; } = "General";
    public string Summary { get; set; } = string.Empty;
    public string[] Keywords { get; set; } = Array.Empty<string>();
    public Dictionary<string, string> TechnicalDetails { get; set; } = new();
    public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
    public string AnalysisConfidence { get; set; } = "High";
    public string AnalysisId { get; set; } = Guid.NewGuid().ToString();
    public Guid EventId { get; set; }
}

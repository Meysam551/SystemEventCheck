
using System.Diagnostics.Tracing;

namespace SEC.Shred.Dtos;

public class SystemEventDto
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string RawMessage { get; set; } = string.Empty;
    public EventLevel Level { get; set; }
    public string UserExplanation { get; set; } = string.Empty;
    public string SuggestedAction { get; set; } = string.Empty;
    public int Priority { get; set; } = 1;
    public DateTime OccurredAt { get; set; }
    public DateTime? AnalyzedAt { get; set; }
    public string AnalysisConfidence { get; set; } = "Medium";
    public string[] Keywords { get; set; } = Array.Empty<string>();
    public string Category { get; set; } = "General";
    public Dictionary<string, string> TechnicalDetails { get; set; } = new();
    public string Summary { get; set; } = string.Empty;
}
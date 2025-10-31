
namespace SEC.Shred.Models;

public class PhiSettings
{
    public string ModelPath { get; set; } = string.Empty;
    public int MaxTokens { get; set; } = 500;
    public double Temperature { get; set; } = 0.3;
    public int MaxConcurrentAnalyses { get; set; } = 5;
    public string ModelVersion { get; set; } = "phi-2";
}

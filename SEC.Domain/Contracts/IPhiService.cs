
using SEC.Domain.Entities;
using SEC.Shred.Dtos;

namespace SEC.Domain.Contracts;

public interface IPhiService
{
    Task<EventAnalysisResultDto> AnalyzeSystemEventAsync(SystemEvent systemEvent);
    Task<string> GenerateUserFriendlyExplanationAsync(string rawEventMessage);
    Task<List<EventAnalysisResultDto>> AnalyzeBatchEventsAsync(List<SystemEvent> events);
}

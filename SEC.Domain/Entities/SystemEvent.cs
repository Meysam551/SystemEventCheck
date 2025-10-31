
using Abp.Domain.Entities;

namespace SEC.Domain.Entities;
// MyProject.SystemMonitor.Domain/Entities/SystemEvent.cs
public class SystemEvent : AggregateRoot
{
    public Guid Id { get; private set; }
    public string EventType { get; private set; } // Security, Performance, Network, etc.
    public string Source { get; private set; }
    public string RawMessage { get; private set; }
    public EventLevel Level { get; private set; }
    public DateTime OccurredAt { get; private set; }
    public string AnalyzedExplanation { get; private set; } // خروجی Phi
    public string SuggestedAction { get; private set; } // پیشنهاد Phi
    public int Priority { get; private set; } // 1-5

    public SystemEvent(string eventType, string source, string rawMessage, EventLevel level)
    {
        Id = Guid.NewGuid();
        EventType = eventType;
        Source = source;
        RawMessage = rawMessage;
        Level = level;
        OccurredAt = DateTime.UtcNow;
    }

    public void AnalyzeWithPhi(string explanation, string suggestedAction, int priority)
    {
        AnalyzedExplanation = explanation;
        SuggestedAction = suggestedAction;
        Priority = priority;

        //AddDomainEvent(new SystemEventAnalyzedEvent(Id, explanation));
    }
}

public enum EventLevel
{
    Info = 1,
    Warning = 2,
    Error = 3,
    Critical = 4
}
namespace OrderManagement.Api.ReadModels;

/// <summary>
/// Full audit trail for a single order — every state transition with a timestamp.
/// Built by OrderTimelineProjection (async — slight lag after write, doesn't block writes).
/// </summary>
public class OrderTimeline
{
    public Guid Id { get; set; }
    public List<OrderTimelineEntry> Entries { get; set; } = [];
}

public record OrderTimelineEntry(string EventType, string Description, DateTimeOffset OccurredAt);

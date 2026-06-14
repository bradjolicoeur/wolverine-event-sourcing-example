namespace OrderManagement.Api.ReadModels;

/// <summary>
/// Flat read model for order list views and status checks.
/// Built by OrderSummaryProjection (inline — always consistent with the event stream).
/// </summary>
public class OrderSummary
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? TrackingNumber { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset LastUpdatedAt { get; set; }
}

// ============================================================
// Shared/Contracts/OrderPlaced.cs
// This message is published by OrderService
// and consumed by NotificationService.
// Both services reference this same class.
// ============================================================

namespace Shared.Contracts;

public record OrderPlaced
{
    public Guid OrderId { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public string CustomerEmail { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public DateTime PlacedAt { get; init; }
}
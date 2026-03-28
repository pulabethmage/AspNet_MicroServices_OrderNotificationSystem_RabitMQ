// OrderService/Models/Order.cs

namespace OrderService.Models;

public class Order
{
    public int Id { get; set; }
    public Guid OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime PlacedAt { get; set; }
    public string Status { get; set; } = "Pending";
}
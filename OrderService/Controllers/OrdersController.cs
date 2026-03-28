using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IPublishEndpoint publishEndpoint, ILogger<OrdersController> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    // POST api/orders
    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest request)
    {
        var orderId = Guid.NewGuid();

        var orderPlaced = new OrderPlaced
        {
            OrderId = orderId,
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            TotalAmount = request.TotalAmount,
            PlacedAt = DateTime.UtcNow
        };

        await _publishEndpoint.Publish(orderPlaced);

        _logger.LogInformation("[OrderService] Order {OrderId} published to RabbitMQ", orderId);

        return Ok(new
        {
            OrderId = orderId,
            Message = "Order placed successfully!"
        });
    }

    // GET api/orders/health
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { Status = "OrderService is running ✅" });
    }
}

// ── Request DTO ───────────────────────────────────────────────
public record PlaceOrderRequest(
    string CustomerName,
    string CustomerEmail,
    decimal TotalAmount
);
using MassTransit;
using Shared.Contracts;
using System.Net.Http.Json;

namespace NotificationService;

public class OrderPlacedConsumer : IConsumer<OrderPlaced>
{
    private readonly ILogger<OrderPlacedConsumer> _logger;
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public OrderPlacedConsumer(
        ILogger<OrderPlacedConsumer> logger,
        IHttpClientFactory httpClientFactory,
        IConfiguration config)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient("OrderService");
        _config = config;
    }

    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        var order = context.Message;

        _logger.LogInformation("──────────────────────────────────────────");
        _logger.LogInformation("📧 New order received!");
        _logger.LogInformation("  Order ID   : {OrderId}", order.OrderId);
        _logger.LogInformation("  Customer   : {CustomerName}", order.CustomerName);
        _logger.LogInformation("  Email      : {CustomerEmail}", order.CustomerEmail);
        _logger.LogInformation("  Amount     : ${TotalAmount}", order.TotalAmount);
        _logger.LogInformation("──────────────────────────────────────────");

        // Simulate sending notification
        await Task.Delay(500);

        _logger.LogInformation("✅ Notification sent to {Email}", order.CustomerEmail);

        // ── Tell OrderService to update status to "Notified" ──
        try
        {
            var orderServiceUrl = _config["OrderService:BaseUrl"] ?? "http://localhost:5096";

            var response = await _httpClient.PatchAsJsonAsync(
                $"{orderServiceUrl}/api/orders/{order.OrderId}/status",
                new { Status = "Notified" }
            );

            if (response.IsSuccessStatusCode)
                _logger.LogInformation("📝 Order {OrderId} status updated to Notified", order.OrderId);
            else
                _logger.LogWarning("⚠️ Failed to update status for order {OrderId}", order.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError("❌ Could not reach OrderService: {Message}", ex.Message);
        }
    }
}
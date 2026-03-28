// ============================================================
// NotificationService/OrderPlacedConsumer.cs
//
// This is the CONSUMER — the heart of the NotificationService.
// MassTransit automatically calls Consume() whenever a new
// OrderPlaced message arrives from RabbitMQ.
// ============================================================

using MassTransit;
using Shared.Contracts;

namespace NotificationService;

public class OrderPlacedConsumer : IConsumer<OrderPlaced>
{
    private readonly ILogger<OrderPlacedConsumer> _logger;

    public OrderPlacedConsumer(ILogger<OrderPlacedConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        var order = context.Message;

        // In a real app, you would:
        //   - Call an email provider (SendGrid, Mailgun, etc.)
        //   - Send an SMS (Twilio)
        //   - Push a notification
        //
        // For learning purposes, we simulate it with a log + delay.

        _logger.LogInformation("──────────────────────────────────────────");
        _logger.LogInformation("[NotificationService] 📧 New order received!");
        _logger.LogInformation("  Order ID   : {OrderId}", order.OrderId);
        _logger.LogInformation("  Customer   : {CustomerName}", order.CustomerName);
        _logger.LogInformation("  Email      : {CustomerEmail}", order.CustomerEmail);
        _logger.LogInformation("  Amount     : ${TotalAmount}", order.TotalAmount);
        _logger.LogInformation("  Placed At  : {PlacedAt}", order.PlacedAt);
        _logger.LogInformation("──────────────────────────────────────────");

        // Simulate sending notification (e.g. calling an email API)
        await Task.Delay(500);

        _logger.LogInformation("[NotificationService] ✅ Notification sent to {Email}", order.CustomerEmail);
    }
}
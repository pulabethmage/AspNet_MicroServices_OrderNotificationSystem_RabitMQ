// OrderService/Controllers/OrdersController.cs

using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;
using Shared.Contracts;
using System;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly AppDbContext _db;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IPublishEndpoint publishEndpoint,
        AppDbContext db,
        ILogger<OrdersController> logger)
    {
        _publishEndpoint = publishEndpoint;
        _db = db;
        _logger = logger;
    }

    // ── POST api/orders ───────────────────────────────────────
    // Places a new order, saves to DB, publishes to RabbitMQ
    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest request)
    {
        var orderId = Guid.NewGuid();
        var placedAt = DateTime.UtcNow;

        // 1. Save to SQL Server
        var order = new Order
        {
            OrderId = orderId,
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            TotalAmount = request.TotalAmount,
            PlacedAt = placedAt,
            Status = "Pending"
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // 2. Publish to RabbitMQ
        await _publishEndpoint.Publish(new OrderPlaced
        {
            OrderId = orderId,
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            TotalAmount = request.TotalAmount,
            PlacedAt = placedAt
        });

        _logger.LogInformation("[OrderService] Order {OrderId} saved and published", orderId);

        return Ok(new
        {
            OrderId = orderId,
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            TotalAmount = request.TotalAmount,
            PlacedAt = placedAt,
            Status = "Pending",
            Message = "Order placed successfully! Notification is on its way."
        });
    }

    // ── GET api/orders ────────────────────────────────────────
    // Returns all orders from DB (newest first)
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _db.Orders
            .OrderByDescending(o => o.PlacedAt)
            .Select(o => new
            {
                o.OrderId,
                o.CustomerName,
                o.CustomerEmail,
                o.TotalAmount,
                o.PlacedAt,
                o.Status
            })
            .ToListAsync();

        return Ok(orders);
    }


    // PATCH api/orders/{orderId}/status
    [HttpPatch("{orderId}/status")]
    public async Task<IActionResult> UpdateStatus(Guid orderId, [FromBody] UpdateStatusRequest request)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order is null)
            return NotFound();

        order.Status = request.Status;
        await _db.SaveChangesAsync();

        _logger.LogInformation("[OrderService] Order {OrderId} status updated to {Status}", orderId, request.Status);

        return Ok(new { OrderId = orderId, Status = request.Status });
    }





    // ── GET api/orders/health ─────────────────────────────────
    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(new { Status = "OrderService is running ✅" });
}

// ── Request DTO ───────────────────────────────────────────────
public record PlaceOrderRequest(
    string CustomerName,
    string CustomerEmail,
    decimal TotalAmount
);

public record UpdateStatusRequest(string Status);
using MassTransit;
using MassTransit.Futures.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using RabbitMQ.Client;
using System.Diagnostics.Metrics;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────
builder.Services.AddControllers();  // ← enables controllers
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ── MassTransit + RabbitMQ ────────────────────────────────────
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
    });
});

var app = builder.Build();

// ── Middleware ────────────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();  // ← maps controller routes

app.Run();

using MassTransit;
using NotificationService;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient("OrderService"); 

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderPlacedConsumer>(); // register our consumer

    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ConfigureEndpoints(ctx); // auto-wires the consumer to a queue
    });
});

var app = builder.Build();
app.Run();
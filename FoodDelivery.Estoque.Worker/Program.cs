using MassTransit;
using FoodDelivery.Estoque.Worker;
using FoodDelivery.Shared;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    // Registramos o 'ouvinte' (Consumer)
    x.AddConsumer<PedidoCriadoConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // Criamos uma fila específica para o estoque ouvir os pedidos
        cfg.ReceiveEndpoint("estoque-pedido-criado", e =>
        {
            e.ConfigureConsumer<PedidoCriadoConsumer>(context);
        });
    });
});

var host = builder.Build();
host.Run();
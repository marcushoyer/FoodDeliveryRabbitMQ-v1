using MassTransit;
using System.Reflection;

namespace FoodDelivery.Pedido.API.Configuration;

public static class MassTransitConfig
{
    public static void AddMassTransitConfiguration(this IServiceCollection services)
    {
        services.AddMassTransit(x =>
        {
            // Varre o projeto e registra todos os Consumers automaticamente
            x.AddConsumers(Assembly.GetExecutingAssembly());

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host("localhost", "/", h =>
                {
                    h.Username("guest");
                    h.Password("guest");
                });

                // Cria automaticamente as filas baseadas nos nomes dos Consumers
                // Ex: EstoqueConfirmadoConsumer vira a fila 'estoque-confirmado'
                cfg.ConfigureEndpoints(context);
            });
        });
    }
}
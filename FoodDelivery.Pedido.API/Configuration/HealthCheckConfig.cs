
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace FoodDelivery.Pedido.API.Configuration;

public static class HealthCheckConfig
{
    public static void AddHealthCheckConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddRabbitMQ(
                sp =>
                {
                    var factory = new ConnectionFactory
                    {
                        HostName = "localhost",
                        Port = 5672,
                        UserName = "guest",
                        Password = "guest"
                    };
                    return factory.CreateConnectionAsync();
                },
                name: "RabbitMQ");

        services.AddHealthChecksUI(setup =>
        {
            setup.AddHealthCheckEndpoint("API de Pedidos", "/health");
        }).AddInMemoryStorage();
    }

    public static void UseHealthCheckConfiguration(this IApplicationBuilder app)
    {
        app.UseHealthChecks("/health", new HealthCheckOptions
        {
            Predicate = _ => true,
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.UseHealthChecksUI(config => config.UIPath = "/monitor");
    }
}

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
        // 1. Pegamos a connection string do seu appsettings.json
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (String.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("A connection string para o PostgreSQL não foi encontrada.");
        }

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
                name: "RabbitMQ",
                tags: new[] { "messaging" })

            // 2. ADICIONE ESTA LINHA PARA O BANCO DE DADOS
            .AddNpgSql(
                connectionString,
                name: "PostgreSQL",
                tags: new[] { "db", "data" });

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
using FoodDelivery.Pedido.API.Configuration;
using FoodDelivery.Pedido.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
//using Microsoft.OpenApi.Models; // Adicione este using para o OpenApiInfo

var builder = WebApplication.CreateBuilder(args);

// --- 1. Registro de Serviços (Injeção de Dependência) ---

// Banco de Dados
builder.Services.AddDbContext<PedidoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurações Customizadas (Extensões SOLID)
builder.Services.AddMassTransitConfiguration();
builder.Services.AddHealthCheckConfiguration(builder.Configuration);

// Serviços Padrão do ASP.NET
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// --- Swagger Customizado com Documentação da Arquitetura ---
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FoodDelivery - Microserviço de Pedidos",
        Version = "v1",
        Description = @"
### 🚀 Arquitetura de Microserviços e Mensageria

Este microserviço é o ponto de entrada para o fluxo de pedidos, operando de forma distribuída e resiliente.

**Fluxo da Saga (Coreografia):**
1. **Criação:** O pedido é gravado no PostgreSQL como `Pendente`.
2. **Evento:** Um evento de criação é publicado no **RabbitMQ**.
3. **Validação:** O Worker de Estoque processa a reserva.
4. **Finalização:** - Se houver estoque: O pedido é atualizado para `Confirmado`.
   - Se não houver: Ocorre uma transação compensatória e o status vira `Cancelado - Estoque Insuficiente`.

**Stack Técnica:**
* **.NET 10 & Entity Framework Core** (Persistência e Performance)
* **MassTransit & RabbitMQ** (Comunicação Assíncrona)
* **PostgreSQL** (Dados Relacionais)
* **Health Checks** (Monitoramento em tempo real)
",
        Contact = new OpenApiContact
        {
            Name = "Marcus Hoyer",
            Url = new Uri("http://github.com/marcushoyer")
        }
    });
});

builder.Services.AddOpenApi();

var app = builder.Build();

// --- 2. Configuração do Pipeline de Execução (Middlewares) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Automação: Garante que o banco e as tabelas existam ao subir a API
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PedidoDbContext>();
    db.Database.Migrate();
}

// Ativação dos Dashboards de Monitoramento (Descomente se já resolveu o erro de DLL)
// app.UseHealthCheckConfiguration();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
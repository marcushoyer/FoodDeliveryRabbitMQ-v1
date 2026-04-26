using MassTransit;
using FoodDelivery.Shared;
using FoodDelivery.Pedido.API.Data;

namespace FoodDelivery.Pedido.API.Consumers;

public class EstoqueInsuficienteConsumer : IConsumer<EstoqueInsuficienteEvent>
{
    private readonly PedidoDbContext _context;

    public EstoqueInsuficienteConsumer(PedidoDbContext context)
    {
        _context = context;
    }

    public async Task Consume(ConsumeContext<EstoqueInsuficienteEvent> context)
    {
        var pedidoId = context.Message.PedidoId;

        var pedido = await _context.Pedidos.FindAsync(pedidoId);

        if (pedido != null)
        {
            pedido.Status = "Cancelado - Estoque Insuficiente";
            await _context.SaveChangesAsync();

            Console.WriteLine($"[API] ❌ Pedido {pedidoId} CANCELADO por falta de estoque!");
        }
    }
}
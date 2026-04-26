using MassTransit;
using FoodDelivery.Shared;
using FoodDelivery.Pedido.API.Data;

namespace FoodDelivery.Pedido.API.Consumers;

public class EstoqueConfirmadoConsumer : IConsumer<EstoqueConfirmadoEvent>
{
    private readonly PedidoDbContext _context;

    public EstoqueConfirmadoConsumer(PedidoDbContext context)
    {
        _context = context;
    }

    public async Task Consume(ConsumeContext<EstoqueConfirmadoEvent> context)
    {
        var pedidoId = context.Message.PedidoId;

        // 1. Busca o pedido no banco
        var pedido = await _context.Pedidos.FindAsync(pedidoId);

        if (pedido != null)
        {
            // 2. Atualiza o status
            pedido.Status = "Confirmado";

            // 3. Salva a alteração
            await _context.SaveChangesAsync();

            Console.WriteLine($"[API] Pedido {pedidoId} atualizado para CONFIRMADO no banco! ✅");
        }
    }
}
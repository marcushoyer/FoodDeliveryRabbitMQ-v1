using MassTransit;
using FoodDelivery.Shared;

namespace FoodDelivery.Estoque.Worker;

public class PedidoCriadoConsumer : IConsumer<PedidoCriadoEvent>
{
    public async Task Consume(ConsumeContext<PedidoCriadoEvent> context)
    {
        var msg = context.Message;

        Console.WriteLine($"\n[ESTOQUE] Processando Produto: {msg.ProdutoId} | Quantidade: {msg.Quantidade}");

        // Simulação de lógica de negócio
        if (msg.Quantidade < 10)
        {
            Console.WriteLine("[ESTOQUE] Sucesso! Enviando confirmação para a fila... ✅");

            // Publica o evento de sucesso
            await context.Publish(new EstoqueConfirmadoEvent
            {
                PedidoId = msg.PedidoId
            });
        }
        else
        {
            Console.WriteLine("[ESTOQUE] Falha! Enviando cancelamento para a fila... ❌");

            // Publica o evento de falha
            await context.Publish(new EstoqueInsuficienteEvent
            {
                PedidoId = msg.PedidoId
            });
        }
    }
}
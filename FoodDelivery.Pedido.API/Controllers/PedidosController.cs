using System.Collections.Generic;
using System.Linq;

using Microsoft.AspNetCore.Mvc;
using FoodDelivery.Pedido.API.Data;
using FoodDelivery.Pedido.API.Models;
using FoodDelivery.Shared; // Contratos das mensagens
using MassTransit;
using Microsoft.EntityFrameworkCore;          // Abstração do RabbitMQ
namespace FoodDelivery.Pedido.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly PedidoDbContext _context;
    private readonly IPublishEndpoint _publishEndpoint;

    public PedidosController(PedidoDbContext context, IPublishEndpoint publishEndpoint)
    {
        _context = context;
        _publishEndpoint = publishEndpoint;
    }

    [HttpPost]
    public async Task<IActionResult> CriarPedido([FromQuery] string produtoId, [FromQuery] int quantidade)
    {
        // 1. Criamos a entidade com status inicial "Pendente"
        var pedido = new FoodDelivery.Pedido.API.Models.Pedido
        {
            Id = Guid.NewGuid(),
            ProdutoId = produtoId,
            Quantidade = quantidade,
            Status = "Pendente"
        };

        // 2. Persistência local (Atomicidade no próprio serviço)
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();

        // 3. Disparamos o evento para o Broker (RabbitMQ)
        // O MassTransit cuidará de serializar o Record e enviar para a fila correta
        await _publishEndpoint.Publish(new PedidoCriadoEvent
        {
            PedidoId = pedido.Id,
            ProdutoId = pedido.ProdutoId,
            Quantidade = pedido.Quantidade
        });

        return Ok(new
        {
            Mensagem = "Pedido registrado! Aguardando confirmação de estoque.",
            PedidoId = pedido.Id
        });
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodos()
    {
        var pedidos = await _context.Pedidos.ToListAsync();
        return Ok(pedidos);
    }
}
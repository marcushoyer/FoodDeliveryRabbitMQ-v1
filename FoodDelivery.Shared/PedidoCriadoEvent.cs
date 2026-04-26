namespace FoodDelivery.Shared;

public record PedidoCriadoEvent
{
    public Guid PedidoId { get; init; }
    public string ProdutoId { get; init; } = string.Empty;
    public int Quantidade { get; init; }
}
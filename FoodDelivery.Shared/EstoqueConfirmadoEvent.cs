namespace FoodDelivery.Shared;

public record EstoqueConfirmadoEvent
{
    public Guid PedidoId { get; init; }
}

public record EstoqueInsuficienteEvent
{
    public Guid PedidoId { get; init; }
}

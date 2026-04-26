namespace FoodDelivery.Pedido.API.Models;

public class Pedido
{
    public Guid Id { get; set; }
    public string ProdutoId { get; set; } = string.Empty;
    public int Quantidade { get; set; }

    // O status é fundamental para a SAGA. 
    // Começa como 'Pendente' e depois muda para 'Confirmado' ou 'Cancelado'.
    public string Status { get; set; } = "Pendente";

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
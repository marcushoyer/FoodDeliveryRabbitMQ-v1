using Microsoft.EntityFrameworkCore;
using FoodDelivery.Pedido.API.Models;
namespace FoodDelivery.Pedido.API.Data
{
    public class PedidoDbContext : DbContext
    {
        public PedidoDbContext(DbContextOptions<PedidoDbContext> options) : base(options) { }
        public DbSet<FoodDelivery.Pedido.API.Models.Pedido> Pedidos => Set<FoodDelivery.Pedido.API.Models.Pedido>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Opcional: Garantir que o ID seja a chave primária
            modelBuilder.Entity<FoodDelivery.Pedido.API.Models.Pedido>().HasKey(p => p.Id);
            modelBuilder.Entity<FoodDelivery.Pedido.API.Models.Pedido>().ToTable("Pedidos");
        }
    }
}

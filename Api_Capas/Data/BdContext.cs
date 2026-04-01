using Api_Capas.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Capas.Data
{
    public class BdContext:DbContext
    {
        public BdContext(DbContextOptions options):base(options) { }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallePedidos { get; set; }

    }
}

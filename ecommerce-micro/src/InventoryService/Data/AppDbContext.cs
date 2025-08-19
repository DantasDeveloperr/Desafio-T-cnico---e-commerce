using InventoryService.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Produto> Produtos { get; set; } = null!;
        public DbSet<Ordem> Ordens { get; set; } = null!; // <--- aqui estava "Orders"

        // Se você tiver outros DbSets, continue aqui
    }
}

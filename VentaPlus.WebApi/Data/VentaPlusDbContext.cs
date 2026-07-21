using System.Data.Entity;
using VentaPlus.WebApi.Models;

namespace VentaPlus.WebApi.Data
{
    public class VentaPlusDbContext : DbContext
    {
        // El nombre debe coincidir EXACTAMENTE con el "name" de la connectionString en Web.config
        public VentaPlusDbContext() : base("name=VentaPlusDbContext")
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}

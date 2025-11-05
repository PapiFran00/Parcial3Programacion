using Microsoft.EntityFrameworkCore;
using ClasesModelo.Models;

namespace ClasesEjercicioPrueba.Data1
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.\\TEW_SQLEXPRESS;Database=Parcial3Progrmacion;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }



    }
}

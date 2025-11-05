using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClasesEjercicioPrueba.Data1;
using ClasesModelo.Models;


namespace ClasesEjercicioPrueba.Repository
{
    public static class ProductoRepository
    {
        public static void GuardarProducto(Producto nuevoProducto)
        {
            using var context = new ApplicationDbContext();
            context.Productos.Add(nuevoProducto);

            context.SaveChanges();
        }

        public static Producto BuscarProductoPorId(int id)
        {
            using var context = new ApplicationDbContext();
            return context.Productos.FirstOrDefault(p => p.Id == id);
        }

        public static void ActualizarProducto(Producto producto)
        {
            using var context = new ApplicationDbContext();
            context.Productos.Update(producto);
            context.SaveChanges();
        }
    }
}

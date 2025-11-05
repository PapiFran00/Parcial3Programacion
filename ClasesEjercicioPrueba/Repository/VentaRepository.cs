using ClasesEjercicioPrueba.Data1;
using ClasesModelo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesEjercicioPrueba.Repository
{
    public static class VentaRepository
    {
        public static void GuardarVenta(Venta nuevaVenta)
        {

            using var context = new ApplicationDbContext();
            context.Ventas.Add(nuevaVenta);
            context.SaveChanges();
        }


       

        public static List<Venta> ListarVentasPorCliente(int dni)
        {
            using var context = new ApplicationDbContext();
            var ventas = context.Ventas
         .Include(v => v.Cliente)
         .Include(v => v.Producto)
         .Where(v => v.Cliente.Dni == dni)
         .ToList();

            return ventas;
        }

    }
}

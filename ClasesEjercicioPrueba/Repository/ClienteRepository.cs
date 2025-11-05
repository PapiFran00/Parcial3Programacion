using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClasesEjercicioPrueba.Data1;
using ClasesModelo.Models;

namespace ClasesEjercicioPrueba.Repository
{
    public static class ClienteRepository
    {
        public static void GuardarCliente(Cliente nuevoCliente)
        {
            using var context = new ApplicationDbContext();
            context.Clientes.Add(nuevoCliente);

            context.SaveChanges();
        }


        //Buscar cliente por DNI
        public static Cliente BuscarClientePorDNI(int dni)
        {
            using var context = new ApplicationDbContext();
            return context.Clientes.FirstOrDefault(c => c.Dni == dni);

        }
    }
}

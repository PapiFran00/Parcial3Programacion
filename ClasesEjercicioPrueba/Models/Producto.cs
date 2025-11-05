using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesModelo.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public Producto(string Nombre, decimal Precio, int Stock)
        {
            this.Nombre = Nombre;
            this.Precio = Precio;
            this.Stock = Stock;
        }

    }
}

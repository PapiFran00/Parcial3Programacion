using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesModelo.Models
{
    public class Venta
    {
        
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int ProductoId { get; set; }

        public Cliente Cliente { get; set; }
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }

        public decimal Total
        {
            get
            {
                return Producto.Precio * Cantidad;
            }
        }
        public Venta() { }

        public Venta(int clienteId, int productoId, int cantidad)
        {
            ClienteId = clienteId;
            ProductoId = productoId;
            Cantidad = cantidad;
        }

    }
}

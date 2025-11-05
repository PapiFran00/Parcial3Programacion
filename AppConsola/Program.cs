using ClasesEjercicioPrueba.Data1;
using ClasesEjercicioPrueba.Repository;
using ClasesModelo.Models;
using System.Net;

public class Program
{
    public static void Main(string[] args)
    {


        while (true)
        {
            Console.Clear();
            Console.WriteLine("BIENVENIDOS");
            Console.WriteLine("1. Registar un nuevo producto");
            Console.WriteLine("2. Registrar un nuevo cliente");
            Console.WriteLine("3. Realizar una venta");
            Console.WriteLine("4. Listar ventas por cliente");
            Console.WriteLine("5. Salir");
            int opcion = int.Parse(Console.ReadLine()!);
            switch (opcion)
            {
                case 1:
                    RegistrarProducto();
                    break;
                case 2:
                     RegistrarCliente();
                    break;
                case 3:
                     RealizarVenta();
                    break;
                case 4:
                    ListarVentasPorCliente();
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Opcion incorrecta");
                    break;
            }

        }

    }




    public static void RegistrarProducto()
    {
        Console.Clear();
        Console.WriteLine("REGISTRAR PRODUCTO");
        Console.WriteLine("Ingrese el nombre del producto:");
        string nombre = Console.ReadLine()!;
        Console.WriteLine("Ingrese el precio del producto:");
        decimal precio = decimal.Parse(Console.ReadLine()!);
        Console.WriteLine("Ingrese el stock del producto:");

        int stock = int.Parse(Console.ReadLine()!);
        Producto nuevoProducto = new Producto(nombre, precio, stock);
        ProductoRepository.GuardarProducto(nuevoProducto);
        Console.WriteLine("\nProducto registrado con exito");
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey();

    }


    public static void RegistrarCliente()
    {
        Console.Clear();
        Console.WriteLine("REGISTRAR CLIENTE");
        Console.WriteLine("Ingrese el nombre del cliente:");
                
        string nombre = Console.ReadLine()!;
        Console.WriteLine("Ingrese el apellido del cliente:");
       
        string apellido = Console.ReadLine()!;
        Console.WriteLine("Ingrese el DNI del cliente:");
        int dni = int.Parse(Console.ReadLine()!);

        Cliente clienteExistente = ClienteRepository.BuscarClientePorDNI(dni);
        if (clienteExistente != null)
        {
            Console.WriteLine("El cliente ya existe. Presione una tecla para continuar...");
            Console.ReadKey();
            return;
        }
        Cliente nuevoCliente = new Cliente(nombre, apellido, dni);
        ClienteRepository.GuardarCliente(nuevoCliente);
        Console.WriteLine("\nCliente registrado con exito");
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey();
    }

    public static void RealizarVenta()
    {
        Console.Clear();
        Console.WriteLine("REALIZAR VENTA");

        Console.Write("Ingrese el DNI del cliente: ");
        int dni = int.Parse(Console.ReadLine());

        var clienteExistente = ClienteRepository.BuscarClientePorDNI(dni);
        if (clienteExistente == null)
        {
            Console.WriteLine("\nEl cliente no existe. Presione una tecla para continuar...");
            Console.ReadKey();
            return;
        }

        Console.Write("Ingrese el ID del producto: ");
        int idProducto = int.Parse(Console.ReadLine());

        var productoExistente = ProductoRepository.BuscarProductoPorId(idProducto);
        if (productoExistente == null)
        {
            Console.WriteLine("\nEl producto no existe. Presione una tecla para continuar...");
            Console.ReadKey();
            return;
        }
        Console.WriteLine($"Producto: {productoExistente.Nombre}, Precio: ${productoExistente.Precio}");

        Console.Write("Ingrese la cantidad: ");
        int cantidad = int.Parse(Console.ReadLine());

        if (productoExistente.Stock < cantidad)
        {
            Console.WriteLine("\nNo hay suficiente stock disponible. Presione una tecla para continuar...");
            Console.ReadKey();
            return;
        }

       
        Venta nuevaVenta = new Venta(clienteExistente.Id, productoExistente.Id, cantidad);
                
        VentaRepository.GuardarVenta(nuevaVenta);
                
        productoExistente.Stock -= cantidad;
        ProductoRepository.ActualizarProducto(productoExistente);
        Console.WriteLine($"Total: ${productoExistente.Precio * cantidad}");
        Console.WriteLine("\nVenta realizada con éxito.");
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey();
        
    }


    public static void ListarVentasPorCliente()
    {
        Console.Clear();
        Console.WriteLine("LISTAR VENTAS POR CLIENTE");
        Console.WriteLine("Ingrese el DNI del cliente:");
        int dni = int.Parse(Console.ReadLine()!);
        Cliente clienteExistente = ClienteRepository.BuscarClientePorDNI(dni);
        if (clienteExistente == null)
        {
            Console.WriteLine("\nEl cliente no existe.");
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            return;
        }

        List<Venta> ventasDelCliente = VentaRepository.ListarVentasPorCliente(dni);
        if (ventasDelCliente == null || ventasDelCliente.Count == 0)
        {
            Console.WriteLine("\nEl cliente no tiene ventas registradas.");
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            return;
        }
        Console.WriteLine($"Ventas del cliente {clienteExistente.Nombre} {clienteExistente.Apellido}:");
        foreach (var venta in ventasDelCliente)
        {
            Console.WriteLine($"Producto: {venta.Producto.Nombre}, Cantidad: {venta.Cantidad}, Total: {venta.Total}");
        }


        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }

}
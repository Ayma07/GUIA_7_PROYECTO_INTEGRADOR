using System;
using System.Collections.Generic;
using System.IO;

class Producto
{
    public string Codigo { get; set; }
    public string Nombre { get; set; }
    public double Precio { get; set; }
    public int Stock { get; set; }
}

class Program
{
    static List<Producto> productos = new List<Producto>();
    static string rutaArchivo = "productos.txt";

    static void Main()
    {
        CargarProductos();
        int opcion;

        do
        {
            MostrarMenu();
            opcion = LeerEntero("Seleccione una opción: ");

            switch (opcion)
            {
                case 1: RegistrarProducto(); break;
                case 2: ListarProductos(); break;
                case 3: RegistrarVenta(); break;
                case 4: MostrarProductosBajoStock(); break;
                case 5: GuardarProductos(); break;
                case 0: Console.WriteLine("Saliendo del sistema..."); break;
                default: Console.WriteLine("Opción no válida."); break;
            }

        } while (opcion != 0);
    }

    static void MostrarMenu()
    {
        Console.WriteLine("\n===== SISTEMA DE INVENTARIO =====");
        Console.WriteLine("1. Registrar producto");
        Console.WriteLine("2. Listar productos");
        Console.WriteLine("3. Registrar venta");
        Console.WriteLine("4. Productos con bajo stock");
        Console.WriteLine("5. Guardar productos");
        Console.WriteLine("0. Salir");
    }


    static void RegistrarProducto()
    {
    Console.Write("Código: ");
    string codigo = Console.ReadLine();

    Producto existente = BuscarProductoPorCodigo(codigo);
    if (existente != null)
    {
        Console.WriteLine("Ya existe un producto con ese código.");
        return;
    }

    Console.Write("Nombre: ");
    string nombre = Console.ReadLine();

    double precio = LeerDouble("Precio: ");
    int stock = LeerEntero("Stock: ");

    if (precio <= 0 || stock < 0)
    {
        Console.WriteLine("Precio o stock inválido.");
        return;
    }

    productos.Add(new Producto
    {
        Codigo = codigo,
        Nombre = nombre,
        Precio = precio,
        Stock = stock
    });

    Console.WriteLine("Producto registrado correctamente.");
    }

    static Producto BuscarProductoPorCodigo(string codigo)
    {
        foreach (Producto p in productos)
        {
            if (p.Codigo == codigo)
            {
                return p;
            }
        }
        return null;
    }

    static void RegistrarVenta()
    {
        Console.Write("Ingrese código del producto: ");
        string codigo = Console.ReadLine();
        
        Producto producto = BuscarProductoPorCodigo(codigo);
        if (producto == null)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }
        
        int cantidad = LeerEntero("Cantidad a vender: ");
        if (cantidad <= 0 || cantidad > producto.Stock)
        {
            Console.WriteLine("Cantidad inválida o stock insuficiente.");
            return;
        }
        
        double total = cantidad * producto.Precio;
        producto.Stock -= cantidad; // Descuenta las unidades vendidas
        
        Console.WriteLine($"Venta registrada con éxito. Total a pagar: S/ {total:F2}");
    }

    static void GuardarProductos()
    {
        using (StreamWriter writer = new StreamWriter(rutaArchivo))
        {
            foreach (Producto p in productos)
            {
                writer.WriteLine($"{p.Codigo};{p.Nombre};{p.Precio};{p.Stock}");
            }
        }

        Console.WriteLine("Productos guardados correctamente.");
    }

    static void CargarProductos()
    {
        if (!File.Exists(rutaArchivo))
        {
            return;
        }

        string[] lineas = File.ReadAllLines(rutaArchivo);

        foreach (string linea in lineas)
        {
            string[] datos = linea.Split(';');
            if (datos.Length == 4)
            {
                productos.Add(new Producto
                {
                Codigo = datos[0],
                Nombre = datos[1],
                Precio = double.Parse(datos[2]),
                Stock = int.Parse(datos[3])
                });
            }
        }
    }

    static int LeerEntero(string mensaje)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Dato inválido. Ingrese un número entero: ");
        }
        return valor;
    }

    static double LeerDouble(string mensaje)
    {
        double valor;
        Console.Write(mensaje);
        while (!double.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Dato inválido. Ingrese un número decimal: ");
        }
        return valor;
    }

    static void ListarProductos()
    {
        Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }
        foreach (Producto p in productos)
        {
            Console.WriteLine($"Código: {p.Codigo} | Nombre: {p.Nombre} | Precio: S/ {p.Precio:F2} | Stock: {p.Stock}");
        }
    }

    static void MostrarProductosBajoStock()
    {
        Console.WriteLine("\n--- PRODUCTOS CON BAJO STOCK (<= 5) ---");
        bool encontrado = false;
        foreach (Producto p in productos)
        {
            if (p.Stock <= 5)
            {
                Console.WriteLine($"Código: {p.Codigo} | Nombre: {p.Nombre} | Stock: {p.Stock} -> Requiere reposición");
                encontrado = true;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine("No hay productos con bajo stock.");
        }
    }
}

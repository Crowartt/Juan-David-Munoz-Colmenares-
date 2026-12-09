using System.Globalization;

class Program
{
    static void Main()
    {
        ListaProductos inventario = new ListaProductos();
        string opcion;

        do
        {
            Console.WriteLine("\n========== INVENTARIO INTELIGENTE ==========");
            Console.WriteLine("1. Insertar producto al inicio");
            Console.WriteLine("2. Insertar producto al final");
            Console.WriteLine("3. Mostrar productos");
            Console.WriteLine("4. Buscar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("6. Actualizar cantidad");
            Console.WriteLine("7. Contar productos");
            Console.WriteLine("8. Calcular valor del inventario");
            Console.WriteLine("9. Mostrar producto más caro");
            Console.WriteLine("10. Mostrar productos con bajo stock");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
            opcion = Console.ReadLine() ?? "0";

            switch (opcion)
            {
                case "1":
                case "2":
                    Producto? producto = LeerProducto();
                    if (producto != null)
                    {
                        bool correcto = opcion == "1"
                            ? inventario.InsertarInicio(producto)
                            : inventario.InsertarFinal(producto);
                        Console.WriteLine(correcto ? "Producto registrado." : "Ya existe un producto con ese código.");
                    }
                    break;
                case "3":
                    inventario.MostrarProductos();
                    break;
                case "4":
                    int codigoBuscar = LeerEntero("Código a buscar: ", 1);
                    Producto? encontrado = inventario.BuscarProducto(codigoBuscar);
                    Console.WriteLine(encontrado == null ? "Producto no encontrado." : encontrado.ToString());
                    break;
                case "5":
                    int codigoEliminar = LeerEntero("Código a eliminar: ", 1);
                    Console.WriteLine(inventario.EliminarProducto(codigoEliminar)
                        ? "Producto eliminado." : "No se encontró ese código.");
                    break;
                case "6":
                    int codigoActualizar = LeerEntero("Código del producto: ", 1);
                    int nuevaCantidad = LeerEntero("Nueva cantidad: ", 0);
                    Console.WriteLine(inventario.ActualizarCantidad(codigoActualizar, nuevaCantidad)
                        ? "Cantidad actualizada." : "No se encontró el producto.");
                    break;
                case "7":
                    Console.WriteLine($"Referencias de productos: {inventario.ContarProductos()}");
                    break;
                case "8":
                    Console.WriteLine($"Valor total del inventario: {inventario.CalcularValorInventario():C0}");
                    break;
                case "9":
                    inventario.ProductoMasCaro();
                    break;
                case "10":
                    inventario.ProductosBajoStock();
                    break;
                case "0":
                    Console.WriteLine("Hasta pronto.");
                    break;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        } while (opcion != "0");
    }

    static Producto? LeerProducto()
    {
        int codigo = LeerEntero("Código positivo: ", 1);
        string nombre = LeerTexto("Nombre: ");
        string categoria = LeerTexto("Categoría: ");
        decimal precio = LeerDecimalPositivo("Precio: ");
        int cantidad = LeerEntero("Cantidad (cero o mayor): ", 0);
        return new Producto(codigo, nombre, categoria, precio, cantidad);
    }

    static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? valor = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(valor)) return valor.Trim();
            Console.WriteLine("El campo no puede estar vacío.");
        }
    }

    static int LeerEntero(string mensaje, int minimo)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int valor) && valor >= minimo) return valor;
            Console.WriteLine($"Ingrese un número entero mayor o igual que {minimo}.");
        }
    }

    static decimal LeerDecimalPositivo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor)
                && valor > 0) return valor;
            Console.WriteLine("Ingrese un precio numérico mayor que cero.");
        }
    }
}

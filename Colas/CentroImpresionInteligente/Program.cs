class Program
{
    static void Main()
    {
        GestorImpresion gestor = new GestorImpresion();
        string opcion;

        do
        {
            Console.WriteLine("\n========== CENTRO DE IMPRESIÓN INTELIGENTE ==========");
            Console.WriteLine("1. Registrar trabajo");
            Console.WriteLine("2. Imprimir siguiente");
            Console.WriteLine("3. Consultar próximo");
            Console.WriteLine("4. Mostrar pendientes");
            Console.WriteLine("5. Contar pendientes");
            Console.WriteLine("6. Total de páginas pendientes");
            Console.WriteLine("7. Mostrar estadísticas");
            Console.WriteLine("8. Cancelar pendientes");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
            opcion = Console.ReadLine() ?? "0";

            switch (opcion)
            {
                case "1":
                    string usuario = LeerTexto("Usuario: ");
                    string documento = LeerTexto("Documento: ");
                    int paginas = LeerEnteroPositivo("Cantidad de páginas: ");
                    gestor.RegistrarTrabajo(usuario, documento, paginas);
                    break;
                case "2": gestor.ImprimirSiguiente(); break;
                case "3": gestor.ConsultarProximo(); break;
                case "4": gestor.MostrarPendientes(); break;
                case "5": gestor.ContarPendientes(); break;
                case "6": gestor.TotalPaginasPendientes(); break;
                case "7": gestor.MostrarEstadisticas(); break;
                case "8": gestor.CancelarPendientes(); break;
                case "0": Console.WriteLine("Hasta pronto."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        } while (opcion != "0");
    }

    static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(texto)) return texto.Trim();
            Console.WriteLine("El campo es obligatorio.");
        }
    }

    static int LeerEnteroPositivo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int valor) && valor > 0) return valor;
            Console.WriteLine("Ingrese un número entero mayor que cero.");
        }
    }
}

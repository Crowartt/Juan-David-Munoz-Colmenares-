class Program
{
    static void Main()
    {
        Navegador navegador = new Navegador();
        string opcion;

        do
        {
            Console.WriteLine("\n========== NAVEGADOR INTELIGENTE ==========");
            Console.WriteLine("1. Visitar nueva página");
            Console.WriteLine("2. Retroceder");
            Console.WriteLine("3. Avanzar");
            Console.WriteLine("4. Mostrar página actual");
            Console.WriteLine("5. Mostrar historial Atrás");
            Console.WriteLine("6. Mostrar historial Adelante");
            Console.WriteLine("7. Contar páginas almacenadas");
            Console.WriteLine("8. Limpiar historial");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
            opcion = Console.ReadLine() ?? "0";

            switch (opcion)
            {
                case "1":
                    Console.Write("Dirección web: ");
                    navegador.VisitarPagina(Console.ReadLine() ?? "");
                    break;
                case "2": navegador.Retroceder(); break;
                case "3": navegador.Avanzar(); break;
                case "4": navegador.MostrarPaginaActual(); break;
                case "5": navegador.MostrarHistorialAtras(); break;
                case "6": navegador.MostrarHistorialAdelante(); break;
                case "7": navegador.ContarPaginas(); break;
                case "8": navegador.LimpiarHistorial(); break;
                case "0": Console.WriteLine("Hasta pronto."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        } while (opcion != "0");
    }
}

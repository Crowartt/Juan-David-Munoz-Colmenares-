class Program
{
    static void Main()
    {
        EditorTexto editor = new EditorTexto();
        string opcion;
        do
        {
            Console.WriteLine("\\nEDITOR DE TEXTO CON PILAS");
            Console.WriteLine("1. Escribir o modificar texto");
            Console.WriteLine("2. Mostrar texto actual");
            Console.WriteLine("3. Deshacer modificación");
            Console.WriteLine("4. Consultar estado anterior");
            Console.WriteLine("5. Mostrar historial");
            Console.WriteLine("6. Contar estados guardados");
            Console.WriteLine("7. Vaciar historial");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = Console.ReadLine() ?? "0";

            switch (opcion)
            {
                case "1":
                    Console.Write("Ingrese el nuevo texto: ");
                    editor.ModificarTexto(Console.ReadLine() ?? "");
                    break;
                case "2": editor.MostrarTexto(); break;
                case "3": editor.Deshacer(); editor.MostrarTexto(); break;
                case "4": editor.ConsultarEstadoAnterior(); break;
                case "5": editor.MostrarHistorial(); break;
                case "6": Console.WriteLine($"Estados: {editor.CantidadEstados()}"); break;
                case "7": editor.VaciarHistorial(); break;
                case "0": Console.WriteLine("Programa finalizado."); break;
                default: Console.WriteLine("Opción no válida."); break;
            }
        } while (opcion != "0");
    }
}

public class EditorTexto
{
    private string textoActual = "";
    private readonly Pila historial = new Pila();

    public void ModificarTexto(string nuevoTexto)
    {
        if (textoActual == nuevoTexto)
        {
            Console.WriteLine("No se realizaron cambios.");
            return;
        }
        historial.Push(textoActual);
        textoActual = nuevoTexto;
        Console.WriteLine("Texto modificado correctamente.");
    }

    public void Deshacer()
    {
        string? estadoAnterior = historial.Pop();
        if (estadoAnterior == null)
        {
            Console.WriteLine("No hay cambios para deshacer.");
            return;
        }
        textoActual = estadoAnterior;
        Console.WriteLine("Modificación deshecha.");
    }

    public void MostrarTexto()
    {
        Console.WriteLine("\\nDOCUMENTO ACTUAL");
        Console.WriteLine(textoActual == "" ? "(Documento vacío)" : textoActual);
    }

    public void ConsultarEstadoAnterior()
    {
        string? estado = historial.Peek();
        Console.WriteLine(estado == null ? "No hay historial."
            : estado == "" ? "(Documento vacío)" : estado);
    }

    public void MostrarHistorial() => historial.Mostrar();
    public int CantidadEstados() => historial.Count();

    public void VaciarHistorial()
    {
        historial.Clear();
        Console.WriteLine("Historial eliminado.");
    }
}

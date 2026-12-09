public class Navegador
{
    private string paginaActual = "google.com";
    private readonly Pila pilaAtras = new Pila();
    private readonly Pila pilaAdelante = new Pila();

    /// <summary>Visita una página nueva y descarta el historial Adelante.</summary>
    public void VisitarPagina(string direccion)
    {
        if (string.IsNullOrWhiteSpace(direccion))
        {
            Console.WriteLine("La dirección no puede estar vacía.");
            return;
        }

        direccion = direccion.Trim();
        if (string.Equals(direccion, paginaActual, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Ya estás en esa página. No se modificó el historial.");
            return;
        }

        pilaAtras.Push(paginaActual);
        paginaActual = direccion;
        pilaAdelante.Clear();
        Console.WriteLine($"Página visitada: {paginaActual}");
    }

    /// <summary>Vuelve a la página anterior.</summary>
    public void Retroceder()
    {
        string? anterior = pilaAtras.Pop();
        if (anterior == null)
        {
            Console.WriteLine("No hay páginas anteriores.");
            return;
        }

        pilaAdelante.Push(paginaActual);
        paginaActual = anterior;
        Console.WriteLine($"Página actual: {paginaActual}");
    }

    /// <summary>Avanza a la página siguiente del historial.</summary>
    public void Avanzar()
    {
        string? siguiente = pilaAdelante.Pop();
        if (siguiente == null)
        {
            Console.WriteLine("No hay páginas siguientes.");
            return;
        }

        pilaAtras.Push(paginaActual);
        paginaActual = siguiente;
        Console.WriteLine($"Página actual: {paginaActual}");
    }

    public void MostrarPaginaActual() =>
        Console.WriteLine($"Página actual: {paginaActual}");

    public void MostrarHistorialAtras()
    {
        Console.WriteLine("\n=== HISTORIAL ATRÁS (CIMA A BASE) ===");
        pilaAtras.Mostrar();
    }

    public void MostrarHistorialAdelante()
    {
        Console.WriteLine("\n=== HISTORIAL ADELANTE (CIMA A BASE) ===");
        pilaAdelante.Mostrar();
    }

    /// <summary>Cuenta las páginas almacenadas en ambas pilas; no incluye la actual.</summary>
    public void ContarPaginas() =>
        Console.WriteLine($"Páginas almacenadas: {pilaAtras.Count() + pilaAdelante.Count()} " +
                          $"(Atrás: {pilaAtras.Count()}, Adelante: {pilaAdelante.Count()})");

    /// <summary>Vacía ambas pilas y conserva la página actual.</summary>
    public void LimpiarHistorial()
    {
        pilaAtras.Clear();
        pilaAdelante.Clear();
        Console.WriteLine("Historial eliminado. La página actual se conserva.");
    }
}

public class GestorImpresion
{
    private readonly ColaImpresion pendientes = new ColaImpresion();
    private int siguienteCodigo = 1;
    private int trabajosImpresos = 0;
    private int paginasImpresas = 0;

    /// <summary>Genera el código consecutivo y registra un trabajo.</summary>
    public void RegistrarTrabajo(string usuario, string documento, int paginas)
    {
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(documento) || paginas <= 0)
        {
            Console.WriteLine("Datos inválidos. Usuario/documento son obligatorios y páginas debe ser mayor que cero.");
            return;
        }

        TrabajoImpresion trabajo = new TrabajoImpresion(
            siguienteCodigo, usuario.Trim(), documento.Trim(), paginas);
        siguienteCodigo++;
        pendientes.Enqueue(trabajo);
        Console.WriteLine($"Trabajo registrado: {trabajo}");
    }

    /// <summary>Imprime el primero de la cola y actualiza las estadísticas.</summary>
    public void ImprimirSiguiente()
    {
        TrabajoImpresion? trabajo = pendientes.Dequeue();
        if (trabajo == null)
        {
            Console.WriteLine("No hay trabajos pendientes para imprimir.");
            return;
        }

        trabajosImpresos++;
        paginasImpresas += trabajo.Paginas;
        Console.WriteLine($"Imprimiendo: {trabajo}");
    }

    /// <summary>Consulta el próximo trabajo sin retirarlo.</summary>
    public void ConsultarProximo()
    {
        TrabajoImpresion? trabajo = pendientes.Peek();
        Console.WriteLine(trabajo == null
            ? "No hay trabajos pendientes."
            : $"Próximo trabajo: {trabajo}");
    }

    public void MostrarPendientes()
    {
        Console.WriteLine("\n=== TRABAJOS PENDIENTES (ORDEN FIFO) ===");
        pendientes.Mostrar();
    }

    public void ContarPendientes() =>
        Console.WriteLine($"Trabajos pendientes: {pendientes.Count()}");

    public void TotalPaginasPendientes() =>
        Console.WriteLine($"Total de páginas pendientes: {pendientes.TotalPaginasPendientes()}");

    public void MostrarEstadisticas()
    {
        Console.WriteLine("\n=== ESTADÍSTICAS ===");
        Console.WriteLine($"Trabajos impresos: {trabajosImpresos}");
        Console.WriteLine($"Páginas impresas: {paginasImpresas}");
        Console.WriteLine($"Trabajos pendientes: {pendientes.Count()}");
        Console.WriteLine($"Páginas pendientes: {pendientes.TotalPaginasPendientes()}");
    }

    /// <summary>Vacía la cola sin modificar las estadísticas de impresión ni reutilizar códigos.</summary>
    public void CancelarPendientes()
    {
        pendientes.Clear();
        Console.WriteLine("Trabajos pendientes cancelados. Las estadísticas de impresión se conservan.");
    }
}

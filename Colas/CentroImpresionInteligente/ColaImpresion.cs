public class ColaImpresion
{
    private Nodo? frente;
    private Nodo? final;
    private int cantidad;

    public ColaImpresion()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }

    public bool IsEmpty() => frente == null;
    public int Count() => cantidad;

    /// <summary>Agrega un trabajo al final de la cola.</summary>
    public void Enqueue(TrabajoImpresion trabajo)
    {
        Nodo nuevo = new Nodo(trabajo);
        if (final == null)
            frente = nuevo;
        else
            final.Siguiente = nuevo;

        final = nuevo;
        cantidad++;
    }

    /// <summary>Retira y devuelve el primer trabajo de la cola.</summary>
    public TrabajoImpresion? Dequeue()
    {
        if (frente == null) return null;

        TrabajoImpresion dato = frente.Dato;
        frente = frente.Siguiente;
        cantidad--;

        if (frente == null) final = null;
        return dato;
    }

    /// <summary>Consulta el primer trabajo sin retirarlo.</summary>
    public TrabajoImpresion? Peek() => frente?.Dato;

    /// <summary>Muestra los trabajos pendientes en orden FIFO.</summary>
    public void Mostrar()
    {
        if (IsEmpty())
        {
            Console.WriteLine("No hay trabajos pendientes.");
            return;
        }

        Nodo? actual = frente;
        int posicion = 1;
        while (actual != null)
        {
            Console.WriteLine($"{posicion}. {actual.Dato}");
            actual = actual.Siguiente;
            posicion++;
        }
    }

    /// <summary>Suma las páginas de los trabajos pendientes sin modificar la cola.</summary>
    public int TotalPaginasPendientes()
    {
        int total = 0;
        Nodo? actual = frente;
        while (actual != null)
        {
            total += actual.Dato.Paginas;
            actual = actual.Siguiente;
        }
        return total;
    }

    /// <summary>Desvincula todos los nodos y reinicia las referencias de la cola.</summary>
    public void Clear()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }
}

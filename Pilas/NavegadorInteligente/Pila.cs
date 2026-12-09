public class Pila
{
    private Nodo? cima;
    private int cantidad;

    public Pila()
    {
        cima = null;
        cantidad = 0;
    }

    public bool IsEmpty() => cima == null;

    /// <summary>Inserta una dirección en la cima.</summary>
    public void Push(string dato)
    {
        Nodo nuevo = new Nodo(dato);
        nuevo.Siguiente = cima;
        cima = nuevo;
        cantidad++;
    }

    /// <summary>Retira y devuelve la dirección de la cima.</summary>
    public string? Pop()
    {
        if (cima == null) return null;
        string dato = cima.Dato;
        cima = cima.Siguiente;
        cantidad--;
        return dato;
    }

    /// <summary>Consulta la cima sin retirarla.</summary>
    public string? Peek() => cima == null ? null : cima.Dato;

    public int Count() => cantidad;

    /// <summary>Muestra la pila desde la cima hasta la base.</summary>
    public void Mostrar()
    {
        if (IsEmpty())
        {
            Console.WriteLine("Historial vacío.");
            return;
        }

        Nodo? actual = cima;
        int posicion = 1;
        while (actual != null)
        {
            Console.WriteLine($"{posicion}. {actual.Dato}");
            actual = actual.Siguiente;
            posicion++;
        }
    }

    /// <summary>Vacía la pila.</summary>
    public void Clear()
    {
        cima = null;
        cantidad = 0;
    }
}

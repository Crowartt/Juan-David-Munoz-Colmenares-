public class Cola
{
    private Nodo? frente;
    private Nodo? final;
    private int cantidad;

    public Cola() { frente = null; final = null; cantidad = 0; }
    public bool IsEmpty() => frente == null;
    public int Count() => cantidad;

    public void Enqueue(Turno turno)
    {
        Nodo nuevo = new Nodo(turno);
        if (final == null) frente = nuevo;
        else final.Siguiente = nuevo;
        final = nuevo;
        cantidad++;
    }

    public Turno? Dequeue()
    {
        if (frente == null) return null;
        Turno dato = frente.Dato;
        frente = frente.Siguiente;
        cantidad--;
        if (frente == null) final = null;
        return dato;
    }

    public Turno? Peek() => frente?.Dato;

    public void Mostrar()
    {
        if (IsEmpty()) { Console.WriteLine("No hay turnos pendientes."); return; }
        Nodo? actual = frente;
        int posicion = 1;
        while (actual != null)
        {
            Console.WriteLine($"{posicion}. {actual.Dato}");
            actual = actual.Siguiente;
            posicion++;
        }
    }

    public void Clear() { frente = null; final = null; cantidad = 0; }
}

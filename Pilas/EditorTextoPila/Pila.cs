public class Pila
{
    private Nodo? cima;
    private int cantidad;

    public Pila() { cima = null; cantidad = 0; }
    public bool IsEmpty() => cima == null;

    public void Push(string dato)
    {
        Nodo nuevo = new Nodo(dato);
        nuevo.Siguiente = cima;
        cima = nuevo;
        cantidad++;
    }

    public string? Pop()
    {
        if (cima == null) return null;
        string dato = cima.Dato;
        cima = cima.Siguiente;
        cantidad--;
        return dato;
    }

    public string? Peek() => cima == null ? null : cima.Dato;
    public int Count() => cantidad;

    public void Mostrar()
    {
        if (IsEmpty()) { Console.WriteLine("La pila está vacía."); return; }
        Nodo? actual = cima;
        int posicion = 1;
        Console.WriteLine("\\nHISTORIAL DE TEXTOS");
        while (actual != null)
        {
            string texto = actual.Dato == "" ? "(Documento vacío)" : actual.Dato;
            Console.WriteLine($"{posicion}. {texto}");
            actual = actual.Siguiente;
            posicion++;
        }
    }

    public void Clear() { cima = null; cantidad = 0; }
}

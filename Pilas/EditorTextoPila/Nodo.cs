public class Nodo
{
    public string Dato { get; }
    public Nodo? Siguiente { get; set; }

    public Nodo(string dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}

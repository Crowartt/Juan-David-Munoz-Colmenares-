public class Nodo
{
    public TrabajoImpresion Dato { get; }
    public Nodo? Siguiente { get; set; }

    public Nodo(TrabajoImpresion dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}

public class Nodo
{
    public Turno Dato { get; }
    public Nodo? Siguiente { get; set; }

    public Nodo(Turno dato) { Dato = dato; Siguiente = null; }
}

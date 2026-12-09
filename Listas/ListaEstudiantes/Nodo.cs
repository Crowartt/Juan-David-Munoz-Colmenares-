public class Nodo
{
    public Estudiante Dato { get; }
    public Nodo? Siguiente { get; set; }

    public Nodo(Estudiante estudiante)
    {
        Dato = estudiante;
        Siguiente = null;
    }
}

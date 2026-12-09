public class NodoProducto
{
    public Producto Dato { get; }
    public NodoProducto? Siguiente { get; set; }

    public NodoProducto(Producto producto)
    {
        Dato = producto;
        Siguiente = null;
    }
}

public class Producto
{
    public int Codigo { get; }
    public string Nombre { get; }
    public string Categoria { get; }
    public decimal Precio { get; }
    public int Cantidad { get; private set; }

    public Producto(int codigo, string nombre, string categoria, decimal precio, int cantidad)
    {
        Codigo = codigo;
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Cantidad = cantidad;
    }

    /// <summary>Actualiza las existencias si la cantidad no es negativa.</summary>
    public bool ActualizarCantidad(int nuevaCantidad)
    {
        if (nuevaCantidad < 0) return false;
        Cantidad = nuevaCantidad;
        return true;
    }

    public override string ToString() =>
        $"Código: {Codigo} | Producto: {Nombre} | Categoría: {Categoria} | Precio: {Precio:C0} | Cantidad: {Cantidad}";
}

public class ListaProductos
{
    private NodoProducto? cabeza;

    /// <summary>Indica si la lista está vacía.</summary>
    public bool EstaVacia() => cabeza == null;

    /// <summary>Busca un producto por código.</summary>
    public Producto? BuscarProducto(int codigo)
    {
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo) return actual.Dato;
            actual = actual.Siguiente;
        }
        return null;
    }

    /// <summary>Inserta un producto al comienzo; rechaza códigos repetidos.</summary>
    public bool InsertarInicio(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null) return false;
        NodoProducto nuevo = new NodoProducto(producto);
        nuevo.Siguiente = cabeza;
        cabeza = nuevo;
        return true;
    }

    /// <summary>Inserta un producto al final; rechaza códigos repetidos.</summary>
    public bool InsertarFinal(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null) return false;
        NodoProducto nuevo = new NodoProducto(producto);

        if (cabeza == null)
        {
            cabeza = nuevo;
            return true;
        }

        NodoProducto actual = cabeza;
        while (actual.Siguiente != null) actual = actual.Siguiente;
        actual.Siguiente = nuevo;
        return true;
    }

    /// <summary>Muestra todos los productos en el orden de la lista.</summary>
    public void MostrarProductos()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        NodoProducto? actual = cabeza;
        Console.WriteLine("\n=== PRODUCTOS DEL INVENTARIO ===");
        while (actual != null)
        {
            Console.WriteLine(actual.Dato);
            actual = actual.Siguiente;
        }
    }

    /// <summary>Elimina un producto por código sin perder los demás enlaces.</summary>
    public bool EliminarProducto(int codigo)
    {
        if (cabeza == null) return false;

        if (cabeza.Dato.Codigo == codigo)
        {
            cabeza = cabeza.Siguiente;
            return true;
        }

        NodoProducto anterior = cabeza;
        NodoProducto? actual = cabeza.Siguiente;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                anterior.Siguiente = actual.Siguiente;
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }
        return false;
    }

    /// <summary>Actualiza las existencias de un producto.</summary>
    public bool ActualizarCantidad(int codigo, int nuevaCantidad)
    {
        if (nuevaCantidad < 0) return false;
        Producto? producto = BuscarProducto(codigo);
        return producto != null && producto.ActualizarCantidad(nuevaCantidad);
    }

    /// <summary>Cuenta los nodos de la lista.</summary>
    public int ContarProductos()
    {
        int contador = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }
        return contador;
    }

    /// <summary>Calcula la suma de precio por cantidad de todos los productos.</summary>
    public decimal CalcularValorInventario()
    {
        decimal total = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            total += actual.Dato.Precio * actual.Dato.Cantidad;
            actual = actual.Siguiente;
        }
        return total;
    }

    /// <summary>Muestra el producto con mayor precio unitario.</summary>
    public void ProductoMasCaro()
    {
        if (cabeza == null)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        Producto mayor = cabeza.Dato;
        NodoProducto? actual = cabeza.Siguiente;
        while (actual != null)
        {
            if (actual.Dato.Precio > mayor.Precio) mayor = actual.Dato;
            actual = actual.Siguiente;
        }
        Console.WriteLine($"Producto más caro: {mayor.Nombre} - {mayor.Precio:C0}");
    }

    /// <summary>Muestra los productos con menos de cinco unidades.</summary>
    public void ProductosBajoStock()
    {
        bool encontrado = false;
        NodoProducto? actual = cabeza;
        Console.WriteLine("\n=== PRODUCTOS CON BAJO STOCK (MENOS DE 5) ===");
        while (actual != null)
        {
            if (actual.Dato.Cantidad < 5)
            {
                Console.WriteLine(actual.Dato);
                encontrado = true;
            }
            actual = actual.Siguiente;
        }
        if (!encontrado) Console.WriteLine("No hay productos con bajo stock.");
    }
}

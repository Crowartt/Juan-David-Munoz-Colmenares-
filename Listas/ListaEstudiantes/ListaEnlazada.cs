public class ListaEnlazada
{
    private Nodo? cabeza;

    public bool EstaVacia() => cabeza == null;

    public Estudiante? Buscar(int codigo)
    {
        Nodo? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo) return actual.Dato;
            actual = actual.Siguiente;
        }
        return null;
    }

    public bool InsertarInicio(Estudiante estudiante)
    {
        if (Buscar(estudiante.Codigo) != null) return false;
        Nodo nuevo = new Nodo(estudiante);
        nuevo.Siguiente = cabeza;
        cabeza = nuevo;
        return true;
    }

    public bool InsertarFinal(Estudiante estudiante)
    {
        if (Buscar(estudiante.Codigo) != null) return false;
        Nodo nuevo = new Nodo(estudiante);
        if (cabeza == null) { cabeza = nuevo; return true; }

        Nodo actual = cabeza;
        while (actual.Siguiente != null) actual = actual.Siguiente;
        actual.Siguiente = nuevo;
        return true;
    }

    public void Mostrar()
    {
        if (EstaVacia()) { Console.WriteLine("La lista está vacía."); return; }
        Nodo? actual = cabeza;
        Console.WriteLine("\\nLISTADO DE ESTUDIANTES");
        while (actual != null)
        {
            Console.WriteLine(actual.Dato);
            actual = actual.Siguiente;
        }
    }

    public bool Eliminar(int codigo)
    {
        if (cabeza == null) return false;
        if (cabeza.Dato.Codigo == codigo)
        {
            cabeza = cabeza.Siguiente;
            return true;
        }

        Nodo anterior = cabeza;
        Nodo? actual = cabeza.Siguiente;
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

    public int Contar()
    {
        int contador = 0;
        Nodo? actual = cabeza;
        while (actual != null) { contador++; actual = actual.Siguiente; }
        return contador;
    }

    public double? CalcularPromedio()
    {
        double suma = 0;
        int contador = 0;
        Nodo? actual = cabeza;
        while (actual != null)
        {
            suma += actual.Dato.Nota;
            contador++;
            actual = actual.Siguiente;
        }
        return contador == 0 ? null : suma / contador;
    }
}

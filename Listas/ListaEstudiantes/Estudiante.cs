public class Estudiante
{
    public int Codigo { get; }
    public string Nombre { get; }
    public double Nota { get; }

    public Estudiante(int codigo, string nombre, double nota)
    {
        Codigo = codigo;
        Nombre = nombre;
        Nota = nota;
    }

    public override string ToString() =>
        $"Código: {Codigo} | Nombre: {Nombre} | Nota: {Nota:F2}";
}

public class Turno
{
    public int Numero { get; }
    public string Nombre { get; }
    public string Motivo { get; }

    public Turno(int numero, string nombre, string motivo)
    {
        Numero = numero;
        Nombre = nombre;
        Motivo = motivo;
    }

    public override string ToString() => $"T{Numero:D3} | {Nombre} | {Motivo}";
}

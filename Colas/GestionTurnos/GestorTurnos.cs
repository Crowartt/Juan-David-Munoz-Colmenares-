/// <summary>Administra el registro, atención y estadísticas de turnos.</summary>
public class GestorTurnos
{
    private readonly Cola pendientes = new Cola();
    private int siguienteNumero = 1;
    private int atendidos = 0;

    public void Registrar(string nombre, string motivo)
    {
        Turno turno = new Turno(siguienteNumero, nombre, motivo);
        siguienteNumero++;
        pendientes.Enqueue(turno);
        Console.WriteLine($"Turno asignado: {turno}");
    }

    public void Atender()
    {
        Turno? turno = pendientes.Dequeue();
        if (turno == null) { Console.WriteLine("No hay usuarios por atender."); return; }
        atendidos++;
        Console.WriteLine($"Atendiendo: {turno}");
    }

    public void ConsultarProximo()
    {
        Turno? turno = pendientes.Peek();
        Console.WriteLine(turno == null ? "No hay turnos pendientes." : $"Próximo turno: {turno}");
    }

    public void MostrarPendientes() => pendientes.Mostrar();

    public void MostrarEstadisticas()
    {
        Console.WriteLine($"Pendientes: {pendientes.Count()}");
        Console.WriteLine($"Atendidos: {atendidos}");
    }

    public void CancelarPendientes()
    {
        pendientes.Clear();
        Console.WriteLine("Turnos pendientes cancelados.");
    }
}

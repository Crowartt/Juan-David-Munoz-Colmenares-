public class TrabajoImpresion
{
    public int Codigo { get; }
    public string Usuario { get; }
    public string Documento { get; }
    public int Paginas { get; }

    public TrabajoImpresion(int codigo, string usuario, string documento, int paginas)
    {
        Codigo = codigo;
        Usuario = usuario;
        Documento = documento;
        Paginas = paginas;
    }

    public override string ToString() =>
        $"Trabajo {Codigo} | Usuario: {Usuario} | Documento: {Documento} | Páginas: {Paginas}";
}

namespace Libreria.ViewModels;

/// <summary>Datos de un libro para mostrar en listados y tarjetas.</summary>
public class LibroListaViewModel
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public bool StockBajo { get; set; }
}

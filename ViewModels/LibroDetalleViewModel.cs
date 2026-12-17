namespace Libreria.ViewModels;

/// <summary>Datos de un libro para las pantallas de detalle y eliminación.</summary>
public class LibroDetalleViewModel
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public string Autor { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string? Editorial { get; set; }
}

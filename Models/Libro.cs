using System.ComponentModel.DataAnnotations;

namespace Libreria.Models;

public class Libro
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Isbn { get; set; }

    [Range(0.01, 100000, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal Precio { get; set; }

    [Range(0, 100000)]
    public int Stock { get; set; }

    [Display(Name = "Stock mínimo")]
    public int StockMinimo { get; set; } = 5;

    [Display(Name = "Autor")]
    public int AutorId { get; set; }
    public Autor? Autor { get; set; }

    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    [Display(Name = "Editorial")]
    public int? EditorialId { get; set; }     // opcional, para no romper el formulario actual
    public Editorial? Editorial { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace Libreria.Models;

public class Libro
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El título debe tener entre 2 y 150 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(20)]
    [RegularExpression(@"^(\d{10}|\d{13})?$", ErrorMessage = "El ISBN debe tener 10 o 13 dígitos (solo números)")]
    public string? Isbn { get; set; }

    [Range(0.01, 100000, ErrorMessage = "El precio debe estar entre 0.01 y 100000")]
    public decimal Precio { get; set; }

    [Range(0, 100000, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }

    [Display(Name = "Stock mínimo")]
    [Range(0, 1000, ErrorMessage = "El stock mínimo debe estar entre 0 y 1000")]
    public int StockMinimo { get; set; } = 5;

    [Display(Name = "Autor")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un autor")]
    public int AutorId { get; set; }
    public Autor? Autor { get; set; }

    [Display(Name = "Categoría")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría")]
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    [Display(Name = "Editorial")]
    public int? EditorialId { get; set; }     // opcional, para no romper el formulario actual
    public Editorial? Editorial { get; set; }
}

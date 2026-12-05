using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
    [Column(TypeName = "numeric(10,2)")]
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
}

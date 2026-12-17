using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Libreria.ViewModels;

/// <summary>
/// ViewModel del formulario de libros (crear y editar).
/// Solo contiene los campos que el usuario puede enviar: protege contra over-posting.
/// </summary>
public class LibroFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El título debe tener entre 2 y 150 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(20)]
    [RegularExpression(@"^(\d{10}|\d{13})?$", ErrorMessage = "El ISBN debe tener 10 o 13 dígitos (solo números)")]
    public string? Isbn { get; set; }

    // Validación financiera (ODS 8): rango positivo y máximo 2 decimales
    [Display(Name = "Precio (Bs.)")]
    [Range(0.01, 100000, ErrorMessage = "El precio debe estar entre 0.01 y 100000")]
    [RegularExpression(@"^\d{1,6}([.,]\d{1,2})?$", ErrorMessage = "El precio admite como máximo 2 decimales")]
    public decimal Precio { get; set; }

    // Validación de cantidades (ODS 8): no se permiten negativos
    [Range(0, 100000, ErrorMessage = "El stock debe estar entre 0 y 100000")]
    public int Stock { get; set; }

    [Display(Name = "Stock mínimo")]
    [Range(0, 1000, ErrorMessage = "El stock mínimo debe estar entre 0 y 1000")]
    public int StockMinimo { get; set; } = 5;

    [Display(Name = "Autor")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un autor")]
    public int AutorId { get; set; }

    [Display(Name = "Categoría")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría")]
    public int CategoriaId { get; set; }

    // Listas para los desplegables: no se validan ni vienen del usuario
    [ValidateNever]
    public IEnumerable<SelectListItem> Autores { get; set; } = new List<SelectListItem>();

    [ValidateNever]
    public IEnumerable<SelectListItem> Categorias { get; set; } = new List<SelectListItem>();
}

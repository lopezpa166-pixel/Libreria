using System.ComponentModel.DataAnnotations;

namespace Libreria.ViewModels;

public class AutorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(60, ErrorMessage = "La nacionalidad admite hasta 60 caracteres")]
    public string? Nacionalidad { get; set; }
}

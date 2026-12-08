using System.ComponentModel.DataAnnotations;

namespace Libreria.Models;

public class Editorial
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Pais { get; set; }

    public List<Libro> Libros { get; set; } = new();
}

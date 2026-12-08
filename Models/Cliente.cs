using System.ComponentModel.DataAnnotations;

namespace Libreria.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Ci { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Correo no válido")]
    [StringLength(100)]
    public string? Email { get; set; }

    public List<Venta> Ventas { get; set; } = new();
}

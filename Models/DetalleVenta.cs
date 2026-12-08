using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Libreria.Models;

public class DetalleVenta
{
    public int Id { get; set; }

    public int VentaId { get; set; }
    public Venta? Venta { get; set; }

    public int LibroId { get; set; }
    public Libro? Libro { get; set; }

    [Range(1, 10000, ErrorMessage = "La cantidad debe ser al menos 1")]
    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }               // precisión en el DbContext

    [NotMapped]
    public decimal Subtotal => Cantidad * PrecioUnitario;     // se calcula, no es columna
}

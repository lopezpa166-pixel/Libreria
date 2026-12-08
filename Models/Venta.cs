namespace Libreria.Models;

public class Venta
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;   // UTC: lo exige PostgreSQL

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public decimal Total { get; set; }                        // precisión en el DbContext

    public List<DetalleVenta> Detalles { get; set; } = new();
}

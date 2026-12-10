using Libreria.Models;

namespace Libreria.Interfaces;

/// <summary>
/// Repositorio específico de Libro: consultas que necesitan cargar autor, categoría, etc.
/// </summary>
public interface ILibroRepository : IRepository<Libro>
{
    Task<IEnumerable<Libro>> BuscarAsync(string? texto);
    Task<Libro?> GetDetalleAsync(int id);
    Task<IEnumerable<Libro>> GetMasBaratosAsync(int cantidad);
}

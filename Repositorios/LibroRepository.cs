using Libreria.Data;
using Libreria.Interfaces;
using Libreria.Models;
using Microsoft.EntityFrameworkCore;

namespace Libreria.Repositorios;

public class LibroRepository : Repository<Libro>, ILibroRepository
{
    public LibroRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Libro>> BuscarAsync(string? texto)
    {
        var query = _dbSet.AsNoTracking()
            .Include(l => l.Autor)
            .Include(l => l.Categoria)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
            query = query.Where(l => EF.Functions.ILike(l.Titulo, $"%{texto}%"));

        return await query.OrderBy(l => l.Titulo).ToListAsync();
    }

    public async Task<Libro?> GetDetalleAsync(int id) =>
        await _dbSet.AsNoTracking()
            .Include(l => l.Autor)
            .Include(l => l.Categoria)
            .Include(l => l.Editorial)
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<IEnumerable<Libro>> GetMasBaratosAsync(int cantidad) =>
        await _dbSet.AsNoTracking()
            .Include(l => l.Autor)
            .OrderBy(l => l.Precio)
            .Take(cantidad)
            .ToListAsync();
}

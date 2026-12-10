using System.Linq.Expressions;

namespace Libreria.Interfaces;

/// <summary>
/// Contrato genérico con las operaciones CRUD base.
/// Los controladores dependen de esta interfaz y no de DbContext.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);

    /// <returns>true si se eliminó; false si no se pudo (por ejemplo, tiene registros relacionados).</returns>
    Task<bool> DeleteAsync(T entity);
}

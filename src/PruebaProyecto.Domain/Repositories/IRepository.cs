// Archivo placeholder para repositorios
namespace PruebaProyecto.Domain.Repositories
{
    /// <summary>
    /// Interfaz base para todos los repositorios.
    /// Defina aquí las operaciones comunes (CRUD).
    /// </summary>
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
    }
}

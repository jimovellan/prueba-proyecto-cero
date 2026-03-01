// Archivo placeholder para acceso a datos
namespace PruebaProyecto.Infrastructure.DataAccess
{
    /// <summary>
    /// Añada aquí el contexto de Entity Framework Core.
    /// Este será el punto de acceso a la base de datos.
    /// </summary>
    public interface IDbContext
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

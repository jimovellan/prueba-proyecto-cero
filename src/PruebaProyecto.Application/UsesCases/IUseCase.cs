// Archivo placeholder para casos de uso
namespace PruebaProyecto.Application.UsesCases
{
    /// <summary>
    /// Añada aquí sus casos de uso (Use Cases).
    /// Implementan la lógica de negocio de la aplicación.
    /// </summary>
    public interface IUseCase<TRequest, TResponse>
    {
        Task<TResponse> ExecuteAsync(TRequest request, CancellationToken cancellationToken = default);
    }
}

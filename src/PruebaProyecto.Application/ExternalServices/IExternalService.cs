// Archivo placeholder para servicios externos
namespace PruebaProyecto.Application.ExternalServices
{
    /// <summary>
    /// Añada aquí las interfaces de servicios externos.
    /// Ejemplo: IEmailService, IPushNotificationService, etc.
    /// </summary>
    public interface IExternalService
    {
        Task ExecuteAsync(CancellationToken cancellationToken = default);
    }
}

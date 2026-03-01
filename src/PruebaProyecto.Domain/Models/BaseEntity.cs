// Archivo placeholder para modelos de dominio
namespace PruebaProyecto.Domain.Models
{
    /// <summary>
    /// Añada aquí sus modelos de dominio.
    /// Ejemplo: User, Product, Order, etc.
    /// </summary>
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

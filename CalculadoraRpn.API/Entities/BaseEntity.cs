using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalculadoraRpn.API.Entities
{
    // Clase base abstracta de la que heredan todas las tablas para compartir Id y fecha de creación
    public abstract class BaseEntity
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("create_date")]
        public DateTime CreateDate { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalculadoraRpn.API.Entities
{
    // Guarda el estado de la pila por cada token procesado dentro de una operación
    [Table("pasos")]
    public class PasoEntity : BaseEntity
    {
        [Column("orden")]
        public int Orden { get; set; }

        [Required]
        [Column("token")]
        public string Token { get; set; } = string.Empty;

        [Required]
        [Column("estado_pila")]
        public string EstadoPila { get; set; } = string.Empty;

        // Llave foránea hacia la operación padre
        [Column("operacion_id")]
        public Guid OperacionId { get; set; }

        [ForeignKey(nameof(OperacionId))]
        public virtual OperacionEntity? Operacion { get; set; }
    }
}

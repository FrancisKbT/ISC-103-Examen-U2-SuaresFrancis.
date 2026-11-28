using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalculadoraRpn.API.Entities
{
    // Representa cada expresión RPN evaluada (tanto válidas como inválidas) en la tabla operaciones
    [Table("operaciones")]
    public class OperacionEntity : BaseEntity
    {
        [Required]
        [StringLength(200)]
        [Column("expresion")]
        public string Expresion { get; set; } = string.Empty;

        [Column("resultado")]
        public decimal? Resultado { get; set; }

        [Column("es_valida")]
        public bool EsValida { get; set; }

        [Column("mensaje_error")]
        public string? MensajeError { get; set; }

        // Propiedad de navegación para la relación uno a muchos con PasoEntity
        public virtual ICollection<PasoEntity> Pasos { get; set; } = new List<PasoEntity>();
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class Candidatura
    {
        [Key]
        public int CandidaturaId { get; set; }

        [ForeignKey("Oferta")]
        public int OfertaId { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }

        public DateTime FechaPostulacion { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(1000)]
        public string Observaciones { get; set; }

        // Relaciones
        public virtual Oferta Oferta { get; set; }
        public virtual Usuario Usuario { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class Comentario
    {
        [Key]
        public int ComentarioId { get; set; }

        [ForeignKey("Publicacion")]
        public int PublicacionId { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El contenido es requerido")]
        [StringLength(2000)]
        public string Contenido { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        // Relaciones
        public virtual Publicacion Publicacion { get; set; }
        public virtual Usuario Usuario { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class Publicacion
    {
        [Key]
        public int PublicacionId { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El contenido es requerido")]
        [StringLength(5000, MinimumLength = 1, ErrorMessage = "El contenido debe tener entre 1 y 5000 caracteres")]
        public string Contenido { get; set; }

        public string Imagen { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Estado { get; set; } = "Activa";

        // Relaciones
        public virtual Usuario Usuario { get; set; }
        public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
    }
}

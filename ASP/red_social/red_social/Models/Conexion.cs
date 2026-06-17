using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class Conexion
    {
        [Key]
        public int ConexionId { get; set; }

        [ForeignKey("UsuarioSeguidor")]
        public int UsuarioIdSeguidor { get; set; }

        [ForeignKey("UsuarioSeguido")]
        public int UsuarioIdSeguido { get; set; }

        public DateTime FechaConexion { get; set; } = DateTime.Now;

        // Relaciones
        public virtual Usuario UsuarioSeguidor { get; set; }
        public virtual Usuario UsuarioSeguido { get; set; }
    }
}

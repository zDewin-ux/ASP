using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class Usuario
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "El correo no es válido")]
        [StringLength(255)]
        public string Email { get; set; }

        [Required(ErrorMessage = "El usuario es requerido")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 100 caracteres")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [StringLength(int.MaxValue, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string PasswordHash { get; set; }

        [StringLength(100)]
        public string Nombres { get; set; }

        [StringLength(100)]
        public string Apellidos { get; set; }

        public string FotoPerfil { get; set; }

        [StringLength(500)]
        public string Biografia { get; set; }

        [StringLength(20)]
        [Phone(ErrorMessage = "El teléfono no es válido")]
        public string Telefono { get; set; }

        [ForeignKey("Rol")]
        public int RolId { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        // Relaciones
        public virtual Rol Rol { get; set; }
        public virtual ICollection<Publicacion> Publicaciones { get; set; } = new List<Publicacion>();
        public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
        public virtual ICollection<Conexion> ConexionesSeguidor { get; set; } = new List<Conexion>();
        public virtual ICollection<Conexion> ConexionesSeguido { get; set; } = new List<Conexion>();
        public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
        public virtual ICollection<Candidatura> Candidaturas { get; set; } = new List<Candidatura>();
        public virtual PerfilEmpresa PerfilEmpresa { get; set; }
    }
}
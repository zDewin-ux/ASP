using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class PerfilEmpresa
    {
        [Key, ForeignKey("Usuario")]
        public int EmpresaId { get; set; }

        [Required(ErrorMessage = "El nombre de la empresa es requerido")]
        [StringLength(255)]
        public string NombreEmpresa { get; set; }

        [Url(ErrorMessage = "La URL no es válida")]
        public string SitioWeb { get; set; }

        [StringLength(100)]
        public string Industria { get; set; }

        [StringLength(50)]
        public string TamanoEmpresa { get; set; }

        public string Logo { get; set; }

        [StringLength(2000)]
        public string Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Relaciones
        public virtual Usuario Usuario { get; set; }
        public virtual ICollection<Oferta> Ofertas { get; set; } = new List<Oferta>();
    }
}
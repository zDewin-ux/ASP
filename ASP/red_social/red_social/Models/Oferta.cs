using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class Oferta
    {
        [Key]
        public int OfertaId { get; set; }

        [ForeignKey("PerfilEmpresa")]
        public int EmpresaId { get; set; }

        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(255)]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "La descripción es requerida")]
        [StringLength(5000)]
        public string Descripcion { get; set; }

        [StringLength(255)]
        public string Ubicacion { get; set; }

        [StringLength(50)]
        public string TipoContrato { get; set; }

        [Range(0, 999999.99, ErrorMessage = "El salario mínimo no es válido")]
        public decimal? SalarioMinimo { get; set; }

        [Range(0, 999999.99, ErrorMessage = "El salario máximo no es válido")]
        public decimal? SalarioMaximo { get; set; }

        public DateTime FechaPublicacion { get; set; } = DateTime.Now;

        public DateTime? FechaVencimiento { get; set; }

        [StringLength(50)]
        public string Estado { get; set; } = "Activa";

        // Relaciones
        public virtual PerfilEmpresa PerfilEmpresa { get; set; }
        public virtual ICollection<Candidatura> Candidaturas { get; set; } = new List<Candidatura>();
    }
}

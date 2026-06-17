using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class Factura
    {
        [Key]
        public int FacturaId { get; set; }

        [ForeignKey("Pedido")]
        public int PedidoId { get; set; }

        [Required(ErrorMessage = "El número de factura es requerido")]
        [StringLength(50)]
        public string NumeroFactura { get; set; }

        public DateTime FechaEmision { get; set; } = DateTime.Now;

        public DateTime? FechaVencimiento { get; set; }

        [Range(0.01, 999999.99, ErrorMessage = "El monto no es válido")]
        public decimal Monto { get; set; }

        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(1000)]
        public string Observaciones { get; set; }

        // Relaciones
        public virtual Pedido Pedido { get; set; }
    }
}

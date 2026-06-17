using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class Pedido
    {
        [Key]
        public int PedidoId { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }

        public DateTime FechaPedido { get; set; } = DateTime.Now;

        public DateTime? FechaEntrega { get; set; }

        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente";

        [Range(0.01, 999999.99, ErrorMessage = "El total debe ser mayor a 0")]
        public decimal Total { get; set; }

        [StringLength(1000)]
        public string Observaciones { get; set; }

        // Relaciones
        public virtual Usuario Usuario { get; set; }
        public virtual ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
        public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
    }
}

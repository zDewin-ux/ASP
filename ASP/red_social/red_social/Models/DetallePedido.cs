using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social.Models
{
    public class DetallePedido
    {
        [Key]
        public int DetallePedidoId { get; set; }

        [ForeignKey("Pedido")]
        public int PedidoId { get; set; }

        [Required(ErrorMessage = "El nombre del producto es requerido")]
        [StringLength(255)]
        public string NombreProducto { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Range(0.01, 999999.99, ErrorMessage = "El precio no es válido")]
        public decimal PrecioUnitario { get; set; }

        [Range(0.01, 999999.99, ErrorMessage = "El subtotal no es válido")]
        public decimal Subtotal { get; set; }

        // Relaciones
        public virtual Pedido Pedido { get; set; }
    }
}

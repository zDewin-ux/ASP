using System;
using System.Linq;
using System.Web.Mvc;
using red_social.Models;

namespace red_social.Controllers
{
    [Authorize]
    public class PedidosController : Controller
    {
        private RedSocialContext db = new RedSocialContext();

        // GET: Pedidos
        public ActionResult Index()
        {
            var pedidos = db.Pedidos
                .Include("Usuario")
                .Include("Detalles")
                .OrderByDescending(p => p.FechaPedido)
                .ToList();

            return View(pedidos);
        }

        // GET: Pedidos/Detalle/5
        public ActionResult Detalle(int id)
        {
            var pedido = db.Pedidos
                .Include("Usuario")
                .Include("Detalles")
                .Include("Facturas")
                .FirstOrDefault(p => p.PedidoId == id);

            if (pedido == null)
                return HttpNotFound();

            return View(pedido);
        }

        // GET: Pedidos/Crear
        public ActionResult Crear()
        {
            return View();
        }

        // POST: Pedidos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Pedido pedido)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    pedido.UsuarioId = 1; // Placeholder - obtener usuario autenticado
                    pedido.FechaPedido = DateTime.Now;
                    pedido.Estado = "Pendiente";

                    db.Pedidos.Add(pedido);
                    db.SaveChanges();

                    return RedirectToAction("Detalle", new { id = pedido.PedidoId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al crear pedido: " + ex.Message);
                }
            }

            return View(pedido);
        }

        // GET: Pedidos/Editar/5
        public ActionResult Editar(int id)
        {
            var pedido = db.Pedidos
                .Include("Detalles")
                .FirstOrDefault(p => p.PedidoId == id);

            if (pedido == null)
                return HttpNotFound();

            return View(pedido);
        }

        // POST: Pedidos/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(int id, Pedido pedidoActualizado)
        {
            var pedido = db.Pedidos
                .Include("Detalles")
                .FirstOrDefault(p => p.PedidoId == id);

            if (pedido == null)
                return HttpNotFound();

            // Solo permitir editar si está en estado Pendiente
            if (pedido.Estado != "Pendiente")
            {
                ModelState.AddModelError("", "Solo puede editar pedidos en estado Pendiente");
                return View(pedido);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    pedido.Estado = pedidoActualizado.Estado;
                    pedido.Observaciones = pedidoActualizado.Observaciones;
                    pedido.Total = pedidoActualizado.Total;

                    db.SaveChanges();
                    return RedirectToAction("Detalle", new { id = pedido.PedidoId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al editar: " + ex.Message);
                }
            }

            return View(pedido);
        }

        // POST: Pedidos/AgregarProducto
        [HttpPost]
        public ActionResult AgregarProducto(int pedidoId, string nombreProducto, int cantidad, decimal precioUnitario)
        {
            try
            {
                var pedido = db.Pedidos
                    .Include("Detalles")
                    .FirstOrDefault(p => p.PedidoId == pedidoId);

                if (pedido == null)
                    return Json(new { success = false, message = "Pedido no encontrado" });

                // Validar que el estado sea Pendiente
                if (pedido.Estado != "Pendiente")
                    return Json(new { success = false, message = "No puede agregar productos a un pedido no pendiente" });

                var detalle = new DetallePedido
                {
                    PedidoId = pedidoId,
                    NombreProducto = nombreProducto,
                    Cantidad = cantidad,
                    PrecioUnitario = precioUnitario,
                    Subtotal = cantidad * precioUnitario
                };

                db.DetallesPedidos.Add(detalle);

                // Recalcular total del pedido
                pedido.Total += detalle.Subtotal;

                db.SaveChanges();

                return Json(new { success = true, message = "Producto agregado correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // POST: Pedidos/EliminarProducto
        [HttpPost]
        public ActionResult EliminarProducto(int detallePedidoId)
        {
            try
            {
                var detalle = db.DetallesPedidos.FirstOrDefault(d => d.DetallePedidoId == detallePedidoId);
                if (detalle == null)
                    return Json(new { success = false, message = "Producto no encontrado" });

                var pedido = db.Pedidos
                    .Include("Detalles")
                    .FirstOrDefault(p => p.PedidoId == detalle.PedidoId);

                if (pedido.Estado != "Pendiente")
                    return Json(new { success = false, message = "No puede eliminar productos de un pedido no pendiente" });

                // Restar subtotal del total del pedido
                pedido.Total -= detalle.Subtotal;

                db.DetallesPedidos.Remove(detalle);
                db.SaveChanges();

                return Json(new { success = true, message = "Producto eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // GET: Pedidos/Eliminar/5
        public ActionResult Eliminar(int id)
        {
            var pedido = db.Pedidos
                .Include("Usuario")
                .FirstOrDefault(p => p.PedidoId == id);

            if (pedido == null)
                return HttpNotFound();

            return View(pedido);
        }

        // POST: Pedidos/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            try
            {
                var pedido = db.Pedidos
                    .Include("Detalles")
                    .FirstOrDefault(p => p.PedidoId == id);

                if (pedido == null)
                    return HttpNotFound();

                db.Pedidos.Remove(pedido);
                db.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al eliminar: " + ex.Message;
                return RedirectToAction("Eliminar", new { id = id });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

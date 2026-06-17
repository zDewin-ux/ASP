using System;
using System.Linq;
using System.Web.Mvc;
using red_social.Models;

namespace red_social.Controllers
{
    [Authorize]
    public class FacturasController : Controller
    {
        private RedSocialContext db = new RedSocialContext();

        // GET: Facturas
        public ActionResult Index()
        {
            var facturas = db.Facturas
                .Include("Pedido")
                .Include("Pedido.Usuario")
                .OrderByDescending(f => f.FechaEmision)
                .ToList();

            return View(facturas);
        }

        // GET: Facturas/Detalle/5
        public ActionResult Detalle(int id)
        {
            var factura = db.Facturas
                .Include("Pedido.Usuario")
                .Include("Pedido.Detalles")
                .FirstOrDefault(f => f.FacturaId == id);

            if (factura == null)
                return HttpNotFound();

            return View(factura);
        }

        // POST: Facturas/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(int pedidoId)
        {
            try
            {
                var pedido = db.Pedidos.FirstOrDefault(p => p.PedidoId == pedidoId);
                if (pedido == null)
                    return Json(new { success = false, message = "Pedido no encontrado" });

                // Validar que no exista factura previa
                var facturaExistente = db.Facturas.FirstOrDefault(f => f.PedidoId == pedidoId);
                if (facturaExistente != null)
                    return Json(new { success = false, message = "Ya existe una factura para este pedido" });

                var factura = new Factura
                {
                    PedidoId = pedidoId,
                    NumeroFactura = "FAC-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    FechaEmision = DateTime.Now,
                    FechaVencimiento = DateTime.Now.AddDays(30),
                    Monto = pedido.Total,
                    Estado = "Pendiente"
                };

                db.Facturas.Add(factura);
                db.SaveChanges();

                return Json(new { success = true, message = "Factura creada correctamente", facturaId = factura.FacturaId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // POST: Facturas/CambiarEstado
        [HttpPost]
        [Authorize(Roles = "Admin,Soporte")]
        public ActionResult CambiarEstado(int id, string nuevoEstado)
        {
            try
            {
                var factura = db.Facturas.FirstOrDefault(f => f.FacturaId == id);
                if (factura == null)
                    return Json(new { success = false, message = "Factura no encontrada" });

                var estadosValidos = new[] { "Pendiente", "Pagada", "Vencida", "Cancelada" };
                if (!estadosValidos.Contains(nuevoEstado))
                    return Json(new { success = false, message = "Estado no válido" });

                factura.Estado = nuevoEstado;
                db.SaveChanges();

                return Json(new { success = true, message = "Estado actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // GET: Facturas/ConsultarPorPeriodo
        [Authorize(Roles = "Admin,Soporte")]
        public ActionResult ConsultarPorPeriodo(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var query = db.Facturas.Include("Pedido.Usuario").AsQueryable();

            if (fechaInicio.HasValue)
                query = query.Where(f => f.FechaEmision >= fechaInicio);

            if (fechaFin.HasValue)
                query = query.Where(f => f.FechaEmision <= fechaFin);

            var facturas = query.OrderByDescending(f => f.FechaEmision).ToList();

            ViewBag.FechaInicio = fechaInicio;
            ViewBag.FechaFin = fechaFin;

            return View("Index", facturas);
        }

        // GET: Facturas/ReportePorEstado
        [Authorize(Roles = "Admin,Soporte")]
        public ActionResult ReportePorEstado()
        {
            var reporte = db.Facturas
                .GroupBy(f => f.Estado)
                .Select(g => new
                {
                    Estado = g.Key,
                    Cantidad = g.Count(),
                    Total = g.Sum(f => f.Monto)
                })
                .ToList();

            return Json(reporte, JsonRequestBehavior.AllowGet);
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

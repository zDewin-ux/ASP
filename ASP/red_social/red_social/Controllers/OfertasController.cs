using System;
using System.Linq;
using System.Web.Mvc;
using red_social.Models;

namespace red_social.Controllers
{
    [Authorize]
    public class OfertasController : Controller
    {
        private RedSocialContext db = new RedSocialContext();

        // GET: Ofertas
        public ActionResult Index()
        {
            var ofertas = db.Ofertas
                .Include("PerfilEmpresa.Usuario")
                .Where(o => o.Estado == "Activa")
                .OrderByDescending(o => o.FechaPublicacion)
                .ToList();

            return View(ofertas);
        }

        // GET: Ofertas/Detalle/5
        public ActionResult Detalle(int id)
        {
            var oferta = db.Ofertas
                .Include("PerfilEmpresa.Usuario")
                .Include("Candidaturas.Usuario")
                .FirstOrDefault(o => o.OfertaId == id);

            if (oferta == null)
                return HttpNotFound();

            return View(oferta);
        }

        // GET: Ofertas/Crear
        [Authorize]
        public ActionResult Crear()
        {
            // TODO: Obtener el EmpresaId del usuario autenticado
            return View();
        }

        // POST: Ofertas/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Crear(Oferta oferta)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Obtener usuario autenticado
                    var usuario = db.Usuarios.FirstOrDefault(u => u.NombreUsuario == User.Identity.Name);
                    if (usuario == null)
                    {
                        ModelState.AddModelError("", "Usuario no autenticado.");
                        return View(oferta);
                    }

                    // Verificar rol del usuario (evitar redirección por falta de RoleProvider)
                    var rolNombre = db.Roles.Find(usuario.RolId)?.NombreRol;
                    if (rolNombre != "Empresa" && rolNombre != "Reclutador")
                    {
                        ModelState.AddModelError("", "No tienes permiso para crear ofertas.");
                        return View(oferta);
                    }

                    // Obtener perfil de empresa relacionado al usuario
                    var perfilEmpresa = db.PerfilesEmpresa.FirstOrDefault(p => p.EmpresaId == usuario.UsuarioId);
                    if (perfilEmpresa == null)
                    {
                        ModelState.AddModelError("", "No se encontró el perfil de empresa para el usuario.");
                        return View(oferta);
                    }

                    oferta.EmpresaId = perfilEmpresa.EmpresaId;
                    oferta.FechaPublicacion = DateTime.Now;
                    oferta.Estado = "Activa";

                    db.Ofertas.Add(oferta);
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al crear oferta: " + ex.Message);
                }
            }

            return View(oferta);
        }

        // GET: Ofertas/Editar/5
        [Authorize(Roles = "Empresa,Reclutador")]
        public ActionResult Editar(int id)
        {
            var oferta = db.Ofertas.FirstOrDefault(o => o.OfertaId == id);
            if (oferta == null)
                return HttpNotFound();

            return View(oferta);
        }

        // POST: Ofertas/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Empresa,Reclutador")]
        public ActionResult Editar(int id, Oferta ofertaActualizada)
        {
            var oferta = db.Ofertas.FirstOrDefault(o => o.OfertaId == id);
            if (oferta == null)
                return HttpNotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    oferta.Titulo = ofertaActualizada.Titulo;
                    oferta.Descripcion = ofertaActualizada.Descripcion;
                    oferta.Ubicacion = ofertaActualizada.Ubicacion;
                    oferta.TipoContrato = ofertaActualizada.TipoContrato;
                    oferta.SalarioMinimo = ofertaActualizada.SalarioMinimo;
                    oferta.SalarioMaximo = ofertaActualizada.SalarioMaximo;
                    oferta.FechaVencimiento = ofertaActualizada.FechaVencimiento;
                    oferta.Estado = ofertaActualizada.Estado;

                    db.SaveChanges();
                    return RedirectToAction("Detalle", new { id = oferta.OfertaId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al editar: " + ex.Message);
                }
            }

            return View(oferta);
        }

        // GET: Ofertas/Eliminar/5
        [Authorize(Roles = "Empresa,Reclutador")]
        public ActionResult Eliminar(int id)
        {
            var oferta = db.Ofertas
                .Include("PerfilEmpresa.Usuario")
                .FirstOrDefault(o => o.OfertaId == id);

            if (oferta == null)
                return HttpNotFound();

            return View(oferta);
        }

        // POST: Ofertas/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Empresa,Reclutador")]
        public ActionResult EliminarConfirmado(int id)
        {
            try
            {
                var oferta = db.Ofertas.FirstOrDefault(o => o.OfertaId == id);
                if (oferta == null)
                    return HttpNotFound();

                db.Ofertas.Remove(oferta);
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

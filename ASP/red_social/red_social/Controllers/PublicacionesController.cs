using System;
using System.Linq;
using System.Web.Mvc;
using red_social.Models;

namespace red_social.Controllers
{
    [Authorize]
    public class PublicacionesController : Controller
    {
        private RedSocialContext db = new RedSocialContext();

        // GET: Publicaciones
        public ActionResult Index()
        {
            var publicaciones = db.Publicaciones
                .Include("Usuario")
                .OrderByDescending(p => p.FechaCreacion)
                .ToList();
            return View(publicaciones);
        }

        // GET: Publicaciones/Detalle/5
        public ActionResult Detalle(int id)
        {
            var publicacion = db.Publicaciones
                .Include("Usuario")
                .Include("Comentarios.Usuario")
                .FirstOrDefault(p => p.PublicacionId == id);

            if (publicacion == null)
                return HttpNotFound();

            return View(publicacion);
        }

        // GET: Publicaciones/Crear
        public ActionResult Crear()
        {
            return View();
        }

        // POST: Publicaciones/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Publicacion publicacion)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Aquí debería obtener el usuario autenticado desde Session o User
                    publicacion.UsuarioId = 1; // Placeholder - implementar obtención del usuario actual
                    publicacion.FechaCreacion = DateTime.Now;
                    publicacion.FechaActualizacion = DateTime.Now;
                    publicacion.Estado = "Activa";

                    db.Publicaciones.Add(publicacion);
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al crear publicación: " + ex.Message);
                }
            }

            return View(publicacion);
        }

        // GET: Publicaciones/Editar/5
        public ActionResult Editar(int id)
        {
            var publicacion = db.Publicaciones.FirstOrDefault(p => p.PublicacionId == id);
            if (publicacion == null)
                return HttpNotFound();

            return View(publicacion);
        }

        // POST: Publicaciones/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(int id, Publicacion publicacionActualizada)
        {
            var publicacion = db.Publicaciones.FirstOrDefault(p => p.PublicacionId == id);
            if (publicacion == null)
                return HttpNotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    publicacion.Contenido = publicacionActualizada.Contenido;
                    publicacion.Imagen = publicacionActualizada.Imagen;
                    publicacion.FechaActualizacion = DateTime.Now;

                    db.SaveChanges();
                    return RedirectToAction("Detalle", new { id = publicacion.PublicacionId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al editar: " + ex.Message);
                }
            }

            return View(publicacion);
        }

        // GET: Publicaciones/Eliminar/5
        public ActionResult Eliminar(int id)
        {
            var publicacion = db.Publicaciones
                .Include("Usuario")
                .FirstOrDefault(p => p.PublicacionId == id);

            if (publicacion == null)
                return HttpNotFound();

            return View(publicacion);
        }

        // POST: Publicaciones/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            try
            {
                var publicacion = db.Publicaciones.FirstOrDefault(p => p.PublicacionId == id);
                if (publicacion == null)
                    return HttpNotFound();

                db.Publicaciones.Remove(publicacion);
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

using System;
using System.Linq;
using System.Web.Mvc;
using red_social.Models;

namespace red_social.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RolesController : Controller
    {
        private RedSocialContext db = new RedSocialContext();

        // GET: Roles - Listar todos los roles
        public ActionResult Index()
        {
            var roles = db.Roles.ToList();
            return View(roles);
        }

        // GET: Roles/Detalle/5
        public ActionResult Detalle(int id)
        {
            var rol = db.Roles.FirstOrDefault(r => r.RolId == id);
            if (rol == null)
                return HttpNotFound();

            return View(rol);
        }

        // GET: Roles/Crear
        public ActionResult Crear()
        {
            return View();
        }

        // POST: Roles/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Rol rol)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    rol.FechaCreacion = DateTime.Now;
                    db.Roles.Add(rol);
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al crear el rol: " + ex.Message);
                }
            }

            return View(rol);
        }

        // GET: Roles/Editar/5
        public ActionResult Editar(int id)
        {
            var rol = db.Roles.FirstOrDefault(r => r.RolId == id);
            if (rol == null)
                return HttpNotFound();

            return View(rol);
        }

        // POST: Roles/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(int id, Rol rolActualizado)
        {
            var rol = db.Roles.FirstOrDefault(r => r.RolId == id);
            if (rol == null)
                return HttpNotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    rol.NombreRol = rolActualizado.NombreRol;
                    rol.Descripcion = rolActualizado.Descripcion;

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar el rol: " + ex.Message);
                }
            }

            return View(rol);
        }

        // GET: Roles/Eliminar/5
        public ActionResult Eliminar(int id)
        {
            var rol = db.Roles.FirstOrDefault(r => r.RolId == id);
            if (rol == null)
                return HttpNotFound();

            return View(rol);
        }

        // POST: Roles/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            try
            {
                var rol = db.Roles.FirstOrDefault(r => r.RolId == id);
                if (rol == null)
                    return HttpNotFound();

                db.Roles.Remove(rol);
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

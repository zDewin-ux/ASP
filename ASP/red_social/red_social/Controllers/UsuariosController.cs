using System;
using BCrypt.Net;
using System.Linq;
using System.Web.Mvc;
using red_social.Models;

namespace red_social.Controllers
{
    [Authorize]
    public class UsuariosController : Controller
    {
        private RedSocialContext db = new RedSocialContext();

        // GET: Usuarios - Listar todos los usuarios
        public ActionResult Index()
        {
            var usuarios = db.Usuarios.Include("Rol").ToList();
            return View(usuarios);
        }

        // GET: Usuarios/Detalle/5
        public ActionResult Detalle(int id)
        {
            var usuario = db.Usuarios.FirstOrDefault(u => u.UsuarioId == id);
            if (usuario == null)
                return HttpNotFound();

            return View(usuario);
        }

        // GET: Usuarios/Crear
        [Authorize(Roles = "Admin")]
        public ActionResult Crear()
        {
            ViewBag.RolId = new SelectList(db.Roles, "RolId", "NombreRol");
            return View();
        }

        // POST: Usuarios/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Crear(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Simular hash de contraseña (en producción usar bcrypt o similar)
                    usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(usuario.PasswordHash);
                    usuario.FechaCreacion = DateTime.Now;
                    usuario.FechaActualizacion = DateTime.Now;

                    db.Usuarios.Add(usuario);
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al crear el usuario: " + ex.Message);
                }
            }

            ViewBag.RolId = new SelectList(db.Roles, "RolId", "NombreRol", usuario.RolId);
            return View(usuario);
        }

        // GET: Usuarios/Editar/5
        [Authorize(Roles = "Admin")]
        public ActionResult Editar(int id)
        {
            var usuario = db.Usuarios.FirstOrDefault(u => u.UsuarioId == id);
            if (usuario == null)
                return HttpNotFound();

            ViewBag.RolId = new SelectList(db.Roles, "RolId", "NombreRol", usuario.RolId);
            return View(usuario);
        }

        // POST: Usuarios/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Editar(int id, Usuario usuarioActualizado)
        {
            var usuario = db.Usuarios.FirstOrDefault(u => u.UsuarioId == id);
            if (usuario == null)
                return HttpNotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    usuario.Nombres = usuarioActualizado.Nombres;
                    usuario.Apellidos = usuarioActualizado.Apellidos;
                    usuario.Email = usuarioActualizado.Email;
                    usuario.Telefono = usuarioActualizado.Telefono;
                    usuario.Biografia = usuarioActualizado.Biografia;
                    usuario.RolId = usuarioActualizado.RolId;
                    usuario.Activo = usuarioActualizado.Activo;
                    usuario.FechaActualizacion = DateTime.Now;

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar el usuario: " + ex.Message);
                }
            }

            ViewBag.RolId = new SelectList(db.Roles, "RolId", "NombreRol", usuario.RolId);
            return View(usuario);
        }

        // GET: Usuarios/Eliminar/5
        [Authorize(Roles = "Admin")]
        public ActionResult Eliminar(int id)
        {
            var usuario = db.Usuarios.FirstOrDefault(u => u.UsuarioId == id);
            if (usuario == null)
                return HttpNotFound();

            return View(usuario);
        }

        // POST: Usuarios/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult EliminarConfirmado(int id)
        {
            try
            {
                var usuario = db.Usuarios.FirstOrDefault(u => u.UsuarioId == id);
                if (usuario == null)
                    return HttpNotFound();

                db.Usuarios.Remove(usuario);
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

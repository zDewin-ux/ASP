using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using BCrypt.Net;
using red_social.Models;

namespace red_social.Controllers
{
    public class AuthController : Controller
    {
        private RedSocialContext db = new RedSocialContext();

        // GET: Auth/Login
        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        // POST: Auth/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string usuario, string password)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Usuario y contraseña son requeridos";
                return View();
            }

            var usuarioDb = db.Usuarios
                .Include("Rol")
                .FirstOrDefault(u => u.NombreUsuario == usuario);

            if (usuarioDb == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos";
                return View();
            }

            // Debug temporal: información para diagnosticar fallos de login
            ViewBag.DebugUser = usuarioDb.NombreUsuario;
            ViewBag.DebugHash = usuarioDb.PasswordHash;
            ViewBag.DebugActivo = usuarioDb.Activo;

            // Verificar modo desarrollo
            bool developerMode = false;
            try
            {
                var devVal = System.Configuration.ConfigurationManager.AppSettings["DeveloperMode"];
                developerMode = !string.IsNullOrEmpty(devVal) && devVal.ToLower() == "true" && Request.IsLocal;
            }
            catch { }

            // Verificar contraseña (comparar con hash)
            bool contraseñaValida = false;

            if (developerMode)
            {
                // En modo desarrollo local: aceptar cualquier usuario/contraseña y crear usuario si no existe
                contraseñaValida = true;
                ViewBag.DebugVerify = "ModoDesarrollo=true (login permitido en localhost)";

                if (!usuarioDb.Activo)
                    usuarioDb.Activo = true;

                if (usuarioDb == null)
                {
                    // crear usuario básico
                    usuarioDb = new Usuario
                    {
                        NombreUsuario = usuario,
                        Email = usuario + "@local",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                        RolId = db.Roles.FirstOrDefault(r => r.NombreRol == "Admin")?.RolId ?? 1,
                        Activo = true,
                        FechaCreacion = DateTime.Now,
                        FechaActualizacion = DateTime.Now
                    };

                    db.Usuarios.Add(usuarioDb);
                    db.SaveChanges();
                }
            }
            else
            {
                try
                {
                    contraseñaValida = BCrypt.Net.BCrypt.Verify(password, usuarioDb.PasswordHash);
                    ViewBag.DebugVerify = contraseñaValida.ToString();
                }
                catch (Exception ex)
                {
                    // Si falla bcrypt, comparar directamente (para datos de prueba)
                    contraseñaValida = (usuarioDb.PasswordHash == password);
                    ViewBag.DebugVerify = "ex:" + ex.Message + " | fallback:" + contraseñaValida.ToString();
                }
            }

            if (!contraseñaValida)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos";
                return View();
            }

            // Crear ticket de autenticación
            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                version: 1,
                name: usuarioDb.NombreUsuario,
                issueDate: DateTime.Now,
                expiration: DateTime.Now.AddDays(1),
                isPersistent: false,
                userData: usuarioDb.Rol.NombreRol // Guardar el rol
            );

            string encryptedTicket = FormsAuthentication.Encrypt(ticket);
            System.Web.HttpCookie cookie = new System.Web.HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
            Response.Cookies.Add(cookie);

            return RedirectToAction("Index", "Home");
        }

        // GET: Auth/Logout
        [Authorize]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        // GET: Auth/Registro
        [AllowAnonymous]
        public ActionResult Registro()
        {
            ViewBag.RolId = new SelectList(db.Roles, "RolId", "NombreRol");
            return View();
        }

        // POST: Auth/Registro
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Registro(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                // Verificar que el usuario no exista
                var usuarioExistente = db.Usuarios.FirstOrDefault(u => u.NombreUsuario == usuario.NombreUsuario);
                if (usuarioExistente != null)
                {
                    ModelState.AddModelError("NombreUsuario", "El usuario ya existe");
                    ViewBag.RolId = new SelectList(db.Roles, "RolId", "NombreRol", usuario.RolId);
                    return View(usuario);
                }

                try
                {
                    // Hashear contraseña
                    usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(usuario.PasswordHash);
                    usuario.FechaCreacion = DateTime.Now;
                    usuario.FechaActualizacion = DateTime.Now;
                    usuario.Activo = true;

                    // Asignar rol de Usuario por defecto si no selecciona
                    if (usuario.RolId == 0)
                    {
                        var rolUsuario = db.Roles.FirstOrDefault(r => r.NombreRol == "Usuario");
                        if (rolUsuario != null)
                            usuario.RolId = rolUsuario.RolId;
                    }

                    db.Usuarios.Add(usuario);
                    db.SaveChanges();

                    ViewBag.Mensaje = "Registro exitoso. Por favor, inicia sesión.";
                    return RedirectToAction("Login");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al registrar: " + ex.Message);
                }
            }

            ViewBag.RolId = new SelectList(db.Roles, "RolId", "NombreRol", usuario.RolId);
            return View(usuario);
        }

        // Acción temporal para restablecer la contraseña del administrador a "admin123"
        // Úsala solo en desarrollo: https://localhost:44354/Auth/ResetAdminPassword
        // Temporalmente abierto para permitir restablecer desde el navegador
        [AllowAnonymous]
        public ActionResult ResetAdminPassword()
        {
            try
            {
                var admin = db.Usuarios.FirstOrDefault(u => u.NombreUsuario == "admin");
                if (admin == null)
                    return Content("Usuario admin no encontrado");

                admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                db.SaveChanges();

                return Content("Contraseña del admin restablecida a 'admin123'. Elimina esta acción después de usarla.");
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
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

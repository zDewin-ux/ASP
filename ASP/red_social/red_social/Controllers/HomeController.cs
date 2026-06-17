using System.Linq;
using System.Web.Mvc;
using red_social.Models;

namespace red_social.Controllers
{
    public class HomeController : Controller
    {
        private RedSocialContext db = new RedSocialContext();

        [AllowAnonymous]
        public ActionResult Index()
        {
            ViewBag.TotalUsuarios = db.Usuarios.Count();
            ViewBag.TotalPublicaciones = db.Publicaciones.Count();
            ViewBag.TotalOfertas = db.Ofertas.Count();
            ViewBag.TotalPedidos = db.Pedidos.Count();

            return View();
        }

        [Authorize]
        public ActionResult About()
        {
            ViewBag.Message = "Red Social Profesional";
            return View();
        }

        [Authorize]
        public ActionResult Contact()
        {
            ViewBag.Message = "Contacto";
            return View();
        }
    }
}
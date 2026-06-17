using System.Data.Entity;
using System.Web.Mvc;
using System.Web.Routing;
using red_social.Models;

namespace red_social
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            Database.SetInitializer<RedSocialContext>(null);

            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
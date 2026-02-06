using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace PembayaranSPPClient
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                // PERBAIKAN DI SINI:
                // Ubah "Home" menjadi "Auth" dan "Index" menjadi "Login"
                defaults: new
                {
                    controller = "Auth",
                    action = "Login",
                    id = UrlParameter.Optional
                }
            );
        }
    }
}
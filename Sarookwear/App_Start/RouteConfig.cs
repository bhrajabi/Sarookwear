using Sarookwear.App_Start;
using Sarookwear.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Sarookwear
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapMvcAttributeRoutes();
            //AreaRegistration.RegisterAllAreas();

            routes.MapRoute(
              "Learn",
              "{name}",
              new { controller = "Home", action = "Learn" },
              new { name = "learn" },
              new string[] { "Sarookwear.Controllers" }
            );
            routes.MapRoute(
                name: "register",
                url: "register",
                defaults: new { controller = "account", action = "register", Name = UrlParameter.Optional }
            );
            routes.MapRoute(
                 name: "login",
                 url: "login",
                 defaults: new { controller = "account", action = "login", Name = UrlParameter.Optional }
             );
            routes.MapRoute(
                 name: "news",
                 url: "n/{Name}",
                 defaults: new { controller = "n", action = "Index", Name = UrlParameter.Optional }
             );
            routes.MapRoute(
                 name: "product",
                 url: "p/{Name}",
                 defaults: new { controller = "p", action = "Index", Name = UrlParameter.Optional }
             );
            routes.MapRoute(
                name: "productCategory",
                url: "g/{Name}",
                defaults: new { controller = "g", action = "Index", Name = UrlParameter.Optional }
            );
           
            routes.MapRoute(
             "projects",
             "projects/{Name}",
             new { controller = "project", action = "Info" },
             new string[] { "Sarookwear.Controllers" }
           );
            routes.MapRoute(
              "contactus",
              "{name}",
              new { controller = "Home", action = "contactus" },
              new { name = "contact" },
              new string[] { "Sarookwear.Controllers" }
            );
            routes.MapRoute(
              "aboutus",
              "{name}",
              new { controller = "Home", action = "aboutus" },
              new { name = "about" },
              new string[] { "Sarookwear.Controllers" }
            );

            routes.MapRoute(
             "download",
             "download/{name}",
             new { controller = "Download", action = "Index", Name = UrlParameter.Optional },
             new { name = "download" },
             new string[] { "Sarookwear.Controllers" }
           );

            //routes.MapRoute(
            //   "Default_Lang",
            //   "{lang}/{controller}/{action}/{Name}",
            //   new { controller = "Home", action = "Index", Name = UrlParameter.Optional },
            //   new { lang = @"en|fa" },
            //   new string[] { "Sarookwear.Controllers" }
            // );

            routes.MapRoute(
               "Default",
               "{controller}/{action}/{Name}",
               new { controller = "Home", action = "Index", Name = UrlParameter.Optional },
               new string[] { "Sarookwear.Controllers" }
             );
            
        }
    }
}

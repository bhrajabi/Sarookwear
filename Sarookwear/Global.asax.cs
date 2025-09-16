using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Sarookwear
{
    public class Sarookwearlication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
           
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);


            ViewEngines.Engines.Clear();
            var customEngine = new RazorViewEngine();

            customEngine.PartialViewLocationFormats = new string[]
            {
                "~/Views/{1}/{0}.cshtml",
                "~/Views/Partials/{0}.cshtml",
                "~/Views/Shared/{0}.cshtml",
                "~/Areas/app/Views/{0}.cshtml",
                "~/Areas/app/Views/Partials/{0}.cshtml",
                "~/Areas/cpanel/Views/Partials/{0}.cshtml",
                "~/Areas/cpanel/Views/{1}/{0}.cshtml",
                "~/Areas/shop/Views/Partials/{0}.cshtml",
                "~/Areas/mobile/Views/Partials/{0}.cshtml",
                "~/Areas/en/Views/Partials/{0}.cshtml",
                "~/Areas/shop/Views/{1}/{0}.cshtml",
                "~/Areas/en/Views/{1}/{0}.cshtml",
                "~/Areas/club/Views/{1}/{0}.cshtml",
                "~/Areas/app/Views/{1}/{0}.cshtml",
                "~/Areas/app/Views/Shared/{0}.cshtml",
                "~/Views/sarookwear_Template/Partials/{0}.cshtml",
                "~/Views/Shared/{0}.cshtml"
            };

            customEngine.ViewLocationFormats = new string[]
            {
                "~/Views/{1}/{0}.cshtml",
                "~/Views/Shared/{0}.cshtml",
                "~/Areas/app/Views/{1}/{0}.cshtml",
                "~/Areas/club/Views/{1}/{0}.cshtml",
                "~/Areas/shop/Views/{1}/{0}.cshtml",
                "~/Areas/en/Views/{1}/{0}.cshtml",
                "~/Views/{1}/{0}.cshtml",
                "~/Views/{1}/{0}.cshtml",
                "~/Views/sarookwear_Template/{1}/{0}.cshtml",
                "~/Views/Client/{1}/{0}.cshtml",
                "~/Areas/mobile/Views/{1}/{0}.cshtml",
        };
            ViewEngines.Engines.Add(customEngine);

        }


        protected void Session_Start()
        {
            Application.Lock();
            Application["Totaluser"] = Application["Totaluser"] == null ? 1 : (int)Application["Totaluser"] + 1;
            Application.UnLock();
        }
        protected void Session_End()
        {
            Application.Lock();
            Application["Totaluser"] = (int)Application["Totaluser"] - 1;
            Application.UnLock();
        }

    }
}

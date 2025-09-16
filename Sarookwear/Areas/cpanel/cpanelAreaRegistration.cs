using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel
{
    public class cpanelAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "cpanel";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "cpanel_default",
                "cpanel/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
            context.MapRoute(
                "cpanel_default_Admin",
                "cpanel",
                new {controller="Admin", action = "Index" },
                new string[] { "Sarookwear.Areas.cpanel.Controllers" }
            );
        }
    }
}
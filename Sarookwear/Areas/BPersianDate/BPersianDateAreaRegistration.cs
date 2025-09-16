using System.Web.Mvc;

namespace Sarookwear.Areas.BPersianDate
{
    public class BPersianDateAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "BPersianDate";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "BPersianDate_default",
                "BPersianDate/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
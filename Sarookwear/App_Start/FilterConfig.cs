using Sarookwear.Helpers.Attributes;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new LocalizationAttribute("en"), 0);
        }
    }
}

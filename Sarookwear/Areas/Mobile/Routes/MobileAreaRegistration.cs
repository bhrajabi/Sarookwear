using System.Web.Mvc;

namespace Sarookwear.Areas.Mobile
{
    public class MobileAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Mobile";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
               "m_serach",
               "mobile/search",
               new { controller = "MProduct", action = "SearchResult" },
               new string[] { "Sarookwear.Areas.Mobile.Controllers" }
           );
            context.MapRoute(
             "m_serachResult",
             "mobile/product/serach",
             new { controller = "MProduct", action = "search" },
             new string[] { "Sarookwear.Areas.Mobile.Controllers" }
         );

            context.MapRoute(
              "m_userTikets",
              "Mobile/account/user-tikets",
              new { controller = "MAccount", action = "UserTikets" },
              new string[] { "Sarookwear.Areas.Mobile.Controllers" }
          );

            context.MapRoute(
              "m_viewCart",
              "mobile/cart/view",
              new { controller = "MCart", action = "ShowCart" },
              new string[] { "Sarookwear.Areas.Mobile.Controllers" }
          );

            context.MapRoute(
                "m_product",
                "Mobile/product/{name}",
                new { controller = "MProduct", action = "Product" },
                new string[] { "Sarookwear.Areas.Mobile.Controllers" }
        );

            context.MapRoute(
               "m_products",
               "Mobile/products/{name}",
               new { controller = "MProduct", action = "Products" },
               new string[] { "Sarookwear.Areas.Mobile.Controllers" }
           );

            context.MapRoute(
              "m_userOrders",
              "Mobile/account/user-orders",
              new { controller = "MAccount", action = "UserOrders" },
              new string[] { "Sarookwear.Areas.Mobile.Controllers" }
          );

            context.MapRoute(
                "m_userInfo",
                "Mobile/account/user-info",
                new { controller = "MAccount", action = "UserInfo" },
                new string[] { "Sarookwear.Areas.Mobile.Controllers" }
            );

            context.MapRoute(
                  "m_userProfile",
                  "Mobile/account/user-profile",
                  new { controller = "MAccount", action = "UserProfile" },
                  new string[] { "Sarookwear.Areas.Mobile.Controllers" }
          );

            context.MapRoute(
                "Mobile_default",
                "Mobile/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
            context.MapRoute(
               "mobile",
               "mobile",
               new { controller = "MHome", action = "Index" },
               new string[] { "Sarookwear.Areas.Mobile.Controllers" }
           );
        }
    }
}
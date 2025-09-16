using System.Web.Mvc;

namespace Sarookwear.Areas.shop
{
    public class shopAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "shop";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
              "Chat",
              "shop/support/start",
              new { controller = "Support", action = "start" },
              new string[] { "Sarookwear.Areas.shop.Controllers" }
          );

            context.MapRoute(
              "Shortlink",
              "shop/p/{id}",
              new { controller = "Product", action = "p" },
              new string[] { "Sarookwear.Areas.shop.Controllers" }
          );
            context.MapRoute(
              "Compare",
              "shop/product/compare/{name}",
              new { controller = "Product", action = "Compare" },
              new string[] { "Sarookwear.Areas.shop.Controllers" }
          );
            context.MapRoute(
               "Search",
               "shop/product/Search/{name}",
               new { controller = "Product", action = "Search" },
               new string[] { "Sarookwear.Areas.shop.Controllers" }
           );

            context.MapRoute(
               "category",
               "shop/products/{name}",
               new { controller = "Product", action = "Category" },
               new string[] { "Sarookwear.Areas.shop.Controllers" }
           );
            context.MapRoute(
             "commentLike",
             "shop/product/commentLike",
             new { controller = "Product", action = "commentLike" },
             new string[] { "Sarookwear.Areas.shop.Controllers" }
                                );
            context.MapRoute(
             "commentDisLike",
             "shop/product/commentDisLike",
             new { controller = "Product", action = "commentDisLike" },
             new string[] { "Sarookwear.Areas.shop.Controllers" }
                                );
            context.MapRoute(
            "getPriceAffect",
            "shop/product/getPriceAffect",
            new { controller = "Product", action = "getPriceAffect" },
            new string[] { "Sarookwear.Areas.shop.Controllers" }
                               );
            context.MapRoute(
           "submitComment",
           "shop/product/submitComment",
           new { controller = "Product", action = "submitComment" },
           new string[] { "Sarookwear.Areas.shop.Controllers" }
          );
            context.MapRoute(
           "getProductsFromCategory",
           "shop/product/GetProductsFromCategory",
           new { controller = "Main", action = "GetProductsFromCategory" },
           new string[] { "Sarookwear.Areas.shop.Controllers" }
          );

            context.MapRoute(
            "productCategoryRout",
            "shop/product/GetCategoryProducts",
            new { controller = "Product", action = "GetCategoryProducts" },
            new string[] { "Sarookwear.Areas.shop.Controllers" }
           );

            context.MapRoute(
            "productRout",
            "shop/product/{name}",
            new { controller = "Product", action = "info" },
            new string[] { "Sarookwear.Areas.shop.Controllers" }
            );

            context.MapRoute(
                "shop_default",
                "shop/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new string[] { "Sarookwear.Areas.shop.Controllers" }
            );

            context.MapRoute(
                "shop",
                "shop",
                new { controller = "main", action = "Index" },
                new string[] { "Sarookwear.Areas.shop.Controllers" }
            );

        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.shop.Controllers
{
    public class tempController : BaseController
    {
        [HttpPost]
        public async Task<ActionResult> getStockSizes(int productId, int colorId)
        {
            var product = await db.Products.FindAsync(productId);

            var rows = product.ColorSizeStocks.Where(c => c.ColorId == colorId && c.Stock > 0);

            var item = db.CategorySpecificationItems.Find(colorId);

            ViewData["Key"] = item;
            ViewData["Rows"] = rows;

            var result = new
            {
                html = this.RenderPartialToString("_ProductSizes"),
               // mainImage = item.MasterImage != null ? item.MasterImage : product.thumbnileImage
            };
            return Json(result);
        }
    }
}
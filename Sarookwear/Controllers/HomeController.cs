using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Sarookwear.Controllers
{
    public class HomeController : BaseController
    {
        public ActionResult Index(int? id)
        {
            if (Request.Browser.IsMobileDevice)return Redirect("mobile");

            TempData["SlideShowID"] = 2;

            ViewBag.keywords = "";
            ViewBag.description = "";
            ViewBag.Image = "/Media/logo.png";


            ViewBag.type = "website";


            return View();
        }

        public async Task<ActionResult> Search(string txt)
        {
            var products = await db.Products.Where(c => c.name.Contains(txt)).ToListAsync();
            ViewData["Class"] = "col-md-3";
            return Json(new
            {
                count = products.Count(),
                html = this.RenderPartialToString("_SlidesProducts", products)
            });
        }

        public ActionResult Error()
        {
            return View();
        }

        public ActionResult Error404()
        {
            return View();
        }
    }
}
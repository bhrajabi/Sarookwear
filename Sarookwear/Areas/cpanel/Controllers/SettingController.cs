using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class SettingController : BaseController
    {

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Setting.Index")]
        public async Task<ActionResult> Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1)
        {
            var List = await db.tblSettings.ToListAsync();

            int ListCount = List.Count();
            List = List.OrderBy(c => c.Id).Skip((page - 1) * page_size).Take(page_size).ToList();

            //Paging Items
            var model = new PagingList
            {
                Entity = List,
                PagingItems = GetPageItems(ListCount, page_size, page)
            };

            ViewData["Start"] = model.PagingItems.Start;

            if (Request.IsAjaxRequest())
            {
                var result = new
                {
                    List = this.RenderPartialToString("_List", List),
                    Paging = this.RenderPartialToString("_Paging"),
                };

                return Json(result);
            }
            else
                return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Setting.Update")]
        public ActionResult Update(int id)
        {
            var find = db.tblSettings.Find(id);
            return View(find);
        }

        [HttpPost]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Setting.Update")]
        public ActionResult Update(tblSetting model)
        {
            db.Entry(model).State = System.Data.Entity.EntityState.Modified;

            if (db.SaveChanges() > 0)
                return RedirectToAction("Index");
            else
                return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Setting.Update")]
        public ActionResult Pricing() {
       
            return View();
        }



        [HttpPost]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Setting.Update")]
        public ActionResult UpdatePrice()
        {
            db.Database.ExecuteSqlCommand("exec dbo.UpdatePrice");

                return View();
        }

    }
}
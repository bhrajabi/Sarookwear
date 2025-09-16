using MVCapp.Areas.cpanel.Models.ViewModel;
using MVCapp.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MVCapp.Areas.cpanel.Controllers
{
    public class ModelsController : BaseController
    {
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1)
        {
            var List = db.tblProductModels.AsNoTracking().AsEnumerable();

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.name.Contains(search_text)).ToList();
            }
            if (fpid > -1)
            {
                List = List.Where(c => c.CategoryId == fpid).ToList();
            }
            int ListCount = List.Count();
            List = Order == 1 ?
               OrderCodition == 1 ? List.OrderBy(c => c.Id).ToList() : List.OrderByDescending(c => c.Id).ToList() :
               OrderCodition == 1 ? List.OrderBy(c => c.name).ToList() : List.OrderByDescending(c => c.name).ToList();

            List = List.Skip((page - 1) * page_size).Take(page_size).ToList();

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
                    Count = List.Count(),
                    Paging = this.RenderPartialToString("_Paging", model.PagingItems),
                };

                return Json(result);
            }
            else
                return View(model);

        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(tblProductModel model)
        {
            ViewData["ParentId"] = new SelectList(db.tblProductCategories, "fid", "fname", model.CategoryId);

            if (ModelState.IsValid)
            {
                var added = db.tblProductModels.Add(model);
                return DBSave();
            }
            else
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است" + Environment.NewLine + ModelState.GetErrors(), AlertMessageType.error).Script,
                });
            }
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var model = await db.tblProductModels.FindAsync(id);
            if (model == null)
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(tblProductModel model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var model = await db.tblProductModels.FindAsync(id);
            if (model == null)
            {
                return HttpNotFound();
            }
            db.tblProductModels.Remove(model);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
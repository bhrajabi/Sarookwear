using MVCapp.Areas.cpanel.Models.ViewModel;
using MVCapp.Helper.Filters;
using MVCapp.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MVCapp.Areas.cpanel.Controllers
{
    public class DownloadCategoryController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "DownloadCategory.Index")]
        public async Task<ActionResult> Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1)
        {
            var List = await db.tblDownloadGroups.ToListAsync();

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.Title.Contains(search_text)).ToList();
            }
            if (fpid > -1)
            {
                List = List.Where(c => c.Id == fpid).ToList();
            }

            int ListCount = List.Count();

            List = Order == 1 ?
               OrderCodition == 1 ? List.OrderByDescending(c => c.Id).ToList() : List.OrderBy(c => c.Id).ToList() :
               OrderCodition == 1 ? List.OrderByDescending(c => c.Title).ToList() : List.OrderBy(c => c.Title).ToList();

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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "DownloadCategory.Create")]
        public ActionResult Create()
        {
            return View(new tblDownloadGroup());
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "DownloadCategory.Create")]
        [HttpPost]
        public ActionResult Create(tblDownloadGroup model)
        {
            db.tblDownloadGroups.Add(model);
            if (db.SaveChanges() > 0)
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت موفق", "ثبت با موفقیت انجام شد", AlertMessageType.success).Script,
                });
            }
            else
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                });
            }
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "DownloadCategory.Edit")]
        public ActionResult Edit(int id)
        {
            return View(db.tblDownloadGroups.Find(id));
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "DownloadCategory.Edit")]
        [HttpPost]
        public ActionResult Edit(tblDownloadGroup model)
        {
            db.Entry(model).State = EntityState.Modified;

            if (db.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "DownloadCategory.Delete")]
        public ActionResult Delete(int id)
        {
            tblDownloadGroup tblDownloadGroup = db.tblDownloadGroups.Find(id);

            db.tblDownloadGroups.Remove(tblDownloadGroup);

            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
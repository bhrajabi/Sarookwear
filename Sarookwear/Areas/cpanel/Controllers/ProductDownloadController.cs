using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class ProductDownloadController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductDownload.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1)
        {
            var List = db.tblProductDownloads.AsNoTracking().AsEnumerable();

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.Title.Contains(search_text)).ToList();
            }
            int ListCount = List.Count();

            List = OrderCodition == 1 ? List.OrderByDescending(c => c.Id).ToList() : List.OrderBy(c => c.Id).ToList();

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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductDownload.Create")]
        [HttpGet]
        public async Task<ActionResult> Create(int id = 0)
        {
            if (id > 0)
            {
                var model = new tblProductDownload();
                var product = await db.Products.FindAsync(id);
                model.Product = product;

                return View(model);
            }
            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductDownload.Create")]
        [HttpPost]
        public ActionResult Create(tblProductDownload model)
        {
            if (ModelState.IsValid)
            {
                var added = db.tblProductDownloads.Add(model);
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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductDownload.Edit")]
        public ActionResult Edit(int id)
        {
            var find = db.tblProductDownloads.Find(id);

            return View(find);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductDownload.Edit")]
        [HttpPost]
        public ActionResult Edit(tblProductDownload model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = System.Data.Entity.EntityState.Modified;

                if (db.SaveChanges() > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View();
                }
            }
            else
                return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductDownload.Delete")]
        public ActionResult Delete(int id)
        {

            var download = db.tblProductDownloads.Find(id);
            db.tblProductDownloads.Remove(download);

            if (db.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductDownload.SavePaublish")]
        public ActionResult SavePaublish(int id, bool f)
        {
            var find = db.tblProductDownloads.Find(id);
            find.Published = f;
            return DBSave();
        }

    }
}
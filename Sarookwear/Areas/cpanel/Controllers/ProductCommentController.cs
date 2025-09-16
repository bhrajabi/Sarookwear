using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class ProductCommentController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductComment.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1)
        {
            var List = db.ProductComments.AsNoTracking().AsEnumerable();

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.Comment.Contains(search_text)).ToList();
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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductComment.Create")]
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductComment.Create")]
        [HttpPost]
        public ActionResult Create(ProductComment model)
        {
            if (ModelState.IsValid)
            {
                db.ProductComments.Add(model);

                if (db.SaveChanges() > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View();
                }
            }

            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductComment.Edit")]
        public ActionResult Edit(int id)
        {
            var find = db.ProductComments.Find(id);

            return View(find);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductComment.Edit")]
        [HttpPost]
        public ActionResult Edit(ProductComment model)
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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductComment.Delete")]
        public ActionResult Delete(int id)
        {

            var comment = db.ProductComments.Find(id);
            db.ProductComments.Remove(comment);

            if (db.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "ProductComment.SavePaublish")]
        public ActionResult SavePaublish(int id, bool f)
        {
            var find = db.ProductComments.Find(id);
            find.Published = f;
            return DBSave();
        }
    }
}
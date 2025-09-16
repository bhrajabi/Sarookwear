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
    public class SlideShowController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShow.Index")]
        public async Task<ActionResult> Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1)
        {
            var List = await db.MainSlideShows.ToListAsync();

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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShow.Create")]
        public ActionResult Create()
        {
            return View(new MainSlideShow());
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShow.Create")]
        [HttpPost]
        public ActionResult Create(MainSlideShow model)
        {
            db.MainSlideShows.Add(model);
            if (db.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShow.Edit")]
        public ActionResult Edit(int id)
        {
            return View(db.MainSlideShows.Find(id));
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShow.Edit")]
        [HttpPost]
        public ActionResult Edit(MainSlideShow model)
        {
            db.Entry(model).State = EntityState.Modified;

            if (db.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShow.Delete")]
        public ActionResult Delete(int id)
        {
            MainSlideShow boj = db.MainSlideShows.Find(id);

            db.MainSlideShows.Remove(boj);

            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }

}
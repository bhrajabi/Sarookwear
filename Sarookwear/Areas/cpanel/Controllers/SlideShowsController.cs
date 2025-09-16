using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class SlideShowsController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShows.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1)
        {
            var List = db.SlideShows.AsNoTracking().AsEnumerable();

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.Name.Contains(search_text)).ToList();
            }

            int ListCount = List.Count();
            List = Order == 1 ?
               OrderCodition == 1 ? List.OrderBy(c => c.Id).ToList() : List.OrderByDescending(c => c.Id).ToList() :
               OrderCodition == 1 ? List.OrderBy(c => c.Name).ToList() : List.OrderByDescending(c => c.Name).ToList();

            List = List.Skip((page - 1) * page_size).Take(page_size).ToList();

            var company = new PagingList
            {
                Entity = List,
                PagingItems = GetPageItems(ListCount, page_size, page)
            };

            ViewData["Start"] = company.PagingItems.Start;


            if (Request.IsAjaxRequest())
            {
                var result = new
                {
                    List = this.RenderPartialToString("_List", List),
                    Count = List.Count(),
                    Paging = this.RenderPartialToString("_Paging", company.PagingItems),
                };

                return Json(result);
            }
            else
                return View(company);

        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShows.Create")]
        public ActionResult Create()
        {
            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShows.Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SlideShow model)
        {
            if (ModelState.IsValid)
            {
                var added = db.SlideShows.Add(model);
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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShows.Edit")]
        [HttpGet]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var status = await db.SlideShows.FindAsync(id);
            if (status == null)
            {
                return HttpNotFound();
            }
            return View(status);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShows.Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(SlideShow model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "SlideShows.Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var status = await db.SlideShows.FindAsync(id);

            if (status == null)
            {
                return HttpNotFound();
            }
            db.SlideShows.Remove(status);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}

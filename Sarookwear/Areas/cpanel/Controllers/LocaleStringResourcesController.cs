using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Threading;
using System.Web.Helpers;
using System.Runtime.Caching;
using MVCapp.Models.DBModels;

namespace MVCapp.Controllers
{
    public class LocaleStringResourcesController : BaseController
    {
        private static readonly MemoryCache _cache = MemoryCache.Default;

        //[ClaimsAuthorize(claimType: "Permission", claimValue: "LocaleStringResources.Index")]
        public async Task<ActionResult> Index(int LanguageId = 0, int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1)
        {
            var List = await db.LocaleStringResources.ToListAsync();

            if (LanguageId > 0)
            {
                List = List.Where(c => c.LanguageId == LanguageId).ToList();
            }
            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.ResourceName.Contains(search_text) || c.ResourceValue.Contains(search_text)).ToList();
            }
            int ListCount = List.Count();
            List = List.OrderBy(c => c.Id).Skip((page - 1) * page_size).Take(page_size).ToList();

            List = Order == 1 ?
               OrderCodition == 1 ? List.OrderBy(c => c.Id).ToList() : List.OrderByDescending(c => c.Id).ToList() :
               OrderCodition == 1 ? List.OrderBy(c => c.ResourceName).ToList() : List.OrderByDescending(c => c.ResourceName).ToList();

            //Paging Items
            ViewData["Start"] = ((page - 1) * page_size) == 0 ? 0 : ((page - 1) * page_size);
            ViewData["End"] = (page * page_size) > ListCount ? ListCount : (page * page_size);
            ViewData["TotalItems"] = ListCount;
            ViewData["PageNumber"] = Math.Ceiling((decimal)ListCount / (decimal)page_size).ToInt32();
            ViewData["Page"] = page;
            ViewData["Language_Id"] = LanguageId;

            ViewData["Languages"] = new SelectList(db.Languages.ToList(), "Id", "Name");

            if (Request.IsAjaxRequest())
            {
                var result = new
                {
                    List = this.RenderPartialToString("_List", List),
                    Paging = this.RenderPartialToString("_Paging"),
                };
                Thread.Sleep(50);
                return Json(result);
            }
            else
                return View(List);

        }

        //[ClaimsAuthorize(claimType: "Permission", claimValue: "LocaleStringResources.Create")]
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.LanguageId = new SelectList(db.Languages, "Id", "Name");
            return View();
        }

        //[ClaimsAuthorize(claimType: "Permission", claimValue: "LocaleStringResources.Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(TLocaleStringResource localeStringResource)
        {
            if (ModelState.IsValid)
            {
                if (!localeStringResource.IsHtml)
                    localeStringResource.ResourceValue = localeStringResource.ResourceValue.ToPlainText();

                db.LocaleStringResources.Add(localeStringResource);

                if (await db.SaveChangesAsync() > 0)
                {
                    var lang = await db.Languages.FindAsync(localeStringResource.LanguageId);
                    StoreItemsInCache(lang.UniqueSeoCode + "." + localeStringResource.ResourceName, localeStringResource.ResourceValue);
                }

                // StoreItemsInCache();

                return RedirectToAction("Index");
            }

            ViewBag.LanguageId = new SelectList(db.Languages, "Id", "Name", localeStringResource.LanguageId);
            return View(localeStringResource);
        }
        //[ClaimsAuthorize(claimType: "Permission", claimValue: "LocaleStringResources.Edit")]
        [HttpGet]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TLocaleStringResource localeStringResource = await db.LocaleStringResources.FindAsync(id);
            if (localeStringResource == null)
            {
                return HttpNotFound();
            }

            ViewBag.LanguageId = new SelectList(db.Languages, "Id", "Name", localeStringResource.LanguageId);
            return View(localeStringResource);
        }
        //[ClaimsAuthorize(claimType: "Permission", claimValue: "LocaleStringResources.Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(TLocaleStringResource localeStringResource)
        {
            if (ModelState.IsValid)
            {
                if (!localeStringResource.IsHtml)
                    localeStringResource.ResourceValue = localeStringResource.ResourceValue.ToPlainText();

                db.Entry(localeStringResource).State = EntityState.Modified;

                if (await db.SaveChangesAsync() > 0)
                {
                    var lang = await db.Languages.FindAsync(localeStringResource.LanguageId);
                    StoreItemsInCache(lang.UniqueSeoCode + "." + localeStringResource.ResourceName, localeStringResource.ResourceValue);
                }

                return RedirectToAction("Index");
            }
            ViewBag.LanguageId = new SelectList(db.Languages, "Id", "Name", localeStringResource.LanguageId);
            return View(localeStringResource);
        }
        //[ClaimsAuthorize(claimType: "Permission", claimValue: "LocaleStringResources.Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TLocaleStringResource localeStringResource = await db.LocaleStringResources.FindAsync(id);
            if (localeStringResource == null)
            {
                return HttpNotFound();
            }
            db.LocaleStringResources.Remove(localeStringResource);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        public void StoreItemsInCache(string key, string value)
        {
            //Local Resources
            WebCache.Remove(key);
            WebCache.Set(key, value, 1440);//1440 equle 1 Day
        }
    }
}

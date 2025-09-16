using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Threading;
using MVCapp.Helper.Filters;
using MVCapp.Models.DBModels;

namespace MVCapp.Controllers
{
    public class LanguagesController : BaseController
    {
        // GET: Admin/Languages
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Languages.Edit")]
        public async Task<ActionResult> Index(int page_size = 20, int page = 1, string search_text = null,int Order = 1, int OrderCodition = 1)
        {
            var List = await db.Languages.ToListAsync();

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.Name.Contains(search_text)).ToList();
            }
            int ListCount = List.Count();
            List = List.OrderBy(c => c.Id).Skip((page - 1) * page_size).Take(page_size).ToList();

            List = Order == 1 ?
               OrderCodition == 1 ? List.OrderBy(c => c.Id).ToList() : List.OrderByDescending(c => c.Id).ToList() :
               OrderCodition == 1 ? List.OrderBy(c => c.Name).ToList() : List.OrderByDescending(c => c.Name).ToList();

            //Paging Items
            ViewData["Start"] = ((page - 1) * page_size) == 0 ? 0 : ((page - 1) * page_size);
            ViewData["End"] = (page * page_size) > ListCount ? ListCount : (page * page_size);
            ViewData["TotalItems"] = ListCount;
            ViewData["PageNumber"] = Math.Ceiling((decimal)ListCount / (decimal)page_size).ToInt32();
            ViewData["Page"] = page;
           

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

        // GET: Admin/Languages/Create

        [HttpGet]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Languages.Create")]
        public ActionResult Create()
        {
            var getLastRecord = db.Languages.OrderByDescending(c => c.Id);
            ViewBag.ID = getLastRecord.Any() ? (getLastRecord.FirstOrDefault().Id + 1) : 1;

            return View();
        }

        // POST: Admin/Languages/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Languages.Create")]
        public async Task<ActionResult> Create(TLanguage language, HttpPostedFileBase FlagImge)
        {
            if (ModelState.IsValid)
            {
                string fileName = string.Empty;

                if (FlagImge != null)
                {
                    string iden = Guid.NewGuid().ToString();
                    string fileExtention = Path.GetExtension(FlagImge.FileName);
                    fileName = iden + fileExtention;

                    language.FlagImge = @"/Content/Images/public/lang/" + fileName;
                }

                var getLastRecord = db.Languages.OrderByDescending(c => c.Id);

                if (!getLastRecord.Any())
                {
                    language.Id = 1;
                }
                else
                {
                    language.Id = (getLastRecord.FirstOrDefault().Id + 1);
                }

                db.Languages.Add(language);
                var save = await db.SaveChangesAsync();

                if (save.ToBoolean())
                {
                    if (FlagImge != null)
                    {
                        string picturePath = Server.MapPath("~") + "Content\\Images\\public\\lang\\" + fileName;
                        FlagImge.InputStream.ResizeImage(16, 16, picturePath);
                    }
                    return RedirectToAction("Index");
                }
            }

            return View(language);
        }

        // GET: Admin/Languages/Edit/5
        [HttpGet]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Languages.Edit")]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TLanguage language = await db.Languages.FindAsync(id);
            if (language == null)
            {
                return HttpNotFound();
            }
            return View(language);
        }

        // POST: Admin/Languages/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Languages.Edit")]
        public async Task<ActionResult> Edit(TLanguage language, HttpPostedFileBase FlagImge)
        {
            if (ModelState.IsValid)
            {
                string fileName = string.Empty;

                if (FlagImge != null)
                {
                    string iden = Guid.NewGuid().ToString();
                    string fileExtention = Path.GetExtension(FlagImge.FileName);
                    fileName = iden + fileExtention;

                    language.FlagImge = @"/Content/Images/public/lang/" + fileName;
                }

                var finLanguage = db.Languages.Find(language.Id);
                db.Entry(finLanguage).CurrentValues.SetValues(language);

                var save = await db.SaveChangesAsync();

                if (save.ToBoolean())
                {
                    if (FlagImge != null)
                    {
                        string picturePath = Server.MapPath("~") + "Content\\Images\\public\\lang\\" + fileName;
                        FlagImge.InputStream.ResizeImage(16, 16, picturePath);
                    }
                    return RedirectToAction("Index");
                }
            }

            return View(language);
        }

        // GET: Admin/Languages/Delete/5
        [HttpGet]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Languages.Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TLanguage language = await db.Languages.FindAsync(id);
            if (language == null)
            {
                return HttpNotFound();
            }

            db.Languages.Remove(language);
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
    }
}

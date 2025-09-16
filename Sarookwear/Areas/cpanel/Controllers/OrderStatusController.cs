using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class OrderStatusController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "OrderStatus.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1)
        {
            var List = db.OrderStatus.AsNoTracking().AsEnumerable();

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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "OrderStatus.Create")]
        public ActionResult Create()
        {
            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "OrderStatus.Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderStatus model)
        {
            if (ModelState.IsValid)
            {
                var added = db.OrderStatus.Add(model);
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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "OrderStatus.Edit")]
        [HttpGet]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var status = await db.OrderStatus.FindAsync(id);
            if (status == null)
            {
                return HttpNotFound();
            }
            return View(status);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "OrderStatus.Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(OrderStatus model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "OrderStatus.Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var status = await db.OrderStatus.FindAsync(id);

            if (status == null)
            {
                return HttpNotFound();
            }
            db.OrderStatus.Remove(status);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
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
    public class CategorySpecificationItemsController : BaseController
    {

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecificationItems.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int CategorySpecificationId = -1)
        {
            var List = db.CategorySpecificationItems.AsNoTracking().AsEnumerable();

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.Name.ToLower().Contains(search_text.ToLower()) || c.CategorySpecification.Name.ToLower().Contains(search_text.ToLower())).ToList();
            }
            if (CategorySpecificationId > -1)
            {
                List = List.Where(c => c.CategorySpecificationId == CategorySpecificationId).ToList();
            }
            int ListCount = List.Count();
            List = Order == 1 ?
               OrderCodition == 1 ? List.OrderByDescending(c => c.Id).ToList() : List.OrderBy(c => c.Id).ToList() :
               OrderCodition == 1 ? List.OrderByDescending(c => c.Name).ToList() : List.OrderBy(c => c.Name).ToList();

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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecificationItems.Create")]
        public async Task<ActionResult> Create(int groupId = -1)
        {
            CategorySpecificationItem model = new CategorySpecificationItem();
            if (groupId > -1)
            {
                model.CategorySpecification = await db.CategorySpecifications.FindAsync(groupId);
            }
            return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecificationItems.Create")]
        [HttpPost]
        public ActionResult Create(CategorySpecificationItem model)
        {
            if (ModelState.IsValid)
            {
                var added = db.CategorySpecificationItems.Add(model);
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


        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecificationItems.Edit")]
        [HttpGet]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var model = await db.CategorySpecificationItems.FindAsync(id);
            if (model == null)
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecificationItems.Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(CategorySpecificationItem model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecificationItems.Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var model = await db.CategorySpecificationItems.FindAsync(id);
            if (model == null)
            {
                return HttpNotFound();
            }
            db.CategorySpecificationItems.Remove(model);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecificationItems.SaveOrder")]
        public ActionResult SaveOrder(int id, int order)
        {
            var find = db.CategorySpecificationItems.Find(id);
            find.DisplayOrder = order;
            return DBSave();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecificationItems.saveAttribute")]
        public ActionResult SaveAttribute(int id, int attrId, bool f)
        {
            if (f)
                db.ProductOptions.Add(new ProductOption
                {
                    ProductId = id,
                    CategorySpecificationItem = db.CategorySpecificationItems.Find(attrId),
                    CategorySpecificationItemsId = attrId,
                    Price = 0,
                    Stock = 0
                });
            else
            {
                var find = db.ProductOptions.SingleOrDefault(c => c.ProductId == id && c.CategorySpecificationItemsId == attrId);
                if (find != null)
                    db.ProductOptions.Remove(find);
            }


            //Find ProductStock
            var findStock = db.ColorSizeStocks.Where(c => c.ProductId == id && (c.SizeId == attrId || c.ColorId == attrId));
            foreach (var item in findStock)
                db.ColorSizeStocks.Remove(item);


            if (db.SaveChanges() > 0)
            {
                var product = db.Products.Find(id);

                return Json(new AlertData
                {
                    Success = true,
                    Script = Alert.Show("ثبت موفق", "عملیات با موفقیت انجام شد", AlertMessageType.success).Script,
                    Html = this.RenderPartialToString("_ColorSizeStock", product)
                });
            }
            else
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                });
            }
        }
    }
}
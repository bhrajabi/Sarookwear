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
    
    public class CategorySpecificationController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1, int PriceAffect = 0)
        {
            var List = db.CategorySpecifications.AsNoTracking().AsEnumerable().Where(c => c.Lang == GetLanguageId());

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.Name.Contains(search_text)).ToList();
            }
            if (fpid > -1)
            {
                List = List.Where(c => c.ParentId == fpid).ToList();
            }
            if (PriceAffect > 0)
            {
                List = List.Where(c => c.PriceCheck).ToList();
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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.Create")]
        public ActionResult Create()
        {
            return View();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategorySpecification model)
        {
            if (ModelState.IsValid)
            {
                var added = db.CategorySpecifications.Add(model);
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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.Edit")]
        [HttpGet]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var model = await db.CategorySpecifications.FindAsync(id);
            if (model == null)
            {
                return HttpNotFound();
            }

            return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(CategorySpecification model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var model = await db.CategorySpecifications.FindAsync(id);
            if (model == null)
            {
                return HttpNotFound();
            }
            db.CategorySpecifications.Remove(model);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.GroupSpecification")]
        public ActionResult GroupSpecification(int page_size = 15, int page = 1, string search_text = null, int sp_page = 1, string sp_search_text = null)
        {
            List<PagingList> model = new List<PagingList>();

            var List = db.ProductCategories.AsNoTracking().AsEnumerable().Where(c => c.published && c.lang == GetLanguageId());

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.fname.Contains(search_text) || c.fid.ToString().Contains(search_text)).ToList();
            }

            int ListCount = List.Count();
            List = List.OrderByDescending(c => c.fid).Skip((page - 1) * page_size).Take(page_size).ToList();


            model.Add(new PagingList
            {
                Entity = List,
                PagingItems = GetPageItems(ListCount, page_size, page)
            });


            string categoryPaging = this.RenderPartial("_Paging", model[0].PagingItems);

            //Specs
            var Specs = db.CategorySpecifications.AsNoTracking().AsEnumerable().Where(c => c.Published);

            if (!string.IsNullOrEmpty(sp_search_text))
            {
                Specs = Specs.Where(c => c.Name.Contains(sp_search_text) || c.Id.ToString().Contains(sp_search_text));
            }

            int sp_ListCount = Specs.Count();

            Specs = Specs.OrderByDescending(c => c.Id).Skip((sp_page - 1) * page_size).Take(page_size);

            model.Add(new PagingList
            {
                Entity = Specs,
                PagingItems = GetPageItems(sp_ListCount, page_size, sp_page)
            });

            string specPaging = this.RenderPartialToString("_Paging", model[1].PagingItems);
            //

            if (Request.IsAjaxRequest())
            {
                var result = new
                {
                    CategoryList = this.RenderPartialToString("_Groups", List),
                    SpecList = this.RenderPartialToString("_Specs", Specs),
                    CategoryPaging = categoryPaging,
                    SpecPaging = specPaging,
                };

                return Json(result);
            }
            else
                return View(model);

        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.SaveGroupSpecification")]
        public ActionResult SaveGroupSpecification(List<int> cats, List<int> spec)
        {
            foreach (var item in cats)
            {
                var group = db.ProductCategories.Find(item);
                group.CategorySpecs.Clear();
                foreach (var items in spec)
                {
                    group.CategorySpecs.Add(db.CategorySpecifications.Find(items));
                }
            }
            return DBSave();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.GetSpecType")]
        public ActionResult GetSpecType(int id)
        {
            var find = db.CategorySpecifications.Find(id);
            return Json(find.Type);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.SaveOrder")]
        public ActionResult SaveOrder(int id, int order)
        {
            var find = db.CategorySpecifications.Find(id);
            find.DisplayOrder = order;
            return DBSave();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.GetCategorySpec")]
        [HttpPost]
        public ActionResult GetCategorySpec(int id)
        {
            var group = db.ProductCategories.Find(id);

            return Json(this.RenderPartialToString("_ViewGroupSpec", group));
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.RemoveCategorySpec")]
        [HttpPost]
        public ActionResult RemoveCategorySpec(int id, int catId)
        {
            var category = db.ProductCategories.Find(catId);

            var spec = category.CategorySpecs.SingleOrDefault(c => c.Id == id);

            category.CategorySpecs.Remove(spec);

            return Json(db.SaveChanges());
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.SaveFilterable")]
        public ActionResult SaveFilterable(int id, bool f)
        {
            var find = db.CategorySpecifications.Find(id);
            find.Filterable = f;
            return DBSave();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.SavePaublish")]
        public ActionResult SavePaublish(int id, bool f)
        {
            var find = db.CategorySpecifications.Find(id);
            find.Published = f;
            return DBSave();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.saveInProduct")]
        public ActionResult saveInProduct(int id, bool f)
        {
            var find = db.CategorySpecifications.Find(id);
            find.inProduct = f;
            return DBSave();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.saveSelectFlag")]
        public ActionResult saveSelectFlag(int id, bool f)
        {
            var find = db.CategorySpecifications.Find(id);
            find.SelectFlag = f;
            return DBSave();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "CategorySpecification.savePriceCheck")]
        public ActionResult savePriceCheck(int id, bool f)
        {
            var find = db.CategorySpecifications.Find(id);
            find.PriceCheck = f;
            return DBSave();
        }

        public ActionResult Dependence(int id)
        {
            var find = db.CategorySpecifications.Find(id);
            return View(find);
        }
    }
}
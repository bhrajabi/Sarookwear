using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class GroupsController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1)
        {
            var List = db.ProductCategories.AsNoTracking().AsEnumerable().Where(c => c.lang == GetLanguageId());

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.fname.ToLower().Contains(search_text.ToLower()) || c.fid.ToString().Contains(search_text)).ToList();
            }
            if (fpid > -1)
            {
                List = List.Where(c => c.fpid == fpid).ToList();
            }

            int ListCount = List.Count();

            List = Order == 1 ?
               OrderCodition == 1 ? List.OrderByDescending(c => c.fid).ToList() : List.OrderBy(c => c.fid).ToList() :
               OrderCodition == 1 ? List.OrderByDescending(c => c.fname).ToList() : List.OrderBy(c => c.fname).ToList();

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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.List")]
        public ActionResult List(string id, string name, int value = 0, bool isUserCategories = false, string func = "")
        {
            ViewData["id"] = id;
            ViewData["name"] = name;
            ViewData["value"] = value;
            ViewData["ParentId"] = 0;
            ViewData["func"] = func;

            var groups = db.ProductCategories.AsNoTracking<tblProductCategory>().AsEnumerable();

            groups = groups.Where(c => c.published && c.lang == GetLanguageId());

            return PartialView("_ProductCategory", groups);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.Create")]
        public ActionResult Create()
        {
            ViewBag.ParentId = new SelectList(db.ProductCategories, "Id", "Title");
            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]

        public JsonResult Create(tblProductCategory model)
        {
            ViewData["ParentId"] = new SelectList(db.ProductCategories, "fid", "fname", model.fpid);

            if (ModelState.IsValid)
            {
               // model.gfiled = AllParents(model.fpid.ToInt32());//ایجاد کلید مسیر
                var added = db.ProductCategories.Add(model);

                try
                {
                    if (db.SaveChanges() > 0)
                    {
                        HttpRuntime.Cache.Remove("Categories");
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
                catch (Exception ex)
                {
                    throw;
                }

            }
            else
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است" + Environment.NewLine + ModelState.GetErrors(), AlertMessageType.error).Script,
                });
            }
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.Edit")]
        [HttpGet]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            tblProductCategory group = await db.ProductCategories.FindAsync(id);

            if (group == null)
            {
                return HttpNotFound();
            }

            //ViewBag.ParentId = new SelectList(db.tblProductCategories, "fid", "fname", group.fpid);

            if (group.Discount == null)
                group.Discount = new Discount();

            return View(group);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(tblProductCategory model)
        {
            var check = string.Join(";", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();
                
                return RedirectToAction("Index");
            }
            //ViewData["ParentId"] = new SelectList(db.tblProductCategories, "fid", "fname", model.fpid);
            return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.Details")]
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tblProductCategory group = await db.ProductCategories.FindAsync(id);
            if (group == null)
            {
                return HttpNotFound();
            }
            return View(group);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tblProductCategory group = await db.ProductCategories.FindAsync(id);
            if (group == null)
            {
                return HttpNotFound();
            }
            db.ProductCategories.Remove(group);
            await db.SaveChangesAsync();
            HttpRuntime.Cache.Remove("Categories");

            return RedirectToAction("Index");
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.GetCategorySpec")]
        public ActionResult GetCategorySpec(int catId, int productId)
        {
            var findGroup = db.ProductCategories.Find(catId);

            var model = new CategorySpec();
            model.Category = findGroup;

            if (productId > 0)
            {
                var findProduct = db.Products.Find(productId);
                model.Options = findProduct.ProductOptions.ToList();
                model.Spec = findProduct.spec;
                model.ProductId = productId;
            }
           
            var result = new
            {
                Spec = this.RenderPartialToString("_CategorySpec", model),
            };

            Thread.Sleep(100);

            return Json(result);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.Specs")]
        public ActionResult Specs(int id)
        {
            var group = db.ProductCategories.Find(id);
            return View(group);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.Specs")]
        [HttpPost]
        public ActionResult Specs(List<int> spec, int id)
        {
            var group = db.ProductCategories.Find(id);
            group.CategorySpecs.Clear();

            if (spec != null)
                foreach (var item in spec)
                    group.CategorySpecs.Add(db.CategorySpecifications.Find(item));

            if (db.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            return View(group);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.SaveOrder")]
        public ActionResult SaveOrder(int id, int order)
        {
            var find = db.ProductCategories.Find(id);
            find.sortedId = order;

            return DBSave();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Groups.SavePaublish")]
        public ActionResult SavePaublish(int id, bool f)
        {
            var find = db.ProductCategories.Find(id);
            find.published = f;
            return DBSave();
        }
    }
}
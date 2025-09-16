using Microsoft.AspNet.Identity;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.shop.Controllers
{
    public class ProductController : BaseController
    {

        public ActionResult Index()
        {
            return View();
        }


        public async Task<ActionResult> Category(string name)
        {

            if (string.IsNullOrEmpty(name))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var group = db.ProductCategories.SingleOrDefault(c => c.aliasname == name);

            if (group == null)
            {
                return HttpNotFound();
            }

            if (group.Parent != null && group.Parent.fpid == null)
            {
                return View("MainGroup", group);
            }

            return await Task.Run(() => View(group));
        }

        public JsonResult GetCategoryProducts(int page_size = 20, int page = 1, int id = 2, string search_text = null, int sort = 3, List<int> cat_item = null, List<int> filter_item = null, int minPrice = 0, int maxPrice = 0)
        {
            var _fProductsList = new List<tblProduct>();

            try
            {
                var q1 = from c in db.ProductCategories
                         where c.Shopping && c.lang == "fa" && c.published
                         select c;

                var group = q1.FirstOrDefault(x => x.fid == id);

                var Groups = (from c in q1
                              where c.fpid == id
                              orderby c.sortedId
                              select c).AsQueryable();

                ProductsList = new List<tblProduct>();

                foreach (var item in Groups) fillAllSubProduct(item);

                if (group != null && group.Products.Any())
                    ProductsList.InsertRange(0, group.Products.Where(c => c.published));

                if (!string.IsNullOrEmpty(search_text))
                    ProductsList = ProductsList.Where(c => c.name.Contains(search_text)).ToList();

                if (minPrice > 0)
                    ProductsList = ProductsList.Where(c => c.newPrice >= minPrice).ToList();

                if (maxPrice > 0)
                    ProductsList = ProductsList.Where(c => c.newPrice <= maxPrice).ToList();

                if (minPrice > 0 && maxPrice > 0)
                    ProductsList = ProductsList.Where(c => c.newPrice >= minPrice && c.newPrice <= maxPrice).ToList();

                switch (sort)
                {
                    case 2:
                        ProductsList = ProductsList.OrderBy(c => c.newPrice).ToList();
                        break;
                    case 3:
                        ProductsList = ProductsList.OrderByDescending(c => c.newPrice).ToList();
                        break;
                    case 5:
                        ProductsList = ProductsList.OrderByDescending(c => c.visited).ToList();
                        break;
                    case 6:
                        ProductsList = ProductsList.OrderByDescending(c => c.Discount.Percent).ToList();
                        break;
                    default:
                        ProductsList = ProductsList.OrderByDescending(c => c.id).ToList();
                        break;
                }


                if (cat_item != null)
                    ProductsList = ProductsList.Where(c => cat_item.Count(a => a == c.categoryId) > 0).ToList();

                if (filter_item == null || !filter_item.Any())
                    _fProductsList = ProductsList;



                //if (filter_item != null)
                //{
                //    var filterList = db.ProductOptions.Where(c => filter_item.Count(a => a == c.CategorySpecificationItemsId) > 0).Select(c => c.ProductId).ToList();

                //    // ProductsList = ProductsList.Where(c => filterList.Count(a => a == c.id) > 0).ToList();
                //}


                //foreach (var item in filter_item)
                //{
                //    _fProductsList.AddRange(ProductsList.Where(c => c.ProductOptions.Count(a => a.CategorySpecificationItemsId == item) > 0).ToList());

                //}

                List<int> spId = new List<int>();

                foreach (var attId in filter_item)
                {
                    var find = db.CategorySpecificationItems.Find(attId);

                    if (spId.Count(c => c == find.CategorySpecificationId) <= 0)
                    {
                        spId.Add(find.CategorySpecificationId);
                    }

                    if (spId.Count <= 1)
                        _fProductsList.AddRange(ProductsList.Where(c => c.ProductOptions.Count(a => a.CategorySpecificationItemsId == attId) > 0).ToList());
                    else
                        _fProductsList = _fProductsList.Where(c => c.ProductOptions.Count(a => a.CategorySpecificationItemsId == attId) > 0).ToList();

                }


            }
            catch (Exception er) { }

            int ListCount = _fProductsList.Count();

            _fProductsList = _fProductsList.Skip((page - 1) * page_size).Take(page_size).ToList();

            //Paging Items
            ViewData["Start"] = ((page - 1) * page_size) == 0 ? 0 : ((page - 1) * page_size);
            ViewData["End"] = (page * page_size) > ListCount ? ListCount : (page * page_size);
            ViewData["TotalItems"] = ListCount;
            ViewData["PageNumber"] = Math.Ceiling((decimal)ListCount / (decimal)page_size).ToInt32();
            ViewData["Page"] = page;

            ViewData["Class"] = "col-sm-6 col-md-4 product-page";


            return Json(new AlertData
            {
                Html = this.RenderPartialToString("_SlidesProducts", _fProductsList),
                Count = ListCount,
                Paging = this.RenderPartialToString("_ListPaging"),
            });

        }

        private List<tblProduct> fillAllSubProduct(tblProductCategory category)
        {
            ProductsList.AddRange(category.Products.Where(c => c.tblProductCategory.Shopping && c.published));

            foreach (var items in category.Childrens)
                fillAllSubProduct(items);

            return ProductsList.ToList();
        }

        public ActionResult Compare(string name)
        {
            List<tblProduct> List = new List<tblProduct>();

            foreach (var item in name.Split(','))
            {
                var find = db.Products.Find(item.ToInt32());
                if (find != null)
                {
                    List.Add(find);
                }
            }

            return View(List);
        }

        public async Task<ActionResult> Info(string name = null)
        {
            if (name == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            tblProduct product = await db.Products.SingleOrDefaultAsync(c => c.aliasName.Equals(name));
            if (product == null)
            {
                return HttpNotFound();
            }

            product.visited += 1;
            db.SaveChanges();

            product.ProductComments = product.ProductComments.Where(c => c.Published).OrderByDescending(c => c.Id).ToList();
            product.ColorSizeStocks = product.ColorSizeStocks.Where(x => x.Stock > 0).ToList();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> submitComment(ProductComment model)
        {
            if (string.IsNullOrEmpty(model.Comment))
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("توجه", "متن نظر خود را وارد نمایید", AlertMessageType.warning).Script
                });

            model.Date = DateTime.Now;
            model.UserId = User.Identity.GetUserId();
            var user = db.Users.Find(model.UserId);

            var product = await db.Products.FindAsync(model.ProductId);
            product.ProductComments.Add(model);

            if (await db.SaveChangesAsync() > 0)
            {
                new Sarookwear.Helpers.SMS().Send($"کامنت جدید برای {product.name} در ساروک", new[] { user.Mobile });

                return Json(new AlertData
                {
                    Success = true,
                    Script = ToastMessage.Show("ثبت موفق", "نظر شما با موفقیت ارسال شد،پس از بررسی توسط ناظر منتشر خواهد شد", AlertMessageType.success).Script
                });
            }
            else
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("ثبت ناموفق", "در حال حاظر امکان ثبت نظر وجود ندارد", AlertMessageType.error).Script
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult> commentLike()
        {
            var id = Request.Form["id"].ToInt32();

            var find = await db.ProductComments.FindAsync(id);

            if (!find.ProductCommentLikes.Any())
            {
                find.ProductCommentLikes.Add(new ProductCommentLike
                {
                    UserId = GetUserId(),
                    Date = DateTime.Now,
                    LikeNumber = 1,
                });
            }
            else
            {
                var findUserLike = find.ProductCommentLikes.SingleOrDefault(c => c.UserId == GetUserId());
                if (findUserLike == null)
                {
                    find.ProductCommentLikes.Add(new ProductCommentLike
                    {
                        UserId = GetUserId(),
                        Date = DateTime.Now,
                        LikeNumber = 1,
                    });
                }
                else if (findUserLike.LikeNumber == 0)
                {
                    findUserLike.LikeNumber = 1;
                    findUserLike.DisLikeNumber = 0;
                }
            }

            if (await db.SaveChangesAsync() > 0)
                return Json(new
                {
                    success = true,
                    message = "نظر شما با موفقیت ارسال شد،پس از بررسی توسط ناظر منتشر خواهد شد"
                });
            else
            {
                return Json(new
                {
                    success = false,
                    message = "خطا در برقراری ارتباط با سرور"
                });
            }

        }

        [HttpPost]
        public async Task<ActionResult> commentDisLike(int id)
        {
            var find = await db.ProductComments.FindAsync(id);

            if (!find.ProductCommentLikes.Any())
            {
                find.ProductCommentLikes.Add(new ProductCommentLike
                {
                    UserId = GetUserId(),
                    Date = DateTime.Now,
                    DisLikeNumber = 1,
                });
            }
            else
            {
                var findUserLike = find.ProductCommentLikes.SingleOrDefault(c => c.UserId == GetUserId());
                if (findUserLike == null)
                {
                    find.ProductCommentLikes.Add(new ProductCommentLike
                    {
                        UserId = GetUserId(),
                        Date = DateTime.Now,
                        DisLikeNumber = 1,
                    });
                }
                else if (findUserLike.DisLikeNumber == 0)
                {
                    findUserLike.LikeNumber = 0;
                    findUserLike.DisLikeNumber = 1;
                }
            }

            if (await db.SaveChangesAsync() > 0)
                return Json(new
                {
                    success = true,
                    message = "نظر شما با موفقیت ارسال شد،پس از بررسی توسط ناظر منتشر خواهد شد",
                });
            else
            {
                return Json(new
                {
                    success = false,
                    message = "خطا در برقراری ارتباط با سرور"
                });
            }

        }

       

        [HttpPost]
        public async Task<ActionResult> getPriceAffect(int productId, int colorId, int sizeId)
        {
            var product = await db.Products.FindAsync(productId);

            var findStock = product.ColorSizeStocks.SingleOrDefault(c => c.ColorId == colorId && c.SizeId == sizeId);

            long productPrice = product.newPrice == null ? 0 : product.newPrice.ToInt64();

            var price = (productPrice + findStock.Price);

            price = Setting.IsRial ? price * 10 : price;

            return Json(new { price = price.ToPrice(), stockId = findStock.Id });
        }
       
       

        public async Task<ActionResult> Search(string name)
        {
            var products = await db.Products.AsNoTracking().Where(c => c.tblProductCategory.Shopping && c.lang == "fa" && c.published == true && (c.name.ToLower().Contains(name.ToLower()) || c.tblProductCategory.fname.ToLower().Contains(name.Trim().ToLower()))).ToListAsync();
            ViewBag.Text = name;
            ViewData["Class"] = "col-sm-6 col-md-4 col-lg-3 product-page";

            return View(products);
        }

        public async Task<ActionResult> p(int id)
        {
            var find = await db.Products.FindAsync(id);

            return RedirectToAction("Info", new { name = find.aliasName });
        }

        [HttpPost]
        public async Task<ActionResult> viewMoreImage(int id)
        {
            var find = await db.Products.FindAsync(id);

            return Json(this.RenderPartialToString("_ProductImages", find));
        }
    }

}
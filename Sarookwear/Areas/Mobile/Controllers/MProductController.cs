using Microsoft.AspNet.Identity;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Areas.Mobile.Services;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using System.Web.Routing;

namespace Sarookwear.Areas.mobile.Controllers
{
    public class MProductController : Controller
    {

        readonly IProductCategoryService categoryService;
        readonly IProductService productService;
        readonly IUserService userService;
        readonly IProductCommentService productCommentService;
        readonly ICategorySpecService categorySpecService;

        public List<tblProduct> ProductsList { get; set; }


        public MProductController()
        {
            this.categoryService = new ProductCategoryService();
            this.productService = new ProductService();
            this.userService = new UserService();
            this.productCommentService = new ProductCommentService();
            this.categorySpecService = new CategorySpecService();
        }


        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Products(string name)
        {

            if (string.IsNullOrEmpty(name))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var category = categoryService.GetCategory(name);
            if (category == null) return HttpNotFound();


            if (category.Parent != null && category.Parent.fpid == null)
            {
                return View("Categories", category);
            }

            return View(category);
        }

        public JsonResult GetCategoryProducts(int page_size = 20, int page = 1, int id = 2, string search_text = null, int sort = 3, List<int> cat_item = null, List<int> filter_item = null, int minPrice = 0, int maxPrice = 0)
        {
            var _fProductsList = new List<tblProduct>();

            try
            {
                var q1 = categoryService.Categories();

                var category = q1.FirstOrDefault(x => x.fid == id);

                var Groups = (from c in q1
                              where c.fpid == id
                              orderby c.sortedId
                              select c).AsQueryable();

                ProductsList = new List<tblProduct>();

                foreach (var item in Groups) FillAllSubProduct(item);

                if (category != null && category.Products.Any())
                    ProductsList.InsertRange(0, category.Products.Where(c => c.published));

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


                List<int> spId = new List<int>();

                foreach (var attId in filter_item)
                {
                    var find = categorySpecService.CategorySpecificationItem(attId);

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

        private List<tblProduct> FillAllSubProduct(tblProductCategory category)
        {
            ProductsList.AddRange(category.Products.Where(c => c.tblProductCategory.Shopping && c.published));

            foreach (var items in category.Childrens)
                FillAllSubProduct(items);

            return ProductsList.ToList();
        }

        public ActionResult Compare(string name)
        {
            List<tblProduct> List = new List<tblProduct>();

            foreach (var item in name.Split(','))
            {
                var find = productService.GetProduct(item.ToInt32());
                if (find != null)
                {
                    List.Add(find);
                }
            }

            return View(List);
        }

        public ActionResult Product(string name = null)
        {
            if (name == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var product = productService.GetProduct(name);
            if (product == null) return HttpNotFound();

            product.ProductComments = product.ProductComments.Where(c => c.Published).OrderByDescending(c => c.Id).ToList();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitComment(ProductComment model)
        {
            if (string.IsNullOrEmpty(model.Comment))
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("توجه", "متن نظر خود را وارد نمایید", AlertMessageType.warning).Script
                });

            model.Date = DateTime.Now;
            model.UserId = User.Identity.GetUserId();
            productCommentService.AddComment(model);

            var user = userService.GetUser(model.UserId);
            var product = productService.GetProduct(model.ProductId);


            new Helpers.SMS().Send($"کامنت جدید برای {product.name} در ساروک", new[] { user.Mobile });

            return Json(new AlertData
            {
                Success = true,
                Script = ToastMessage.Show("ثبت موفق", "نظر شما با موفقیت ارسال شد،پس از بررسی توسط ناظر منتشر خواهد شد", AlertMessageType.success).Script
            });
        }

        [HttpPost]
        public ActionResult CommentLike(int id)
        {
            var comment = productCommentService.Comment(id);
            if (comment == null)
            {
                return Json(new
                {
                    success = false,
                    message = "کامنت یافت نشد"
                });
            }

            productCommentService.LikeComment(id, User.Identity.GetUserId());

            return Json(new
            {
                success = true,
                message = "نظر شما با موفقیت ارسال شد"
            });
        }

        [HttpPost]
        public ActionResult CommentDisLike(int id)
        {
            var comment = productCommentService.Comment(id);
            if (comment == null)
            {
                return Json(new
                {
                    success = false,
                    message = "کامنت یافت نشد"
                });
            }

            productCommentService.DisLikeComment(id, User.Identity.GetUserId());

            return Json(new
            {
                success = true,
                message = "نظر شما با موفقیت ارسال شد"
            });

        }

        [HttpPost]
        public ActionResult GetPriceAffect(int productId, int colorId, int sizeId)
        {
            var product = productService.GetProduct(productId);

            var findStock = product.ColorSizeStocks.SingleOrDefault(c => c.ColorId == colorId && c.SizeId == sizeId);

            long productPrice = product.newPrice == null ? 0 : product.newPrice.ToInt64();

            var price = (productPrice + findStock.Price).ToPrice();

            var result = new
            {
                Price = price,
                StockId = findStock.Id
            };

            return Json(result);
        }

        public ActionResult Search()
        {
            return View();
        }

        public ActionResult SearchResult(string key)
        {
            var products = productService.Products(key);
            ViewBag.Text = key;
            return View(products);
        }

        public ActionResult P(int id)
        {
            var product = productService.GetProduct(id);
            if (product == null)
            {
                return Json(new
                {
                    success = false,
                    message = "محصول یافت نشد"
                });
            }
            return RedirectToAction("Info", new { name = product.aliasName });
        }

        [HttpPost]
        public ActionResult ViewMoreImage(int id)
        {
            var product = productService.GetProduct(id);
            if (product == null)
            {
                return Json(new
                {
                    success = false,
                    message = "محصول یافت نشد"
                });
            }
            return Json(this.RenderPartialToString("_ProductImages", product));
        }
    }

}
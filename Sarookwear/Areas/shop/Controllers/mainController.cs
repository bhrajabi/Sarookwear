using Sarookwear.Models.DBModels;
using MvcShop.Helpers.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Caching;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Sarookwear.Areas.shop.Controllers
{
    public class MainController : BaseController
    {
        private static readonly MemoryCache _cache = MemoryCache.Default;
        public List<tblProduct> ProductsList { get; set; }
        //public IEnumerable<tblProductCategory> Categories { get; set; }

        public Dictionary<tblProductCategory, IEnumerable<tblProduct>> ModelList;
        public MainController()
        {
            //Categories();
        }
        public void StoreItemsInCache()
        {
            var cacheItemPolicy = new CacheItemPolicy()
            {
                AbsoluteExpiration = DateTime.Now.AddDays(1),
            };

            var db = new ApplicationDbContext();

            //Local Resources

            string query = $"select * from [dbo].[tblProductCategory] where lang='fa' and published='1'";

            var resource = db.ProductCategories.SqlQuery(query).AsNoTracking();

            _cache.Add("Categories", resource, cacheItemPolicy);


        }
        public IEnumerable<tblProductCategory> Categories()
        {
            if (_cache.Get("Categories") == null)
                StoreItemsInCache();

            return _cache.Get("Categories") as IEnumerable<tblProductCategory>;
        }


        //[OutputCache(Duration =int.MaxValue)]
        public async Task<ActionResult> Index()
        {
            //var List = db.tblProducts.AsNoTracking().AsEnumerable().Where(c => c.lang == "fa" && c.published);

            // ViewData["categories"] = db.tblProductCategories.AsNoTracking().Where(c => c.published && c.Shopping && c.fpid == 2);


            //string query = $"SELECT * FROM tblProducts WHERE lang='fa' AND Published='1'";

            //var List = await db.tblProducts.SqlQuery(query).AsNoTracking().ToListAsync();

            //return View(List);

            return View();
        }


        public async Task<ActionResult> LoadMain()
        {
            var List = await GetProducts();

            return Json(this.RenderPartialToString("_MainPage", List));
        }

        public async Task<ActionResult> MainMenu()
        {
            var List = await db.ProductCategories.AsNoTracking().Where(c => c.lang == "fa" && c.published && c.Shopping && c.fpid == 2).ToListAsync();


            return Json(this.RenderPartialToString("_TopMenu", List), JsonRequestBehavior.AllowGet);
        }

        public ActionResult resetcache()
        {
            var mainIndex = "/shop/main";
            Response.RemoveOutputCacheItem(mainIndex);

            return Json(true, JsonRequestBehavior.AllowGet);
        }


        //public JsonResult LoadData(int id = 2, bool isNew = false, bool mostVisited = false)
        //{

        //    var Groups = Categories().Where(c => c.fid == id).OrderBy(c => c.sortedId);

        //    List<string> lstData = new List<string>();

        //    foreach (var item in Groups)
        //    {
        //        ProductsList = new List<tblProduct>();
        //        ModelList = new Dictionary<tblProductCategory, IEnumerable<tblProduct>>();
        //        var plist = fillAllSubProduct(item);

        //        if (isNew)
        //            plist = plist.Where(c => c.isNew).ToList();

        //        if (mostVisited)
        //            plist = plist.OrderByDescending(c => c.visited).ToList();

        //        ModelList.Add(item, plist);

        //        lstData.Add(this.RenderPartialToString("_ProductCategoryPartial", ModelList));
        //    }

        //    return Json(lstData);
        //}

        private async Task<List<tblProduct>> fillAllSubProduct(tblProductCategory category)
        {
            foreach (var items in category.Childrens.Where(c => c.Shopping))
            {
                var list = items.Products.Where(c => c.published == true);

                var result = list.OrderBy(n => Guid.NewGuid()).Select(x => x).Take(10);
                ProductsList.AddRange(result);

                await fillAllSubProduct(items);
            }

            return ProductsList.OrderByDescending(c => c.id).Take(30).ToList();
        }

        public async Task<List<tblProduct>> GetProducts()
        {
            ProductsList = new List<tblProduct>();

            ProductsList = await db.Products.AsNoTracking().Where(c => c.tblProductCategory.Shopping && c.published && c.lang == "fa").ToListAsync();

            return await Task.Run(() => ProductsList);
        }

        public async Task<JsonResult> GetProductsFromCategory(int id)
        {
            ProductsList = new List<tblProduct>();
            var products = await fillAllSubProduct(db.ProductCategories.Find(id));

            var r = new
            {
                html = this.RenderPartialToString("_SlidesProductsHomePage", products.OrderBy(n => Guid.NewGuid()))
            };

            return Json(r, JsonRequestBehavior.AllowGet);

        }
        public async Task<JsonResult> GetNewProductsFromCategory(int id)
        {
            ProductsList = new List<tblProduct>();
            var products = await fillAllSubProduct(db.ProductCategories.Find(id));

            var r = new
            {
                html = this.RenderPartialToString("_SlidesProductsHomePage", products.OrderByDescending(c => c.id).OrderBy(n => Guid.NewGuid()))
            };

            return Json(r, JsonRequestBehavior.AllowGet);

        }
        public async Task<JsonResult> GetMoreSaleProductsFromCategory(int id)
        {
            ProductsList = new List<tblProduct>();
            var products = await fillAllSubProduct(db.ProductCategories.Find(id));

            var r = new
            {
                html = this.RenderPartialToString("_SlidesProductsHomePage", products.Where(c => c.newPrice > 0).OrderByDescending(n => n.OrderItems.Count))
            };

            return Json(r, JsonRequestBehavior.AllowGet);

        }


        public async Task<ActionResult> shareProduct(int id)
        {
            var product = await db.Products.FindAsync(id);
            return Json(this.RenderPartialToString("_Share", product), JsonRequestBehavior.AllowGet);
        }

        public ActionResult SendEmail(int id, string email)
        {
            var find = db.Products.Find(id);

            string message = $"<h4>سلام</h4><h3>یک دوست این محصول را به شما پیشنهاد داده است</h3><p>{DateTime.Now.ToStringShamsiDate()}</p>" +
                                    "<ul style=*direction:rtl;list-style:none;font-size: 1.5em;*>" +
                                            $"<li style=*margin-left:10px*><img src=*https://sarookwear.com{find.thumbnileImage}* alt=*{find.name}* /></li>" +
                                            $"<li style=*margin-left:10px*>{find.name}</li>" +
                                            $"<li>{find.newPrice.ToPrice()} تومان </li>" +
                                     "</ul>" +
                            $"</br><div style=*margin-bottom: 15px;*><a style=*padding:10px;width:1000px;background: #ea1c30;font-size: 1.2em;margin: 15px;text-decoration: none;color: #fff;border-radius: 10px;font-family: tahoma;* href=*https://sarookwear.com/shop/product/{find.aliasName}*>مشاهده محصول</a></div>";

            var r = new MailSender().SendMail("از طرف دوست", message.Replace('*', '"'), email);

            return Json(r);
        }

        public async Task<JsonResult> NewProducts()
        {

            var Products = await db.Products.AsNoTracking().Where(c => c.tblProductCategory.Shopping && c.published && c.lang == "fa").ToListAsync();

            var Result = new
            {
                html = this.RenderPartialToString("_SlidesProductsHomePage", Products.OrderByDescending(c => c.id).Take(20).OrderBy(c => Guid.NewGuid())),

            };


            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        public async Task<JsonResult> MoreVisited()
        {

            var Products = await db.Products.AsNoTracking().Where(c => c.tblProductCategory.Shopping && c.published && c.lang == "fa").ToListAsync();

            var Result = new
            {

                html = this.RenderPartialToString("_SlidesProductsHomePage", Products.OrderByDescending(c => c.visited).Take(20)),

            };


            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        public async Task<JsonResult> MoreSale()
        {

            var Products = await db.Products.AsNoTracking().Where(c => c.tblProductCategory.Shopping && c.published && c.lang == "fa" && c.newPrice > 0).ToListAsync();

            var Result = new
            {
                html = this.RenderPartialToString("_SlidesProductsHomePage", Products.OrderByDescending(c => c.OrderItems.Count).Take(20)),
            };


            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        public async Task<JsonResult> Selected()
        {

            var Products = await db.Products.AsNoTracking().Where(c => c.tblProductCategory.Shopping && c.published && c.lang == "fa").ToListAsync();

            var Result = new
            {
                html = this.RenderPartialToString("_SlidesProductsHomePage", Products.OrderBy(c => Guid.NewGuid()).Take(20))
            };


            return Json(Result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Support()
        {
            return View();
        }
    }
}
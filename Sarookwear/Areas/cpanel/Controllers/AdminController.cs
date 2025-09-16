using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{

    public class AdminController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Admin.Index")]
        public ActionResult Index()
        {
            return View();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Admin.FileManager")]
        public ActionResult FileManager()
        {
            return View();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Admin.dashboard")]
        public ActionResult dashboard()
        {
            return View();
        }

        public ActionResult UsersCount()
        {
            return Json(db.Users.Count(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult CommentsCount()
        {
            return Json(db.ProductComments.Count(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult OrdersCount()
        {
            return Json(db.Orders.Where(c => c.IsComplated).Count(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult OrdersAmount()
        {
            return Json(db.Orders.Where(c => c.IsComplated).Sum(c => c.OrderAmount).ToPrice(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult getCustomerChart()
        {
            var v = Request.Form["time"].ToString();
           
            List<chartData> lst = new List<chartData>();

            var l = (from p in db.Users
                     group p by p.Crd.Month into m
                     select new
                     {
                         month = m.Key,
                         count = m.Count()
                     }).ToList();


            var pc = new PersianCalendar();

            foreach (var items in l)
            {
                var d = pc.GetMonth(new DateTime(DateTime.Now.Year, items.month, 1));
                lst.Add(new chartData { Month = d, Lable = d.ToPersianMonth(), Value = items.count });
            }

            for (int i = 0, y = 1; i < 12; i++, y++)
            {
                if (!lst.Where(c => c.Month == y).Any())
                {
                    lst.Add(new chartData { Month = y, Lable = y.ToPersianMonth(), Value = 0 });
                }
            }

            lst = lst.OrderBy(c => c.Month).ToList();

            return Json(lst);
        }

        public JsonResult getOrdersChart()
        {
            List<chartData> lst = new List<chartData>();

            var l = (from p in db.Orders.Where(c=>c.IsComplated)
                     group p by p.Crd.Month into m
                     select new
                     {
                         month = m.Key,
                         count = m.Count()
                     }).ToList();


            var pc = new PersianCalendar();

            foreach (var items in l)
            {
                var d = pc.GetMonth(new DateTime(DateTime.Now.Year, items.month, 1));
                lst.Add(new chartData { Month = d, Lable = d.ToPersianMonth(), Value = items.count });
            }

            for (int i = 0, y = 1; i < 12; i++, y++)
            {
                if (!lst.Where(c => c.Month == y).Any())
                {
                    lst.Add(new chartData { Month = y, Lable = y.ToPersianMonth(), Value = 0 });
                }
            }

            lst = lst.OrderBy(c => c.Month).ToList();
            return Json(lst);
        }

        public JsonResult LastComments()
        {
            return Json(this.RenderPartialToString("_LastComments", db.ProductComments.OrderByDescending(c => c.Id).Take(5)), JsonRequestBehavior.AllowGet);
        }

        //public JsonResult getProductCategoryChart()
        //{

        //    //var userCategories = GetUser.Categories.ToList();

        //    List<mChartData> lst = new List<mChartData>();

        //    var orders = (from p in db.Orders.Where(c => c.IsComplated).ToList()
        //                  from x in p.OrderItems
        //                  select p).AsEnumerable();


        //    var l = (from p in orders
        //             from x in p.OrderItems
        //             group x by x.Product.tblProductCategory.fname into m
        //             select new
        //             {
        //                 CategoryName = m.Key,
        //                 count = m.Count()
        //             }).ToList();

        //    var pc = new PersianCalendar();

        //    foreach (var item in l)
        //    {
        //        lst.Add(new mChartData { Name = item.CategoryName, Count = item.count });
        //    }

        //    return Json(lst);
        //}
        //public JsonResult getVisitChart()
        //{

        //    var userCategories = GetUser.Categories.ToList();

        //    List<mChartData> lst = new List<mChartData>();

        //    var products = (from p in db.tblProducts.Where(c=>c.lang=="fa").ToList()
        //                    select p).AsEnumerable();

        //    var pc = new PersianCalendar();

        //    foreach (var item in products)
        //    {

        //        lst.Add(new mChartData { Name = item.name, Count = item.visited != null ? item.visited.ToInt32() : 0 });
        //    }

        //    return Json(lst);
        //}
    }
}
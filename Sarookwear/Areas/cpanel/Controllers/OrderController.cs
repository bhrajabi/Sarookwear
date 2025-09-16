using Microsoft.Ajax.Utilities;
using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;
using Stimulsoft.Report;
using Stimulsoft.Report.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class OrderController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Order.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1,
            int CategorySpecificationId = -1, DateTime? _dateStartM = null, DateTime? _dateEndM = null, int PayStatus = 1, int DiscountStatus = 1, string productId = null, string groupId = null, int Company = -1)
        {
            var pc = new PersianCalendar();

            if (_dateStartM == null)
                _dateStartM = pc.ToDateTime(pc.GetYear(DateTime.Now), pc.GetMonth(DateTime.Now), 1, 0, 0, 0, 0).Date;

            if (_dateEndM == null)
                _dateEndM = DateTime.Now.Date;



            var List = db.Orders.AsNoTracking().AsEnumerable().Where(c => c.IsComplated == PayStatus.ToBoolean() && c.Crd.Date >= _dateStartM && c.Crd.Date <= _dateEndM);

            if (DiscountStatus < 1)
                List = List.Where(c => c.OrderDiscountAmount > 0);


            if (!string.IsNullOrEmpty(groupId))
            {
                int pId = groupId.ToInt32();

                var findGroup = db.ProductCategories.Find(pId);
                ProductsList = new List<tblProduct>();

                fillAllSubProduct(findGroup);

                List = List.Where(c => c.OrderItems.Where(x => ProductsList.Count(v => v.id == x.ProductId) > 0).Any());
            }

            if (!string.IsNullOrEmpty(productId))
            {
                int pId = productId.ToInt32();
                List = List.Where(c => c.OrderItems.Count(x => x.Product.id == pId) > 0);
            }

            int ListCount = List.Count();

            var totalSum = List.Where(c => c.IsComplated).Sum(c => c.OrderAmount);
            ViewData["TotalAmount"] = Setting.IsRial ? totalSum * 10 : totalSum;
            var totalDiscount = List.Where(c => c.IsComplated).Sum(c => c.OrderDiscountAmount);
            ViewData["OrderDiscountAmount"] = Setting.IsRial ? totalDiscount * 10 : totalDiscount;

            List = List.OrderByDescending(c => c.Id).Skip((page - 1) * page_size).Take(page_size).ToList();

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
                    Count = ListCount,
                    Paging = this.RenderPartialToString("_Paging", model.PagingItems),
                };

                return Json(result);
            }
            else
                return View(model);

        }

        public List<tblProduct> ProductsList { get; set; }
        private List<tblProduct> fillAllSubProduct(tblProductCategory category)
        {
            foreach (var item in category.Childrens)
            {
                ProductsList.AddRange(item.Products);

                fillAllSubProduct(item);
            }

            return ProductsList.ToList();
        }


        [ClaimsAuthorize(claimType: "Permission", claimValue: "Order.viewOrder")]
        [HttpPost]
        public ActionResult viewOrder(int id)
        {
            var findOrder = db.Orders.Find(id);
            return Json(new AlertData
            {
                Success = true,
                Html = this.RenderPartialToString("_OrdersInfo", findOrder)
            }, JsonRequestBehavior.AllowGet);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Order.changeStatus")]
        [HttpPost]
        public ActionResult changeStatus(int id, int statusId)
        {
            var findOrder = db.Orders.Find(id);
            findOrder.OrderStatus_Id = statusId;
            var findStatus = db.OrderStatus.Find(statusId);

            if (db.SaveChanges() > 0)
            {
                new Sarookwear.Helpers.SMS().Send("وضعیت سفارش شما:" + findStatus.Name + Environment.NewLine + "شماره پیگیری:" + findOrder.RefID + Environment.NewLine + "صنایع الکترونیک ساروک", new[] { findOrder.User.Mobile, "09359656582" });

                return Json(new AlertData
                {
                    Success = true,
                    Script = ToastMessage.Show("عملیات موفق", "درخواست با موفقیت انجام شد", AlertMessageType.success).Script
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("عملیات ناموفق", "درخواست با موفقیت انجام نشد", AlertMessageType.error).Script
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Order.sendPostTrackId")]
        [HttpPost]
        public ActionResult sendPostTrackId(int id, string postTrackId)
        {
            var findOrder = db.Orders.Find(id);
            findOrder.PostTrackId = postTrackId;

            if (db.SaveChanges() > 0)
            {
                new Sarookwear.Helpers.SMS().Send("شناسه مرسوله پستی:" + postTrackId + Environment.NewLine + "شماره پیگیری:" + findOrder.RefID + Environment.NewLine + "صنایع الکترونیک ساروک", new[] { findOrder.User.Mobile, "09359656582" });

                return Json(new AlertData
                {
                    Success = true,
                    Script = ToastMessage.Show("عملیات موفق", "درخواست با موفقیت انجام شد", AlertMessageType.success).Script
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("عملیات ناموفق", "درخواست با موفقیت انجام نشد", AlertMessageType.error).Script
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Order.Print")]
        public ActionResult Print()
        {
            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Order.PrintPage")]
        public virtual ActionResult PrintPage(int? id, bool r = false)
        {
            var order = db.Orders.Find(id);

            DataSet ds = new DataSet();
            DataTable dt = new DataTable("SaleFactor");

            dt.Columns.Add("Id");
            dt.Columns.Add("RefId");
            dt.Columns.Add("CustomerName");
            dt.Columns.Add("Mobile");
            dt.Columns.Add("Address");
            dt.Columns.Add("PostalCode");
            dt.Columns.Add("OrderDate");
            dt.Columns.Add("FinalAmount");
            dt.Columns.Add("AmountTax");
            dt.Columns.Add("OrderAmount");
            dt.Columns.Add("ShippingCost");
            dt.Columns.Add("Discount");

            ds.Tables.Add(dt);

            DataTable dtData = new DataTable("OrderList");
            dtData.Columns.Add("Id");
            dtData.Columns.Add("Name");
            dtData.Columns.Add("Value");
            dtData.Columns.Add("Price");
            dtData.Columns.Add("WidthDisPrice");

            ds.Tables.Add(dtData);
            var finduser = order.User;
            DataRow row = dt.NewRow();
            int Rial = 1;
            var currencyId = "تومان";
            if (Setting.IsRial)
            {
                Rial = 10;
                currencyId = "ریال";
            }


            foreach (var item in order.OrderItems.OrderBy(x => x.Product.id))
            {
                var colorSizeStock = db.ColorSizeStocks.Where(x => x.ProductId == item.ProductId && x.ColorId == item.ColorId && x.SizeId == item.SizeId).FirstOrDefault();

                DataRow rowList = dtData.NewRow();
                rowList["Id"] = item.Product.Code == null ? item.Product.id.ToString() : item.Product.Code;
                rowList["Name"] = item.Product.name + "             [" + colorSizeStock.Color.Name + " " + colorSizeStock.Size.Name + " ] ";
                rowList["Value"] = item.Qty;
                rowList["Price"] = item.OrginalProductCost;
                dtData.Rows.Add(rowList);

            }

            var amount = order.OrderItems.Sum(x => x.Qty * x.OrginalProductCost);

            row["Id"] = id.ToString();
            row["RefId"] = order.RefID;

            row["CustomerName"] = finduser.FirstName + " " + finduser.LastName;
            row["Mobile"] = finduser.Mobile;
            row["Address"] = finduser.Proviance + "-" + finduser.City + "-" + finduser.Address;
            row["PostalCode"] = finduser.PostalCode;
            row["OrderDate"] = order.Crd.ToShamsi();

            row["OrderAmount"] = amount.ToPrice();
            row["ShippingCost"] = amount > Setting.FreeShippingValue * Rial ? 0 : order.ShippingMethod.Price * Rial;
            row["Discount"] = order.OrderDiscountAmount * Rial;
            row["FinalAmount"] = order.OrderAmount.ToPrice();

            dt.Rows.Add(row);



            var mainReport = new StiReport();

            mainReport.Dictionary.Clear();
            mainReport.Load(Server.MapPath("~/Areas/cpanel/Content/Reports/PiFactor.mrt"));

            mainReport.Compile();
            mainReport.RegData(ds);
            mainReport.Dictionary.Synchronize();
            mainReport["User"] = GetUser.FirstName + " " + GetUser.LastName;
            mainReport["ReportDate"] = DateTime.Now.ToShamsi();

            return StiMvcViewer.GetReportSnapshotResult(mainReport);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Order.PrintReport")]
        public ActionResult PrintReport()
        {
            StiReport report = StiMvcViewer.GetReportObject();

            // Some actions with report when printing

            return StiMvcViewer.PrintReportResult(report);
        }

        public virtual ActionResult ViewerEvent()
        {
            return StiMvcViewer.ViewerEventResult(HttpContext);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Order.Delete")]
        public ActionResult Delete(int id)
        {
            Order order = db.Orders.Find(id);
            db.Orders.Remove(order);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace Sarookwear.Areas.BPersianDate.Controllers
{
    public class BDateController : Controller
    {
        private PersianCalendar pc = new PersianCalendar();
        public ActionResult Index()
        {
            ViewData["year"] = pc.GetYear(DateTime.Now);
            ViewData["month"] = pc.GetMonth(DateTime.Now);

            return View();
        }

        public ActionResult TopDate()
        {
            var result = new
            {
                month = this.RenderPartialToString("~/Areas/BPersianDate/Views/Partials/_BMonth.cshtml", pc.GetMonth(DateTime.Now)),
                year = this.RenderPartialToString("~/Areas/BPersianDate/Views/Partials/_BYear.cshtml", pc.GetYear(DateTime.Now))
            };

            return Json(result);
        }

        public ActionResult Date()
        {
            int year = Request.Form["year"].ToInt32();
            int month = Request.Form["month"].ToInt32();
            string date = Request.Form["date"];

            DateViewModel model = new DateViewModel();

            model.Month = month;
            model.Year = year;
            model.Day = pc.GetDayOfMonth(DateTime.Now);

            model.CurrentDate = string.IsNullOrEmpty(date) ? DateTime.Now : date.ToMiladi();

            var result = new
            {
                days = this.RenderPartialToString("~/Areas/BPersianDate/Views/Partials/_BDate.cshtml", model),
            };

            return Json(result);
        }
    }
    public class DateViewModel
    {
        public int Days { get; set; }
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int DayOfWeekNameInMonth { get; set; }
        public DateTime CurrentDate { get; set; }
    }
}
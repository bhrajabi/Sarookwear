using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace Sarookwear.Areas.cpanel.Models.ViewModel
{
    public class DateViewModel
    {
        public DateViewModel()
        {
            GDateTime = DateTime.Now.Date;
            PDateTime = GDateTime.ToShamsi();

            var pc = new PersianCalendar();
            this.Year = pc.GetYear(GDateTime);
            this.Month = pc.GetMonth(GDateTime);
            this.Day = pc.GetDayOfMonth(GDateTime);

        }
        public DateViewModel(DateTime dt)
        {
            this.GDateTime = dt;

            PDateTime = GDateTime.ToShamsi();

            var pc = new PersianCalendar();
            this.Year = pc.GetYear(GDateTime);
            this.Month = pc.GetMonth(GDateTime);
            this.Day = pc.GetDayOfMonth(GDateTime);

        }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public DateTime GDateTime { get; set; }
        public DateTime ShamsiDateTime { get; set; }
        public string PDateTime { get; set; }
    }
}
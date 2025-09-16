using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
namespace Sarookwear.Models
{
    public static class Extention
    {
        public static string toPersian(this DateTime dt)
        {
            PersianCalendar pc = new PersianCalendar();
            return pc.GetYear(dt) + "/" + pc.GetMonth(dt) + "/" + pc.GetDayOfMonth(dt);
        }
        public static T CastTo<T>(this object obj)
        {
            return (T)obj;
        }

        public static DateTime toMiladi(this string str)
        {
            return new DateValidation().GetDate(str);
        }

    }
}

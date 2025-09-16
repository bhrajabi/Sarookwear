using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;



public class DateValidation
{
    public string date(string sr)
    {
        char[] srr;
        srr = sr.ToArray();
        string c = string.Empty;
        for (int i = 0; i < srr.Length; i++)
        {
            string srss = srr[i].ToString();
            switch (srss)
            {
                case "۰": c += "0";
                    break;
                case "۱": c += "1";
                    break;
                case "۲": c += "2";
                    break;
                case "۳": c += "3";
                    break;
                case "۴": c += "4";
                    break;
                case "۵": c += "5";
                    break;
                case "۶": c += "6";
                    break;
                case "۷": c += "7";
                    break;
                case "۸": c += "8";
                    break;
                case "۹": c += "9";
                    break;
                case "0": c += "0";
                    break;
                case "1": c += "1";
                    break;
                case "2": c += "2";
                    break;
                case "3": c += "3";
                    break;
                case "4": c += "4";
                    break;
                case "5": c += "5";
                    break;
                case "6": c += "6";
                    break;
                case "7": c += "7";
                    break;
                case "8": c += "8";
                    break;
                case "9": c += "9";
                    break;
                default:
                    c = sr;
                    break;
            }

        }
        return c;
    }
    public string GetDateStr(string str)
    {
        string st = str;
        string[] words = st.Split('/');
        string Result = string.Empty;
        string Year;
        string Month;
        string Day;
        Year = datestr(words[0]);
        Month = datestr(words[1]);
        Day = datestr(words[2]);
        Result = Year + "/" + Month + "/" + Day;
        return Result;
    }
    public string datestr(string sr)
    {
        char[] srr;
        srr = sr.ToArray();
        string c = string.Empty;
        for (int i = 0; i < srr.Length; i++)
        {
            string srss = srr[i].ToString();
            switch (srss)
            {
                case "0": c += "۰";
                    break;
                case "1": c += "۱";
                    break;
                case "2": c += "۲";
                    break;
                case "3": c += "۳";
                    break;
                case "4": c += "۴";
                    break;
                case "5": c += "۵";
                    break;
                case "6": c += "۶";
                    break;
                case "7": c += "۷";
                    break;
                case "8": c += "۸";
                    break;
                case "9": c += "۹";
                    break;
                case "۰": c += "۰";
                    break;
                case "۱": c += "۱";
                    break;
                case "۲": c += "۲";
                    break;
                case "۳": c += "۳";
                    break;
                case "۴": c += "۴";
                    break;
                case "۵": c += "۵";
                    break;
                case "۶": c += "۶";
                    break;
                case "۷": c += "۷";
                    break;
                case "۸": c += "۸";
                    break;
                case "۹": c += "۹";
                    break;
                default:
                    c = sr;
                    break;
            }

        }
        return c;
    }
    DateTime dt;
    public DateTime GetDate(string str)
    {

        string st = str;
        string[] words = st.Split('/');
        string Result = string.Empty;
        string Year;
        string Month;
        string Day;
        Year = dateR(words[0]);
        Month = dateR(words[1]);
        Day = dateR(words[2]);
        if (int.Parse(Month) > 12 || int.Parse(Day) > 31)
        {

            return dt;
        }
        else
        {

            // PersianCalendar pc = new PersianCalendar();
            dt = new DateTime(int.Parse(Year), int.Parse(Month), int.Parse(Day));
            return dt;
        }
    }
    public string dateR(string sr)
    {
        char[] srr;
        srr = sr.ToArray();
        string c = string.Empty;
        for (int i = 0; i < srr.Length; i++)
        {
            string srss = srr[i].ToString();
            switch (srss)
            {
                case "۰": c += "0";
                    break;
                case "۱": c += "1";
                    break;
                case "۲": c += "2";
                    break;
                case "۳": c += "3";
                    break;
                case "۴": c += "4";
                    break;
                case "۵": c += "5";
                    break;
                case "۶": c += "6";
                    break;
                case "۷": c += "7";
                    break;
                case "۸": c += "8";
                    break;
                case "۹": c += "9";
                    break;
                case "0": c += "0";
                    break;
                case "1": c += "1";
                    break;
                case "2": c += "2";
                    break;
                case "3": c += "3";
                    break;
                case "4": c += "4";
                    break;
                case "5": c += "5";
                    break;
                case "6": c += "6";
                    break;
                case "7": c += "7";
                    break;
                case "8": c += "8";
                    break;
                case "9": c += "9";
                    break;
                default:
                    c = sr;
                    break;
            }

        }
        return c;
    }

    public string MiladiToShamsi(DateTime Mdate)
    {
        System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
        string Result = pc.GetYear(Mdate).ToString();
        string Month = Convert.ToString(pc.GetMonth(Mdate));
        string day = Convert.ToString(pc.GetDayOfMonth(Mdate));
        Month = Month.Length == 1 ? "0" + Month : Month;
        day = day.Length == 1 ? "0" + day : day;
        Result += "/" + Month + "/" + day;
        return Result;
    }


    #region GetWeek
    public string getWeek(DayOfWeek Week, char type)
    {
        string WeekName = string.Empty;
        switch (Week)
        {
            case DayOfWeek.Friday: WeekName = "جمعه";
                break;
            case DayOfWeek.Monday: WeekName = "دوشنبه";
                break;
            case DayOfWeek.Saturday: WeekName = "شنبه";
                break;
            case DayOfWeek.Sunday: WeekName = "یکشنبه";
                break;
            case DayOfWeek.Thursday: WeekName = "پنج شنبه";
                break;
            case DayOfWeek.Tuesday: WeekName = "سه شبنه";
                break;
            case DayOfWeek.Wednesday: WeekName = "چهار شنبه";
                break;
            default:
                break;
        }

        if (type == 'A')
        {
            return WeekName;
        }
        else
        {
            return WeekName.Substring(0, 1);
        }

    }

    #endregion

    #region GetMounth
    public string getMounthName(int Mounth)
    {
        string MounthName = string.Empty;
        switch (Mounth)
        {
            case 1: MounthName = "فروردین";
                break;
            case 2: MounthName = "اردیبهشت";
                break;
            case 3: MounthName = "خرداد";
                break;
            case 4: MounthName = "تیر";
                break;
            case 5: MounthName = "مرداد";
                break;
            case 6: MounthName = "شهریور";
                break;
            case 7: MounthName = "مهر";
                break;
            case 8: MounthName = "آبان";
                break;
            case 9: MounthName = "آذر";
                break;
            case 10: MounthName = "دی";
                break;
            case 11: MounthName = "بهمن";
                break;
            case 12: MounthName = "اسفند";
                break;
        }
        return MounthName;
    }

    #endregion


}

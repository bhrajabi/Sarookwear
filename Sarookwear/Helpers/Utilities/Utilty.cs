using Sarookwear.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
public static class Utilty
{
    public enum ImageComperssion
    {
        Maximum = 50,
        Good = 60,
        Normal = 70,
        Fast = 80,
        Minimum = 90,
        Full = 100
    }

    public static void ResizeImage(this Stream inputStream, int width, int height, string savePath, ImageComperssion ic = ImageComperssion.Full)
    {
        System.Drawing.Image img = new Bitmap(inputStream);
        System.Drawing.Image result = new Bitmap(width, height);

        if (img.Width < width && img.Height < height)
        {
            Image newImage = MergeTwoImages(img, width, height);

            using (Graphics g = Graphics.FromImage(result))
            {
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.DrawImage(newImage, 0, 0, width, height);
            }
            //result.CompressImage(savePath, ic);
            result.Save(savePath);
        }
        else
        {
            using (Graphics g = Graphics.FromImage(result))
            {
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.DrawImage(img, 0, 0, width, height);
            }
            // result.CompressImage(savePath, ic);
            result.Save(savePath);
        }

        result.Save(savePath);
    }

    public static void ResizeImageForChat(this Stream inputStream, int width, int height, string savePath, ImageComperssion ic = ImageComperssion.Full)
    {
        System.Drawing.Image img = new Bitmap(inputStream);
        System.Drawing.Image result = new Bitmap(width, height);

        if (img.Width < width && img.Height < height)
        {
            Image newImage = MergeTwoImages(img, width, height);

            using (Graphics g = Graphics.FromImage(result))
            {
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.DrawImage(newImage, 0, 0, width, height);
            }
            //result.CompressImage(savePath, ic);
            result.Save(savePath);
        }
        else
        {
            using (Graphics g = Graphics.FromImage(result))
            {
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.DrawImage(img, 0, 0, width, height);
            }
            result.CompressImage(savePath, ic);
            //result.Save(savePath);
        }

        result.Save(savePath);
    }

    public static Bitmap MergeTwoImages(Image firstImage, int width, int height)
    {
        Image secondImage = new Bitmap(width, height);


        //int outputImageWidth = firstImage.Width > secondImage.Width ? firstImage.Width : secondImage.Width;

        //int outputImageHeight = firstImage.Height + secondImage.Height + 1;

        Bitmap outputImage = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

        using (Graphics graphics = Graphics.FromImage(outputImage))
        {
            graphics.DrawImage(firstImage, new Rectangle(new Point((width - firstImage.Width) / 2, (height - firstImage.Height) / 2), firstImage.Size),
                new Rectangle(new Point(), firstImage.Size), GraphicsUnit.Pixel);

            graphics.DrawImage(secondImage, new Rectangle(new Point(), secondImage.Size),
                new Rectangle(new Point(), secondImage.Size), GraphicsUnit.Pixel);
        }

        return outputImage;
    }

    public static void ResizeMasterImage(this Stream inputStream, int width, int height, string savePath, string background, ImageComperssion ic = ImageComperssion.Normal)
    {


        System.Drawing.Image img = new Bitmap(inputStream);

        System.Drawing.Image firstImage = new Bitmap(background);

        System.Drawing.Image result = new Bitmap(width, height);


        Bitmap outputImage = new Bitmap(width, width, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

        using (Graphics graphics = Graphics.FromImage(outputImage))
        {
            graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

            graphics.DrawImage(img, 0, 0, width, height);

            graphics.DrawImage(firstImage, 0, 0, width, height);

        }
        outputImage.CompressImage(savePath, ic);
    }

    public static void ResizeImage(this System.Drawing.Image img, int width, int height, string savePath, ImageComperssion ic = ImageComperssion.Normal)
    {
        System.Drawing.Image result = new Bitmap(width, height);
        using (Graphics g = Graphics.FromImage(result))
        {
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
            g.DrawImage(img, 0, 0, width, height);
        }
        result.Save(savePath, ImageFormat.Jpeg);
        //result.CompressImage(savePath, ic);
    }

    public static void ResizeImageByWidth(this Stream inputStream, int width, string savePath, ImageComperssion ic = ImageComperssion.Normal)
    {
        System.Drawing.Image img = new Bitmap(inputStream);
        int height = img.Height * width / img.Width;
        System.Drawing.Image result = new Bitmap(width, height);
        using (Graphics g = Graphics.FromImage(result))
        {
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
            g.DrawImage(img, 0, 0, width, height);
        }
        result.CompressImage(savePath, ic);
    }

    public static void ResizeImageByWidth(this System.Drawing.Image img, int width, string savePath, ImageComperssion ic = ImageComperssion.Normal)
    {
        int height = img.Height * width / img.Width;
        System.Drawing.Image result = new Bitmap(width, height);
        using (Graphics g = Graphics.FromImage(result))
        {
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
            g.DrawImage(img, 0, 0, width, height);
        }
        //result.CompressImage(savePath, ic);
        result.Save(savePath);
    }

    public static void ResizeImageByHeight(this Stream inputStream, int height, string savePath, ImageComperssion ic = ImageComperssion.Normal)
    {
        System.Drawing.Image img = new Bitmap(inputStream);
        int width = img.Width * height / img.Height;
        System.Drawing.Image result = new Bitmap(width, height);
        using (Graphics g = Graphics.FromImage(result))
        {
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
            g.DrawImage(img, 0, 0, width, height);
        }
        result.CompressImage(savePath, ic);
    }

    public static void ResizeImageByHeight(this System.Drawing.Image img, int height, string savePath, ImageComperssion ic = ImageComperssion.Normal)
    {
        int width = img.Width * height / img.Height;
        System.Drawing.Image result = new Bitmap(width, height);
        using (Graphics g = Graphics.FromImage(result))
        {
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
            g.DrawImage(img, 0, 0, width, height);
        }
        result.CompressImage(savePath, ic);
    }

    public static void CompressImage(this System.Drawing.Image img, string path, ImageComperssion ic)
    {
        System.Drawing.Imaging.EncoderParameter qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, Convert.ToInt32(ic));
        ImageFormat format = img.RawFormat;
        ImageCodecInfo codec = ImageCodecInfo.GetImageDecoders().FirstOrDefault(c => c.FormatID == format.Guid);
        string mimeType = codec == null ? "image/jpeg" : codec.MimeType;
        ImageCodecInfo jpegCodec = null;
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
        for (int i = 0; i < codecs.Length; i++)
        {
            if (codecs[i].MimeType == mimeType)
            {
                jpegCodec = codecs[i];
                break;
            }
        }
        EncoderParameters encoderParams = new EncoderParameters(1);
        encoderParams.Param[0] = qualityParam;
        img.Save(path, jpegCodec, encoderParams);
    }

    public static Bitmap MergeTwoImages(Image firstImage, Image secondImage)
    {
        if (firstImage == null)
        {
            throw new ArgumentNullException("firstImage");
        }

        if (secondImage == null)
        {
            throw new ArgumentNullException("secondImage");
        }

        int outputImageWidth = firstImage.Width > secondImage.Width ? firstImage.Width : secondImage.Width;

        int outputImageHeight = firstImage.Height + secondImage.Height + 1;

        Bitmap outputImage = new Bitmap(outputImageWidth, outputImageHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

        using (Graphics graphics = Graphics.FromImage(outputImage))
        {
            graphics.DrawImage(firstImage, new Rectangle(new Point(), firstImage.Size),
                new Rectangle(new Point(), firstImage.Size), GraphicsUnit.Pixel);
            graphics.DrawImage(secondImage, new Rectangle(new Point(0, firstImage.Height + 1), secondImage.Size),
                new Rectangle(new Point(), secondImage.Size), GraphicsUnit.Pixel);
        }

        return outputImage;
    }


    public static string GetErrors(this ModelStateDictionary modelState)
    {
        return string.Join("<br />", (from item in modelState
                                      where item.Value.Errors.Any()
                                      select item.Value.Errors[0].ErrorMessage).ToList());
    }

    public static string ToLowerFirst(this string str)
    {
        return str.Substring(0, 1).ToLower() + str.Substring(1);
    }

    public static DateTime ToPersianDate(this DateTime dt)
    {
        PersianCalendar pc = new PersianCalendar();
        int year = pc.GetYear(dt);
        int month = pc.GetMonth(dt);
        int day = pc.GetDayOfMonth(dt);
        int hour = pc.GetHour(dt);
        int min = pc.GetMinute(dt);

        return new DateTime(year, month, day, hour, min, 0);
    }

    public static DateTime ToMiladiDate(this DateTime dt)
    {
        PersianCalendar pc = new PersianCalendar();
        return pc.ToDateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0, 0);

    }

    public static string ToPrice(this object dec)
    {
        if (dec == null)
        {
            return "0";
        }
        string Src = dec.ToString();
        Src = Src.Replace(".0000", "");
        if (!Src.Contains("."))
        {
            Src = Src + ".00";
        }
        string[] price = Src.Split('.');
        if (price[1].Length >= 2)
        {
            price[1] = price[1].Substring(0, 2);
            price[1] = price[1].Replace("00", "");
        }

        string Temp = null;
        int i = 0;
        if ((price[0].Length % 3) >= 1)
        {
            Temp = price[0].Substring(0, (price[0].Length % 3));
            for (i = 0; i <= (price[0].Length / 3) - 1; i++)
            {
                Temp += "," + price[0].Substring((price[0].Length % 3) + (i * 3), 3);
            }
        }
        else
        {
            for (i = 0; i <= (price[0].Length / 3) - 1; i++)
            {
                Temp += price[0].Substring((price[0].Length % 3) + (i * 3), 3) + ",";
            }
            Temp = Temp.Substring(0, Temp.Length - 1);
            // Temp = price(0)
            //If price(1).Length > 0 Then
            //    Return price(0) + "." + price(1)
            //End If
        }
        if (price[1].Length > 0)
        {
            return Temp + "." + price[1];
        }
        else
        {
            return Temp;
        }
    }

    public static string ToColor(this string colorName)
    {
        string result = "";
        switch (colorName)
        {
            case "green":
                result = "سبز";
                break;
            case "white":
                result = "سفید";
                break;
            case "red":
                result = "قرمز";
                break;
            case "blue":
                result = "آبی";
                break;
            case "gray":
                result = "خاکستری";
                break;
            case "yellow":
                result = "زرد";
                break;
            case "silver":
                result = "نقره ای";
                break;
            case "black":
                result = "مشکی";
                break;
            case "pink":
                result = "صورتی";
                break;
            case "gold":
                result = "طلایی";
                break;
            case "brown":
                result = "قهوه ای";
                break;
            case "yellowgreen":
                result = "سبز فسفری";
                break;
            case "indianred":
                result = "مسی";
                break;
            case "orange":
                result = "نارنجی";
                break;
            case "purple":
                result = "بنفش";
                break;
            case "darkblue":
                result = "آبی تیره";
                break;
            case "turquoise":
                result = "سبز آبی";
                break;
        }
        return result;
    }

    public static string Encrypt(this string str)
    {
        byte[] encData_byte = new byte[str.Length];
        encData_byte = System.Text.Encoding.UTF8.GetBytes(str);
        return Convert.ToBase64String(encData_byte);
    }

    public static string Decrypt(this string str)
    {
        System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
        System.Text.Decoder utf8Decode = encoder.GetDecoder();
        byte[] todecode_byte = Convert.FromBase64String(str);
        int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        char[] decoded_char = new char[charCount];
        utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
        return new string(decoded_char);
    }

    public static string UrlEncode(this string str)
    {
        return HttpUtility.UrlEncode(str);
    }

    public static string UrlDecode(this string str)
    {
        return HttpUtility.UrlDecode(str);
    }

    public static bool IsUrl(this string str)
    {
        return Regex.IsMatch(str, @"http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?");
        //return Regex.IsMatch(str, @"http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&amp;=]*)?");
    }

    public static bool IsMobile(this string str)
    {
        return Regex.IsMatch(str, @"^(((\+|00)98)|0)?9[123]\d{8}$");
    }

    public static bool IsTimeSpan12(this string str)
    {
        return Regex.IsMatch(str, @"^(1[012]|[1-9]):([0-5]?[0-9]) (AM|am|PM|pm)$");
    }

    public static bool IsTimeSpan12P(this string str)
    {
        return Regex.IsMatch(str, @"^(1[012]|[1-9]):([0-5]?[0-9]) (ق ظ|ق.ظ|ب ظ|ب.ظ)$");
    }

    public static bool IsTimeSpan24hhm(this string str)
    {
        return Regex.IsMatch(str, @"^([01][0-9]|2[0-3]):([0-5]?[0-9])$");
    }

    public static bool IsTimeSpan24hm(this string str)
    {
        return Regex.IsMatch(str, @"^(2[0-3]|[01]?\d):([0-5]?[0-9])$");
    }

    public static bool IsPersianDateTime(this string str)
    {
        return Regex.IsMatch(str, @"^(13\d{2}|[1-9]\d)/(1[012]|0?[1-9])/([12]\d|3[01]|0?[1-9]) ([01][0-9]|2[0-3]):([0-5]?[0-9])$");
    }

    public static bool IsTime(this string str)
    {
        return Regex.IsMatch(str, @"^([01][0-9]|2[0-3]):([0-5]?[0-9])$");
    }

    public static bool IsPersianDate(this string str)
    {
        return Regex.IsMatch(str, @"^(13\d{2}|[1-9]\d)/(1[012]|0?[1-9])/([12]\d|3[01]|0?[1-9])$");
    }

    public static string ToShamsi(this DateTime Mdate)
    {
        PersianCalendar pc = new PersianCalendar();
        string Result = pc.GetYear(Mdate).ToString();
        string Month = Convert.ToString(pc.GetMonth(Mdate));
        string day = Convert.ToString(pc.GetDayOfMonth(Mdate));
        if (Month.Length == 1)
            Month = "0" + Month;
        if (day.Length == 1)
            day = "0" + day;
        Result += "/" + Month + "/" + day;
        return Result;
    }

    public static DateTime ToMiladi(this string str)
    {
        DateTime dt = new DateTime();
        string st = str;
        string[] words = st.Split('/');
        string Result = string.Empty;
        string Year;
        string Month;
        string Day;
        Year = words[0];
        Month = words[1];
        Day = words[2];
        if (int.Parse(Month) > 12 || int.Parse(Day) > 31)
        {
            MessageBox.Show("قالب تاریخ نادرست است", MessageType.Warning);
            return dt;
        }
        else
        {
            PersianCalendar pc = new PersianCalendar();
            dt = new DateTime(int.Parse(Year), int.Parse(Month), int.Parse(Day), pc);
            return dt;
        }
    }

    public static string ToStringMiladiDate(this DateTime dt)
    {
        string res = string.Empty;

        switch (dt.Month)
        {
            case 1:
                res = "Ene";
                break;
            case 2:
                res = "Feb";
                break;
            case 3:
                res = "Mar";
                break;
            case 4:
                res = "Abr";
                break;
            case 5:
                res = "May";
                break;
            case 6:
                res = "Jun";
                break;
            case 7:
                res = "Jul";
                break;
            case 8:
                res = "Ago";
                break;
            case 9:
                res = "Sep";
                break;
            case 10:
                res = "Oct";
                break;
            case 11:
                res = "Nov";
                break;
            case 12:
                res = "Dic";
                break;

        }

        return (string.Format("{0} {1}", res, dt.Day));
    }

    public static string ToStringShamsiDate(this DateTime dt)
    {
        System.Globalization.PersianCalendar PC = new System.Globalization.PersianCalendar();
        int intYear = PC.GetYear(dt);
        int intMonth = PC.GetMonth(dt);
        int intDayOfMonth = PC.GetDayOfMonth(dt);
        DayOfWeek enDayOfWeek = PC.GetDayOfWeek(dt);
        string strMonthName = "";
        string strDayName = "";
        switch (intMonth)
        {
            case 1:
                strMonthName = "فروردین";
                break;
            case 2:
                strMonthName = "اردیبهشت";
                break;
            case 3:
                strMonthName = "خرداد";
                break;
            case 4:
                strMonthName = "تیر";
                break;
            case 5:
                strMonthName = "مرداد";
                break;
            case 6:
                strMonthName = "شهریور";
                break;
            case 7:
                strMonthName = "مهر";
                break;
            case 8:
                strMonthName = "آبان";
                break;
            case 9:
                strMonthName = "آذر";
                break;
            case 10:
                strMonthName = "دی";
                break;
            case 11:
                strMonthName = "بهمن";
                break;
            case 12:
                strMonthName = "اسفند";
                break;
            default:
                strMonthName = "";
                break;
        }

        //switch (enDayOfWeek)
        //{
        //    case DayOfWeek.Friday:
        //        strDayName = "جمعه";
        //        break;
        //    case DayOfWeek.Monday:
        //        strDayName = "دوشنبه";
        //        break;
        //    case DayOfWeek.Saturday:
        //        strDayName = "شنبه";
        //        break;
        //    case DayOfWeek.Sunday:
        //        strDayName = "یکشنبه";
        //        break;
        //    case DayOfWeek.Thursday:
        //        strDayName = "پنجشنبه";
        //        break;
        //    case DayOfWeek.Tuesday:
        //        strDayName = "سه شنبه";
        //        break;
        //    case DayOfWeek.Wednesday:
        //        strDayName = "چهارشنبه";
        //        break;
        //    default:
        //        strDayName = "";
        //        break;
        //}

        return (string.Format("{0} {1} {2} {3}", strDayName, intDayOfMonth, strMonthName, intYear));
    }

    public static string ToShortStringShamsiDate(this DateTime dt)
    {
        System.Globalization.PersianCalendar PC = new System.Globalization.PersianCalendar();
        int intYear = PC.GetYear(dt);
        int intMonth = PC.GetMonth(dt);
        int intDayOfMonth = PC.GetDayOfMonth(dt);
        DayOfWeek enDayOfWeek = PC.GetDayOfWeek(dt);
        string strMonthName = "";
        string strDayName = "";
        switch (intMonth)
        {
            case 1:
                strMonthName = "فروردین";
                break;
            case 2:
                strMonthName = "اردیبهشت";
                break;
            case 3:
                strMonthName = "خرداد";
                break;
            case 4:
                strMonthName = "تیر";
                break;
            case 5:
                strMonthName = "مرداد";
                break;
            case 6:
                strMonthName = "شهریور";
                break;
            case 7:
                strMonthName = "مهر";
                break;
            case 8:
                strMonthName = "آبان";
                break;
            case 9:
                strMonthName = "آذر";
                break;
            case 10:
                strMonthName = "دی";
                break;
            case 11:
                strMonthName = "بهمن";
                break;
            case 12:
                strMonthName = "اسفند";
                break;
            default:
                strMonthName = "";
                break;
        }

        //switch (enDayOfWeek)
        //{
        //    case DayOfWeek.Friday:
        //        strDayName = "جمعه";
        //        break;
        //    case DayOfWeek.Monday:
        //        strDayName = "دوشنبه";
        //        break;
        //    case DayOfWeek.Saturday:
        //        strDayName = "شنبه";
        //        break;
        //    case DayOfWeek.Sunday:
        //        strDayName = "یکشنبه";
        //        break;
        //    case DayOfWeek.Thursday:
        //        strDayName = "پنجشنبه";
        //        break;
        //    case DayOfWeek.Tuesday:
        //        strDayName = "سه شنبه";
        //        break;
        //    case DayOfWeek.Wednesday:
        //        strDayName = "چهارشنبه";
        //        break;
        //    default:
        //        strDayName = "";
        //        break;
        //}

        return (string.Format("{0} {1}", intDayOfMonth, strMonthName));
    }

    public static string ToPersianMonth(this int Month)
    {
        string strMonthName = "";

        switch (Month)
        {
            case 1:
                strMonthName = "فروردین";
                break;
            case 2:
                strMonthName = "اردیبهشت";
                break;
            case 3:
                strMonthName = "خرداد";
                break;
            case 4:
                strMonthName = "تیر";
                break;
            case 5:
                strMonthName = "مرداد";
                break;
            case 6:
                strMonthName = "شهریور";
                break;
            case 7:
                strMonthName = "مهر";
                break;
            case 8:
                strMonthName = "آبان";
                break;
            case 9:
                strMonthName = "آذر";
                break;
            case 10:
                strMonthName = "دی";
                break;
            case 11:
                strMonthName = "بهمن";
                break;
            case 12:
                strMonthName = "اسفند";
                break;
            default:
                strMonthName = "";
                break;
        }

        return (strMonthName);
    }

    public static string ToText(this int digit)
    {
        string txt = digit.ToString();
        int length = txt.Length;

        string[] a1 = new string[10] { "-", "یک", "دو", "سه", "چهار", "پنح", "شش", "هفت", "هشت", "نه" };
        string[] a2 = new string[10] { "ده", "یازده", "دوازده", "سیزده", "چهارده", "پانزده", "شانزده", "هفده", "هجده", "نوزده" };
        string[] a3 = new string[10] { "-", "ده", "بیست", "سی", "چهل", "پنجاه", "شصت", "هفتاد", "هشتاد", "نود" };
        string[] a4 = new string[10] { "-", "یک صد", "دویست", "سیصد", "چهارصد", "پانصد", "ششصد", "هفصد", "هشصد", "نهصد" };

        string result = "";
        bool isDahegan = false;

        for (int i = 0; i < length; i++)
        {
            string character = txt[i].ToString();
            switch (length - i)
            {
                case 7://میلیون
                    if (character != "0")
                    {
                        result += a1[Convert.ToInt32(character)] + " میلیون و ";
                    }
                    else
                    {
                        result = result.TrimEnd('و', ' ');
                    }
                    break;
                case 6://صدهزار
                    if (character != "0")
                    {
                        result += a4[Convert.ToInt32(character)] + " و ";
                    }
                    else
                    {
                        result = result.TrimEnd('و', ' ');
                    }
                    break;
                case 5://ده هزار
                    if (character == "1")
                    {
                        isDahegan = true;
                    }
                    else if (character != "0")
                    {
                        result += a3[Convert.ToInt32(character)] + " و ";
                    }
                    break;
                case 4://هزار
                    if (isDahegan == true)
                    {
                        result += a2[Convert.ToInt32(character)] + " هزار و ";
                        isDahegan = false;
                    }
                    else
                    {
                        if (character != "0")
                        {
                            result += a1[Convert.ToInt32(character)] + " هزار و ";
                        }
                        else
                        {
                            result = result.TrimEnd('و', ' ');
                        }
                    }
                    break;
                case 3://صد
                    if (character != "0")
                    {
                        result += a4[Convert.ToInt32(character)] + " و ";
                    }
                    break;
                case 2://ده
                    if (character == "1")
                    {
                        isDahegan = true;
                    }
                    else if (character != "0")
                    {
                        result += a3[Convert.ToInt32(character)] + " و ";
                    }
                    break;
                case 1://یک
                    if (isDahegan == true)
                    {
                        result += a2[Convert.ToInt32(character)];
                        isDahegan = false;
                    }
                    else
                    {
                        if (character != "0") result += a1[Convert.ToInt32(character)];
                        else result = result.TrimEnd('و', ' ');
                    }
                    break;
            }
        }
        return result;
    }

    public static List<string> GetControllerNames()
    {
        List<string> controllerNames = new List<string>();
        GetSubClasses<Controller>().ForEach(
            type => controllerNames.Add(type.Name));
        return controllerNames;
    }

    private static List<Type> GetSubClasses<T>()
    {
        return Assembly.GetCallingAssembly().GetTypes().Where(
            type => type.IsSubclassOf(typeof(T))).ToList();
    }

    public static string GetIPAddress(this HttpRequestBase request)
    {
        string ip;
        try
        {
            ip = request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (!string.IsNullOrEmpty(ip))
            {
                if (ip.IndexOf(",") > 0)
                {
                    string[] ipRange = ip.Split(',');
                    int le = ipRange.Length - 1;
                    ip = ipRange[le];
                }
            }
            else
            {
                ip = request.UserHostAddress;
            }
        }
        catch { ip = null; }

        return ip;
    }

    public static Boolean ToBoolean(this object Value)
    {
        return Convert.ToBoolean(Value);
    }

    public static int ToInt32(this string strValue)
    {
        return Convert.ToInt32(strValue);
    }

    public static int ToInt32(this object Value)
    {
        return Convert.ToInt32(Value);
    }

    public static long ToInt64(this string strValue)
    {
        return Convert.ToInt64(strValue);
    }

    public static long ToInt64(this object Value)
    {
        return Convert.ToInt64(Value);
    }

    public static int GetWeekPosition(this DayOfWeek value)
    {
        switch (value)
        {
            case DayOfWeek.Saturday:
                return 0;
            case DayOfWeek.Sunday:
                return 1;
            case DayOfWeek.Monday:
                return 2;
            case DayOfWeek.Tuesday:
                return 3;
            case DayOfWeek.Wednesday:
                return 4;
            case DayOfWeek.Thursday:
                return 5;
            case DayOfWeek.Friday:
                return 6;
            default:
                return 0;
        }
    }

    public static string ToPlainText(this string html)
    {
        const string tagWhiteSpace = @"(>|$)(\W|\n|\r)+<";
        const string stripFormatting = @"<[^>]*(>|$)";
        const string lineBreak = @"<(br|BR)\s{0,1}\/{0,1}>";
        var lineBreakRegex = new Regex(lineBreak, RegexOptions.Multiline);
        var stripFormattingRegex = new Regex(stripFormatting, RegexOptions.Multiline);
        var tagWhiteSpaceRegex = new Regex(tagWhiteSpace, RegexOptions.Multiline);

        var text = html;
        text = System.Net.WebUtility.HtmlDecode(text);
        text = tagWhiteSpaceRegex.Replace(text, "><");
        text = lineBreakRegex.Replace(text, Environment.NewLine);
        text = stripFormattingRegex.Replace(text, string.Empty);

        return text;
    }

    public static string ToRound(this decimal value)
    {
        var str = value.ToString();
        string[] text = str.Split('.');
        if (text[1].ToInt32() > 0)
        {
            return str;
        }
        else
        {
            return value.ToInt32().ToString();
        }
    }

    public static Captcha Captcha(this string value)
    {
        Random r = new Random();

        int first = r.Next(0, 9);
        int second = r.Next(0, 9);

        string text = first.ToString() + "+" + second.ToString() + " = ";

        Bitmap bitmap = new Bitmap(1, 1);
        Font font = new Font("Arial", 38, FontStyle.Strikeout, GraphicsUnit.Pixel);
        Graphics graphics = Graphics.FromImage(bitmap);
        int width = (int)graphics.MeasureString(text, font).Width;
        int height = (int)graphics.MeasureString(text, font).Height;
        bitmap = new Bitmap(bitmap, new Size(width, height));
        graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.White);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        graphics.DrawString(text, font, new SolidBrush(Color.FromArgb(179, 56, 56)), 0, 0);
        graphics.Flush();
        graphics.Dispose();

        for (int x = 0; x < bitmap.Height; ++x)
            bitmap.SetPixel(x, x, Color.FromArgb(179, 56, 56));

        for (int x = 0; x < bitmap.Height; ++x)
            bitmap.SetPixel(x, 10, Color.FromArgb(179, 56, 56));

        for (int x = 0; x < bitmap.Height; ++x)
            bitmap.SetPixel(35, x, Color.FromArgb(179, 56, 56));

        for (int x = 0; x < bitmap.Height; ++x)
            bitmap.SetPixel(15, x, Color.FromArgb(179, 56, 56));

        using (MemoryStream ms = new MemoryStream())
        {
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            byte[] byteImage = ms.ToArray();

            Convert.ToBase64String(byteImage);

            string CaptchaImage = "data:image/jpg;base64," + Convert.ToBase64String(byteImage);

            return new Sarookwear.Models.ViewModels.Captcha { Value = (first + second), CaptchaValue = CaptchaImage };
        }
    }

    public static string ToPersianText(this string value)
    {
        return value.Replace("ك", "ک").Replace("ي", "ی").Replace("ﯼ", "ی").Replace("ى", "ی").Replace("ة", "ه").ToLower();
    }

    public static string NameToAlias(this string value)
    {
        return value.Replace(" ", "-").ToLower();
    }
    public static string AliasToName(this string value)
    {
        return value.Replace("-", " ").ToLower();
    }

    public static string CheckModelStateValidation(this ModelStateDictionary model)
    {
        return string.Join(";", model.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
    }

    public static string CheckDateTime(this DateTime dt)
    {
        DateTime now = DateTime.Now;

        var dateDiff = now.Subtract(dt);

        if (dateDiff.Days == 0 && dateDiff.Hours == 0)
        {
            return "دقایقی پیش";
        }
        if (dateDiff.Days == 0 && dateDiff.Hours > 0)
        {
            return "چند ساعت قبل";
        }

        int week = (int)(dateDiff.TotalDays / 7);
        int month = (int)dateDiff.TotalDays / 30;
        int year = (int)dateDiff.TotalDays / 365;

        if (dateDiff.Days > 0 && week < 2)
        {
            return dateDiff.Days + " روز قبل";
        }
        if (month <= 0)
        {
            return week + " هفته قبل";
        }
        else if (month >= 0 && year == 0)
        {
            return month + " ماه قبل";
        }
        else
        {
            return year + "سال قبل";
        }

        return "";
    }

   

}

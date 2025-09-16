using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;

namespace Sarookwear.Areas.Captcha
{
    public class CaptchaService : ICaptchaService
    {
        public CaptchaService()
        {

        }

        private int GenerateRandomNo()
        {
            int _min = 10000;
            int _max = 99999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }

        public (string, int) GenerateCaptcha()
        {
            var number = GenerateRandomNo();
            string text = number.ToString();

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

            string captchaImage = "";
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] byteImage = ms.ToArray();

                Convert.ToBase64String(byteImage);
                captchaImage = "data:image/jpg;base64," + Convert.ToBase64String(byteImage);

            }

            return (captchaImage, number);
        }
    }
}

using System.Collections.Generic;
using System.Web.Mvc;

namespace Sarookwear.Areas.Captcha.Controllers
{
    public class CaptchaController : Controller
    {
        private readonly ICaptchaService captchaService;

        public CaptchaController()
        {
            this.captchaService = new CaptchaService();
        }


        public ActionResult Index()
        {
            (string result, int number) = captchaService.GenerateCaptcha();

            var captchas = GetCaptchas();
            Session[$"CaptchaResult_{captchas.Count + 1}"] = number;

            if (Request.IsAjaxRequest()) return Json(result);
            else return Content(result);
        }

        private List<string> GetCaptchas()
        {
            var captchas = new List<string>();

            foreach (string key in Session.Keys)
            {
                if (key.StartsWith("CaptchaResult_"))
                {
                    captchas.Add(Session[key].ToString());
                }
            }

            return captchas;
        }
    }
}
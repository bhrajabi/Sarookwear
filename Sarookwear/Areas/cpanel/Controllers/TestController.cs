using Microsoft.AspNet.Identity;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Areas.Mobile.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class TestController : BaseController
    {
        private readonly ISmsService smsService;
        public TestController()
        {
            smsService = new SmsService();
        }
        public ActionResult SendSMS(string key)
        {
            if (key != "Aa@123") return Content("Access Denied!");

            smsService.ConfirmOrder("09359656582", "123456");

            return Content("OK!");
        }
    }
}
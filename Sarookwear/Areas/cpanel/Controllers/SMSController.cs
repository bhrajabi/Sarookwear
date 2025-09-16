using Sarookwear.Helper.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class SMSController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "SMS.Index")]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult sendToUser(string Message, string UserId)
        {
            if (send(UserId, Message))
                return Json(new AlertData
                {
                    Script = Alert.Show("ارسال موفق", "ارسال با موفقیت انجام شد", AlertMessageType.success).Script,
                });
            else
                return Json(new AlertData
                {
                    Script = Alert.Show("ارسال ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                });
        }
        [HttpPost]
        public ActionResult sendToAll(string Message, int userType)
        {
            var users = db.Users.Where(c => c.UserName.Length == 11 && c.Mobile != null).Select(c => c.Mobile).ToList().ToArray();
            if (new Sarookwear.Helpers.SMS().Send(Message, users))
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ارسال موفق", "ارسال با موفقیت انجام شد.تعداد ارسال شده:" + users.Count(), AlertMessageType.success).Script,
                });
            }
            else
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ارسال ناموفق", "خطا در ارسال", AlertMessageType.error).Script,
                });
            }

        }
        [HttpPost]
        public ActionResult sendToPhone(string Message, string Mobile)
        {
            var result = new Sarookwear.Helpers.SMS().Send(Message, new[] { Mobile });

            if (result)
                return Json(new AlertData
                {
                    Script = Alert.Show("ارسال موفق", "ارسال با موفقیت انجام شد", AlertMessageType.success).Script,
                });
            else
                return Json(new AlertData
                {
                    Script = Alert.Show("ارسال ناموفق",result.ToString(), AlertMessageType.error).Script,
                });
        }

        public bool send(string userId, string msg)
        {
            var user = db.Users.Find(userId);
            return new Sarookwear.Helpers.SMS().Send(msg, new[] { user.Mobile });
        }
    }
}
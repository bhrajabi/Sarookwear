using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Areas.Mobile.Services;
using Sarookwear.Helpers.Filters;
using Sarookwear.Models.DBModels;
using Sarookwear.ViewModels;
using SmsIrRestful;
using System;
using System.Collections.Generic;
using System.Data.Entity.SqlServer.Utilities;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.shop.Controllers
{
    public class AccountController : Controller
    {
        private readonly ISmsService smsService;
        private readonly IUserService userService;

        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        public ApplicationDbContext db;
        public AccountController()
        {
            db = new ApplicationDbContext();
            smsService = new SmsService();
            userService = new UserService();
        }

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;

        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }


        [HttpPost]
        public async Task<ActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await SignInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, shouldLockout: false);

                    switch (result)
                    {
                        case SignInStatus.Success:
                            var user = await UserManager.FindByNameAsync(model.UserName);

                            SetUserIdCookie(user);

                            if (Request.IsAjaxRequest())
                            {
                                return Json(new AlertData
                                {
                                    Success = true,
                                    Script = ToastMessage.Show("ورود موفق", "خوش آمدید", AlertMessageType.success).Script,
                                    ReturnUrl = model.ReturnUrl
                                });
                            }
                            return RedirectToLocal(model.ReturnUrl);

                        case SignInStatus.LockedOut:
                            return View("Lockout");
                        case SignInStatus.RequiresVerification:
                            return RedirectToAction("SendCode", new { ReturnUrl = model.ReturnUrl, RememberMe = model.RememberMe });
                        case SignInStatus.Failure:
                        default:
                            if (Request.IsAjaxRequest())
                            {
                                return Json(new AlertData
                                {
                                    Script = ToastMessage.Show("ورود ناموفق", "اطلاعات ورودی را بررسی نمایید", AlertMessageType.error).Script,
                                });
                            }
                            break;
                    }
                }
                catch (Exception ex)
                {

                }
            }
            return PartialView("_Login");
        }

        private void SetUserIdCookie(ApplicationUser user)
        {
            if (!string.IsNullOrEmpty(user.FirstName) && !string.IsNullOrEmpty(user.LastName))
                Response.Cookies["_UserId"].Value = user.FirstName + " " + user.LastName;
            else
                Response.Cookies["_UserId"].Value = user.UserName;


            Response.Cookies["_UserId"].Expires = DateTime.Now.AddMonths(1);
        }

        public ActionResult register()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public ActionResult register(string Phone)
        {
            if (!string.IsNullOrEmpty(Phone))
            {
                var Code = Common.GenerateVerificationCode(5);
                var Key = Common.GenerateTimeStampKey(Phone + "-" + Code, 2);

                smsService.SendOTP(Phone, Code);

                return Json(new AlertData
                {
                    Success = true,
                    Key = Key,
                    PhoneNumber = Phone
                });
            }

            return Json(false);

        }

        public int GenerateRandomNo()
        {
            int _min = 100000;
            int _max = 999999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }

        public ActionResult VerifyPhone()
        {
            ViewBag.Phone = Session["Phone"];
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> ActiveAccount(string code, string key, string phoneNumber)
        {
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(phoneNumber))
            {
                return RedirectToAction("VerifyPhone");
            }

            if (!IsValidKey(phoneNumber + "-" + code, key))
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("ثبت نام ناموفق", "کد وارد شده نادرست میباشد", AlertMessageType.error).Script,
                });
            }

            var user = userService.GetUser(phoneNumber);

            if (user != null) await userService.Login(user, SignInManager, phoneNumber);
            else await userService.Register(UserManager, SignInManager, phoneNumber);

            return Json(new AlertData
            {
                Success = true,
            });
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "main");
        }

        [Authorize]
        public ActionResult EditProfile()
        {
            var model = db.Users.Find(User.Identity.GetUserId());

            if (model.BirthDate != null)
            {
                DateTime dt = Convert.ToDateTime(model.BirthDate);
                var pc = new PersianCalendar();

                ViewBag.Day = pc.GetDayOfMonth(dt);
                ViewBag.Month = pc.GetMonth(dt);
                ViewBag.Year = pc.GetYear(dt);
            }


            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditProfile(ApplicationUser model)
        {

            if (ModelState.IsValid)
            {
                string filename = string.Empty;

                var user = await UserManager.FindByIdAsync(model.Id);

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.IdNumber = model.IdNumber;
                user.CardNumber = model.CardNumber;
                user.PostalCode = model.PostalCode;
                user.Address = model.Address;
                user.BirthDate = model.BirthDate;
                user.Mobile = model.Mobile;
                user.Proviance = model.Proviance;
                user.City = model.City;

                var result = await UserManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    return Json(new AlertData
                    {
                        Success = true,
                        Script = ToastMessage.Show("ثبت موفق", "پروفایل شما با موفقیت بروزرسانی شد", AlertMessageType.success).Script
                    });
                }
                else
                {
                    return Json(new AlertData
                    {
                        Success = false,
                        Script = ToastMessage.Show("ثبت ناموفق", "برزو رسانی با خطا مواجه شده است", AlertMessageType.error).Script
                    });
                }
            }
            else
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("ثبت ناموفق", "مقایر وارد شده را بررسی نمایید", AlertMessageType.error).Script
                });
            }
        }

        [HttpPost]
        public ActionResult viewOrder(int id)
        {
            var userId = User.Identity.GetUserId();
            var findOrder = db.Orders.SingleOrDefault(c => c.Id == id && c.UserId == userId);
            return Json(new AlertData
            {
                Success = true,
                Html = this.RenderPartialToString("_UserOrdersInfo", findOrder)
            }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult trackOrder(long id)
        {
            var userId = User.Identity.GetUserId();
            var findOrder = db.Orders.Where(c => c.RefID == id && c.UserId == userId);
            return Json(new AlertData
            {
                Success = true,
                Html = this.RenderPartialToString("_UserOrders", findOrder)
            }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult forget()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> forget(string mobile)
        {
            var find = await UserManager.FindByNameAsync(mobile);
            if (find == null)
            {
                return Json(new AlertData
                {
                    Script = ToastMessage.Show("توجه", "شماره موبایل وارد شده در سیستم یافت نشد", AlertMessageType.error).Script,
                    Success = false
                });
            }
            else
            {
                string key = Guid.NewGuid().ToString();

                var result = new AlertData
                {
                    Success = true,
                    Script = ToastMessage.Show("ارسال موفق", "شما به صفحه تغییر رمز عبور منتقل میشوید", AlertMessageType.success).Script,
                    ReturnUrl = $"/shop/account/reset?key={key}&uid={find.Id}"
                };
                return Json(result);
            }
        }

        public async Task<ActionResult> reset(string key, string uid)
        {
            if (string.IsNullOrEmpty(uid))
            {
                NotFound();
            }

            var user = await UserManager.FindByIdAsync(uid);
            if (user == null)
            {
                NotFound();
            }
            var Code = GenerateRandomNo();

            ViewBag.Success = false;

            if (new Sarookwear.Helpers.SMS().SendWithTemplate(new[] { user.Mobile }, new[] { new UltraFastParameters { Parameter = "VerificationCode", ParameterValue = Code.ToString() } }, 60461))
            {
                ViewBag.Success = true;
                Session.Add("Code", Code);
                ViewBag.Id = uid;
                ViewBag.Key = key;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> reset(Models.ViewModels.ResetPassword model)
        {
            if (!model.Code.Equals(Session["Code"].ToString()))
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("خطا", "کد اعتبار سنجی نادرست میباشد", AlertMessageType.error).Script,
                });

            }
            var check = ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage);

            StringBuilder err = new StringBuilder();
            foreach (var item in check)
                err.Append(item);

            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByIdAsync(model.UserId);

                if (user == null)
                {
                    return Json(new AlertData
                    {
                        Script = ToastMessage.Show("توجه", "اعتبار سنجی انجام نشد.", AlertMessageType.error).Script,
                        Success = false
                    });
                }
                else

                {
                    var code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                    var result = await UserManager.ResetPasswordAsync(user.Id, code, model.Password);

                    try
                    {
                        if (result.Succeeded)
                        {
                            await SignInManager.PasswordSignInAsync(user.Mobile, model.Password, true, shouldLockout: false);

                            SetUserIdCookie(user);

                            return Json(new AlertData
                            {
                                Success = true,
                                Script = ToastMessage.Show("ثبت موفق", "بازیابی کلمه عبور با موفقیت انجام شد", AlertMessageType.success).Script,
                            });
                        }
                        return Json(new AlertData
                        {
                            Success = false,
                            Script = ToastMessage.Show("خطا", "بازیابی کلمه عبور با خطا مواجه شده است", AlertMessageType.error).Script,
                        });
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }

                }
            }
            else
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("خطا", err.ToString(), AlertMessageType.error).Script,
                });

        }

        [Authorize]
        public async Task<ActionResult> ChangePass()
        {
            var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());

            var Code = GenerateRandomNo();

            ViewBag.Success = false;

            if (new Sarookwear.Helpers.SMS().SendWithTemplate(new[] { user.Mobile }, new[] { new UltraFastParameters { Parameter = "VerificationCode", ParameterValue = Code.ToString() } }, 60461))
            {
                ViewBag.Success = true;
                Session.Add("Code", Code);
            }

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePass(Models.ViewModels.ChangePassword model)
        {
            if (!model.Code.Equals(Session["Code"].ToString()))
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = ToastMessage.Show("خطا", "کد اعتبار سنجی نادرست میباشد", AlertMessageType.error).Script,
                });

            }

            var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());

            if (user == null)
            {
                return Json(new AlertData
                {
                    Script = ToastMessage.Show("توجه", "خطای سیستمی رخ داده است", AlertMessageType.error).Script,
                    Success = false
                });
            }
            else
            {
                var validCredentials = SignInManager.UserManager.CheckPassword(user, model.CurrentPassword);

                if (validCredentials)
                {
                    user.PasswordHash = UserManager.PasswordHasher.HashPassword(model.Password);

                    var result = UserManager.Update(user);

                    if (result.Succeeded)
                    {
                        return Json(new AlertData
                        {
                            Success = true,
                            Script = ToastMessage.Show("ثبت موفق", "تغییر کلمه عبور با موفقیت انجام شد", AlertMessageType.success).Script,
                        });
                    }
                    else
                    {
                        return Json(new AlertData
                        {
                            Script = ToastMessage.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                        });
                    }
                }
                else
                {
                    return Json(new AlertData
                    {
                        Script = ToastMessage.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                    });
                }
            }

        }

        private bool IsValidKey(string data, string key)
        {
            return Common.IsValidTimeStampKey(data, key);
        }

        public ActionResult NotFound()
        {
            ViewBag.message = "خطای اعتبار سنجی رخ داده است";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return Redirect("/");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOffClub()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return Redirect("/club");
        }

        public ActionResult LogOffManager()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return Redirect("/account/login");
        }

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }
    }

}

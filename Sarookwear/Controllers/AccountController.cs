using Sarookwear.Models.DBModels;
using Sarookwear.ViewModels.Admin;
using MvcShop.Helpers.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Text;
using Sarookwear.Helpers.Filters;
using System.IO;
using System.Globalization;
using Sarookwear.ViewModels;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Owin.Security;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin;
using Sarookwear.App_Start;

namespace Sarookwear.Controllers
{

    public class AccountController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        public ApplicationDbContext db;
        public AccountController()
        {
            db = new ApplicationDbContext();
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

        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return PartialView("_Login");
        }
        public void resetCahche()
        {
            var mainIndex = Url.Action("Index", "SIMMain");
            Response.RemoveOutputCacheItem(mainIndex);
            var mainMainMenu = Url.Action("MainMenu", "SIMMain");
            Response.RemoveOutputCacheItem(mainMainMenu);
        }
        [HttpPost]
        public async Task<ActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await SignInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, shouldLockout: false);

                switch (result)
                {
                    case SignInStatus.Success:
                        var user = UserManager.FindByEmail(model.UserName);

                        Response.Cookies["_UserId"].Value = user.FirstName + " " + user.LastName;
                        Response.Cookies["_UserId"].Expires = DateTime.Now.AddMonths(1);

                        if (Request.IsAjaxRequest())
                        {
                            return Json(new AlertData
                            {
                                Success = true,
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
                        ModelState.AddModelError("", "ورود ناموفق!اطلاعات ورودی را بررسی نمایید.");
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new AlertData
                            {
                                Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                            });
                        }
                        return View(model);
                }

            }
            return PartialView("_Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {

            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);

            resetCahche();
            return Redirect("/");
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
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
            return View();
        }


        public ActionResult ActiveAccount(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return RedirectToAction("VerifyPhone");
            }

            if (Session["Code"] != null && Session["Code"].ToString() == code)
            {
                var user = new ApplicationUser();

                user.Email = Session["Phone"].ToString() + "@sarookwear.com";

                user.UserName = Session["Phone"].ToString() + "@sarookwear.com";

                user.PasswordHash = Session["Code"].ToString();

                user.Crd = DateTime.Now.Date;

                db.Users.Add(user);
                db.SaveChanges();

                new Sarookwear.Helpers.SMS().Send("اطلاعات حساب شما در ساروک\n نام کاربری:" + user.UserName, new[] { Session["Phone"].ToString() });

                return RedirectToAction("Index", "Home");
            }

            return View();
        }


        public ActionResult ConfirmAccount(string key)
        {
            //Guid g = new Guid(key);
            //var check = db.tblUsers.SingleOrDefault(c => c.ActivationLink == g);
            //if (check != null)
            //{
            //    string update = "update tblUsers set Status=1 where ActivationLink='" + g + "'";
            //    if (db.Database.ExecuteSqlCommand(update) > 0)
            //    {
            //        FormsAuthentication.SetAuthCookie(check.UserName, false);
            //        TempData["Name"] = check.Name;
            //        ViewBag.Result = true;
            //        ViewBag.Message = "کاربر گرامی حساب کاربری شما فعال گردید.هم اکنون میتوانید وارد حساب خود شوید";
            //    }
            //    else
            //    {
            //        ViewBag.Result = false;
            //        ViewBag.Message = "فعال سازی حساب شما با خطا مواجه شده است";
            //    }
            //}
            //else
            //{
            //    ViewBag.Result = false;
            //    ViewBag.Message = "فعال سازی حساب شما با خطا مواجه شده است";
            //}
            return View();
        }

        //public ActionResult UsersList()
        //{
        //    return View(db.tblUsers.AsNoTracking().AsEnumerable());
        //}


        [HttpGet]
        public ActionResult ForgetPass()
        {
            return View();
        }

        [Authorize]
        public ActionResult EditUser(string url)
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

            ViewBag.Url = url;

            return View(model);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditUser(ApplicationUser model, string url)
        {
            if (ModelState.IsValid)
            {
                string filename = string.Empty;

                var user = db.Users.Find(model.Id);

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.IdNumber = model.IdNumber;
                user.CardNumber = model.CardNumber;
                user.PostalCode = model.PostalCode;
                user.Address = model.Address;
                user.Mobile = model.Mobile;
                user.Proviance = model.Proviance;
                user.City = model.City;

                db.Entry(user).State = System.Data.Entity.EntityState.Modified;
                //var result = await UserManager.UpdateAsync(user);

                if (await db.SaveChangesAsync() > 0)
                {
                    return MessageBox.Show("اطلاعات با موفقیت ثبت شد", MessageType.Success, true);
                }
                else
                {
                    return MessageBox.Show("خطا در ثبت اطلاعات!", MessageType.Warning);
                }
            }
            else
            {
                return MessageBox.Show("مقادیر وارد شده اشتباه است", MessageType.Warning);
            }
        }

        //public ActionResult DeleteUser(int id)
        //{
        //    return View(db.tblUsers.Find(id));
        //}

        //[HttpPost]
        //public ActionResult DeleteUser(int id, tblUser model)
        //{
        //    db.tblUsers.Remove(db.tblUsers.Find(id));
        //    if (db.SaveChanges() > 0)
        //    {
        //        var entity = new ShowViewModels();
        //        entity.Users = db.tblUsers.AsNoTracking().AsEnumerable();
        //    }
        //    return RedirectToAction("UsersList");
        //}

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }


        public ActionResult SIMRegister()
        {
            return View();
        }
    }
}


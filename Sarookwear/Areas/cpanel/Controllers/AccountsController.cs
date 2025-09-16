using System;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;
using System.Threading;
using System.Data.Entity.Validation;
using System.Net;
using System.Collections.Generic;
using Sarookwear.App_Start;
using Sarookwear.Models.DBModels;
using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Models.ViewModels;
using Sarookwear.Helper.Filters;

namespace Sarookwear.Areas.cpanel.Controllers
{


    public class AccountsController : BaseController
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;
        public ApplicationDbContext db;
        public AccountsController()
        {
            db = new ApplicationDbContext();
        }
        public AccountsController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
            db = new ApplicationDbContext();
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


        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await SignInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, shouldLockout: false);
            switch (result)
            {
                case SignInStatus.Success:
                    var user = UserManager.FindByEmail(model.Email + "@sarookwear.com");

                    Response.Cookies["_UserId"].Value = user.FirstName + " " + user.LastName;
                    Response.Cookies["_UserId"].Expires = DateTime.Now.AddMonths(1);

                    Response.Cookies["UserId"].Value = user.Id;

                    if (Request.IsAjaxRequest())
                    {
                        return Json(new AlertData
                        {
                            Success = true
                        });
                    }
                    return RedirectToLocal("/cpanel");
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.RequiresVerification:
                    return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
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

        [HttpPost]
        public async Task<ActionResult> ReLogin(string UserName, string Password)
        {
            UserName += "@sarookwear.com";
            var result = await SignInManager.PasswordSignInAsync(UserName, Password, true, shouldLockout: false);
            switch (result)
            {
                case SignInStatus.Success:
                    //var user = UserManager.FindByEmail(UserName);
                    //var find = user.Companies.FirstOrDefault();

                    //Response.Cookies["CompanyId"].Value = find.Id.ToString();
                    //Response.Cookies["CompanyId"].Expires = DateTime.Now.AddDays(1);

                    //Response.Cookies["_UserId"].Value = user.FirstName + " " + user.LastName;
                    //Response.Cookies["_UserId"].Expires = DateTime.Now.AddMonths(1);
                    return Json(new AlertData
                    {
                        Success = true
                    });
                case SignInStatus.Failure:
                default:
                    ModelState.AddModelError("", "ورود ناموفق!اطلاعات ورودی را بررسی نمایید.");
                    return Json(new AlertData
                    {
                        Script = Alert.Show("ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                    });
            }
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null,
             int Order = 1, int OrderCodition = 1, int showButtons = 1, string Role = null, int CompanyId = -1, int consumerUnitID = -1, int workUnitID = -1)
        {

            var List = db.Users.AsNoTracking().Where(c => c.EmailConfirmed).AsEnumerable();


            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => (c.FirstName != null && c.FirstName.Contains(search_text)) || (c.LastName != null && c.LastName.Contains(search_text)) || c.Email.Contains(search_text)).ToList();
            }

            if (!string.IsNullOrEmpty(Role))
            {
                List = List.Where(c => c.Roles.FirstOrDefault(k => k.RoleId.Equals(Role)) != null).ToList();
            }


            int ListCount = List.Count();

            List = List.OrderByDescending(c => c.Crd).ToList();

            List = List.Skip((page - 1) * page_size).Take(page_size).ToList();


            var users = new PagingList
            {
                Entity = List,
                PagingItems = GetPageItems(ListCount, page_size, page)
            };

            ViewData["Start"] = users.PagingItems.Start;


            var roleStore = new RoleStore<IdentityRole>(db);
            ViewData["Roles"] = new SelectList(roleStore.Roles.AsNoTracking().ToList(), "Id", "Name");

            if (Request.IsAjaxRequest())
            {
                var result = new
                {
                    List = this.RenderPartialToString("_List", List),
                    Count = ListCount,
                    Paging = this.RenderPartialToString("_Paging", users.PagingItems),
                };

                return Json(result);
            }
            else
                return View(users);
        }
        [HttpGet]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.Create")]
        public ActionResult Create()
        {
            var roleStore = new RoleStore<IdentityRole>(db);
            ViewBag.Roles = roleStore.Roles.ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.Create")]
        public async Task<ActionResult> Create(AddUserViewModel model)
        {
            var roleStore = new RoleStore<IdentityRole>(db);
            string messages = ModelState.CheckModelStateValidation();
            string userName = model.Email;
            model.Email += "@sarookwear.com";

            if (ModelState.IsValid)
            {
                try
                {
                    var user = new ApplicationUser { UserName = userName, Email = model.Email, FirstName = model.FirstName, LastName = model.LastName, Crd = DateTime.Now, PhoneNumber = model.PhoneNumber };
                    var result = await UserManager.CreateAsync(user, model.Password);

                    //Add User Success
                    if (result.Succeeded)
                    {
                        //Get Roles
                        var roleManager = new RoleManager<IdentityRole>(roleStore);

                        //Find Role By Id
                        var role = roleManager.FindById(model.RoleId);

                        //Add User Role
                        UserManager.AddToRole(user.Id, role.Name);

                        var findUser = await db.Users.SingleOrDefaultAsync(c => c.Email == model.Email);

                        findUser.EmailConfirmed = true;

                        if (await db.SaveChangesAsync() > 0)
                        {
                            return Json(new AlertData
                            {
                                Script = Alert.Show("ثبت موفق", "ثبت با موفقیت انجام شد", AlertMessageType.success).Script,
                            });
                        }
                        else
                        {
                            return Json(new AlertData
                            {
                                Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                            });
                        }
                    }
                }
                catch (DbEntityValidationException e)
                {
                    foreach (var eve in e.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                                ve.PropertyName, ve.ErrorMessage);
                        }
                    }
                }

            }

            ViewBag.Roles = roleStore.Roles.ToList();

            return View();
        }

        public ActionResult NewAddress()
        {
            var number = Request.Form["number"].ToInt32();
            ViewData["row"] = number;
            return Json(this.RenderPartialToString("_UsersAddress"));
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.Edit")]
        [HttpGet]
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ApplicationUser user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            var model = new AddUserViewModel
            {
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                EmailConfirmed = user.EmailConfirmed,
                IsShopingUser = user.IsShopingUser
            };


            return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.Edit")]
        [HttpPost]
        public ActionResult Edit(AddUserViewModel model)
        {

            ApplicationUser user = db.Users.Find(model.Id);

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.EmailConfirmed = model.EmailConfirmed;
            user.IsShopingUser = model.IsShopingUser;

            var result = db.SaveChanges().ToBoolean();

            if (result)
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("عملیات موفق", "ویرایش با موفقیت انجام شد", AlertMessageType.success).Script,
                });
            }
            else
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("عملیات ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                });
            }
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.UserRoles")]
        [HttpGet]
        public ActionResult UserRoles(string Id)
        {
            var findUser = db.Users.Find(Id);

            if (findUser == null)
                return new HttpStatusCodeResult(HttpStatusCode.NotFound);

            UserRole model = new UserRole();

            var roleStore = new RoleStore<IdentityRole>(db);

            model.UserName = findUser.UserName;
            model.dbRoles = roleStore.Roles.ToList();
            model.UserRoles = findUser.Roles.ToList();

            return View(model);
        }

        [HttpPost]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.UserRoles")]
        public ActionResult UserRoles(UserRole model)
        {
            var findUser = db.Users.Find(model.UserName);

            if (findUser == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            findUser.Roles.Clear();

            foreach (var role in model.Roles)
                findUser.Roles.Add(new IdentityUserRole { RoleId = role, UserId = findUser.Id });

            if (db.SaveChanges().ToBoolean())
            {
                return Redirect("/cpanel/accounts");
            }

            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.ChangePassword")]
        [HttpGet]
        public ActionResult ChangePassword()
        {
            return View();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.ChangePassword")]
        [HttpPost]
        public ActionResult ChangePassword(Models.ViewModel.ChangePassword model)
        {
            if (ModelState.IsValid)
            {
                var user = UserManager.FindById(User.Identity.GetUserId());

                var validCredentials = SignInManager.UserManager.CheckPassword(user, model.Current);

                if (validCredentials)
                {
                    user.PasswordHash = UserManager.PasswordHasher.HashPassword(model.Password);

                    var result = UserManager.Update(user);

                    if (result.Succeeded)
                    {
                        return Json(new AlertData
                        {
                            Success = true,
                            Script = Alert.Show("ثبت موفق", "تغییر کلمه عبور با موفقیت انجام شد", AlertMessageType.success).Script,
                        });
                    }
                    else
                    {
                        return Json(new AlertData
                        {
                            Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                        });
                    }
                }

                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت ناموفق", "کلمه عبور فعلی نادرست است", AlertMessageType.error).Script,
                });
            }
            return Json(new AlertData
            {
                Script = Alert.Show("ثبت ناموفق", ModelState.GetErrors(), AlertMessageType.error).Script,
            });
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.ResetPassword")]
        [HttpPost]
        public ActionResult ResetPassword(string id)
        {
            if (UserManager.HasPassword(id))
            {
                UserManager.RemovePassword(id);
                var result = UserManager.AddPassword(id, "123456");

                if (result.Succeeded)
                {
                    return Json(new AlertData
                    {
                        Success = true,
                        Script = Alert.Show("ثبت موفق", "بازنشاندن کلمه عبور با موفقیت انجام شد", AlertMessageType.success).Script,
                    });
                }
                else
                {
                    return Json(new AlertData
                    {
                        Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                    });
                }
            }
            else
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                });
            }
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.Delete")]
        public async Task<ActionResult> Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ApplicationUser user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            db.Users.Remove(user);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> UpdateProfile(string tel, string email)
        {
            if (string.IsNullOrEmpty(tel) || string.IsNullOrEmpty(email))
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت ناموفق", "اطلاعات را کامل وارد نمایید", AlertMessageType.warning).Script,
                    Success = false
                });
            }
            var user = db.Users.Find(User.Identity.GetUserId());

            if (await db.SaveChangesAsync() > 0)
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت موفق", "ثبت با موفقیت انجام شد", AlertMessageType.success).Script,
                    Success = true
                });
            }
            else
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                });
            }
        }

        public ActionResult forgot()
        {
            return View();
        }

        //[HttpPost]
        //public ActionResult forgot(ForgotViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var finduser = db.Users.SingleOrDefaultAsync(c => c.UserName == model.UserName + "@qc.com");
        //        if (finduser == null)
        //        {
        //            return HttpNotFound();
        //        }
        //        else
        //        {
        //            new Mail().Send(model.Email, "رمز عبور QC", "رمز عبور شما:" +);
        //        }
        //        return Json(true);
        //    }

        //    return Json(true);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            Response.Cookies.Clear();

            return RedirectToAction("Login", "Accounts");
        }

        //public JsonResult getCustomerChart()
        //{
        //    var v = Request.Form["time"].ToString();

        //    Dictionary<string, int> list = new Dictionary<string, int>();
        //    List<chartData> lst = new List<chartData>();
        //    List<Dictionary<string, string>> usersList = new List<Dictionary<string, string>>();

        //    if (v == "y")
        //        usersList = (from u in db.Users.ToList()
        //                     group u by u.Crd.Year into grp
        //                     select
        //                     new Dictionary<string, string>
        //                     {
        //                        { "y", grp.Key.ToString() },
        //                        { "a", grp.Count().ToString() }
        //                      }).ToList();
        //    if (v == "m")
        //    {
        //        string[] month =
        //            {
        //            "فروردین","اردیبهشت","خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند",
        //            };
        //        var _list = (from u in db.Users.ToList()
        //                     select new
        //                     {
        //                         dt = u.Crd.ToPersianDateTime()
        //                     }).GroupBy(c => c.dt.Month).ToList();

        //        for (int i = 0; i < month.Length; i++)
        //        {
        //            var tt = _list.SingleOrDefault(c => c.Key == i);

        //            if (tt == null)
        //            {
        //                lst.Add(new chartData { Lable = month[i], Value = 0 });
        //            }
        //            else
        //            {
        //                lst.Add(new chartData { Lable = month[i], Value = tt.Count() });
        //            }
        //        }
        //    }

        //    if (v == "w")
        //    {
        //        var _list = (from u in db.Users.ToList()
        //                     group u by u.Crd.AddDays(-(int)u.Crd.DayOfWeek) into grp
        //                     select grp).ToList();
        //    }

        //    return Json(lst);
        //}

        public int CustomersCount()
        {
            return db.Users.Count();
        }

        public JsonResult getOnlineUsers(int res)
        {
            var count = db.Users.Count();
            var item = ((double)res / count) * 100;

            string classitem = string.Empty;

            if (item <= 10)
            {
                classitem = "red";
            }
            if (item > 10 && item <= 40)
            {
                classitem = "yellow";
            }
            if (item > 40 && item <= 80)
            {
                classitem = "blue";
            }
            if (item > 80)
            {
                classitem = "green";
            }

            var r = new
            {
                classname = classitem,
                value = item
            };

            return Json(r);
        }

        public async Task<ActionResult> List(string txt = null)
        {
            var Users = await db.Users.AsNoTracking().Select(x =>
            new SearchList
            {
                Id = x.Id,
                Title = x.FirstName + " " + x.LastName
            }).ToListAsync();

            if (txt != null)
            {
                Users = Users.Where(c => c.Title.ToPersianText().Contains(txt.ToPersianText())).ToList();
            }

            return Json(Users, JsonRequestBehavior.AllowGet);
        }


        #region users group

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.UsersGroup")]
        public ActionResult UsersGroup(int page_size = 15, int page = 1, string search_text = null, int sp_page = 1, string user_search_text = null)
        {
            return View();

            //List<PagingList> model = new List<PagingList>();

            //var List = db.tblProductCategories.AsNoTracking().AsEnumerable().Where(c => c.published && c.lang == GetLanguageId());

            //if (!string.IsNullOrEmpty(search_text))
            //{
            //    List = List.Where(c => c.fname.Contains(search_text) || c.fid.ToString().Contains(search_text)).ToList();
            //}

            //int ListCount = List.Count();
            //List = List.OrderByDescending(c => c.fid).Skip((page - 1) * page_size).Take(page_size).ToList();


            //model.Add(new PagingList
            //{
            //    Entity = List,
            //    PagingItems = GetPageItems(ListCount, page_size, page)
            //});


            //string categoryPaging = this.RenderPartial("_Paging", model[0].PagingItems);

            ////Users
            //var Users = db.Users.AsNoTracking().AsEnumerable();

            //if (!string.IsNullOrEmpty(user_search_text))
            //{
            //    Users = Users.Where(c => (c.FirstName != null && c.FirstName.Contains(user_search_text)) || (c.LastName != null && c.LastName.Contains(user_search_text)) || c.Email.Contains(user_search_text)).ToList();
            //}

            //int us_ListCount = Users.Count();

            //Users = Users.OrderByDescending(c => c.Crd).Skip((sp_page - 1) * page_size).Take(page_size);

            //model.Add(new PagingList
            //{
            //    Entity = Users,
            //    PagingItems = GetPageItems(us_ListCount, page_size, sp_page)
            //});

            //string specPaging = this.RenderPartialToString("_Paging", model[1].PagingItems);
            ////

            //if (Request.IsAjaxRequest())
            //{
            //    var result = new
            //    {
            //        CategoryList = this.RenderPartialToString("_Groups", List),
            //        UsersList = this.RenderPartialToString("_Users", Users),
            //        CategoryPaging = categoryPaging,
            //        UsersPaging = specPaging,
            //    };

            //    return Json(result);
            //}
            //else
            //    return View(model);

        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.GetUserGroups")]
        [HttpPost]
        public ActionResult GetUserGroups(string id)
        {
            var user = db.Users.Find(id);

            return Json(this.RenderPartialToString("_ViewUserGroups", user));
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.RemoveUserGroups")]
        [HttpPost]
        public ActionResult RemoveUserGroups(int id, string userId)
        {
            var user = db.Users.Find(userId);
            var group = user.Categories.SingleOrDefault(c => c.fid == id);
            user.Categories.Remove(group);

            return Json(db.SaveChanges());
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Accounts.SaveUserGroups")]
        public ActionResult SaveUserGroups(List<int> groups, List<string> users)
        {
            foreach (var user in users)
            {
                var _user = db.Users.Find(user);
                _user.Categories.Clear();

                foreach (var group in groups)
                {
                    _user.Categories.Add(db.ProductCategories.Find(group));
                }
            }

            if (db.SaveChanges() > 0)
            {
                return Json(new AlertData
                {
                    Success = true,
                    Script = Alert.Show("ثبت موفق", "ثبت با موفقیت انجام شد", AlertMessageType.success).Script,
                });
            }
            else
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                });
            }
        }

        #endregion

        #region Helper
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


        #endregion
    }
}
namespace Sarookwear.Areas.cpanel.Controllers
{
    public class SearchList
    {
        public string Title { get; set; }
        public string Id { get; set; }
    }
}
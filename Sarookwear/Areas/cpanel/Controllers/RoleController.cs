using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class RoleController : BaseController
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        public RoleController()
        {
        }
        public RoleController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Role.Index")]
        public async Task<ActionResult> Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1)
        {
            var roleStore = new RoleStore<IdentityRole>(db);
            var roleManager = new RoleManager<IdentityRole>(roleStore);
            var _List = new IdentityRole();

            var List = await roleStore.Roles.ToListAsync();

            int ListCount = List.Count();
            List = List.OrderBy(c => c.Id).Skip((page - 1) * page_size).Take(page_size).ToList();

            //List = Order == 1 ?
            //   OrderCodition == 1 ? List.OrderBy(c => c.Id).ToList() : List.OrderByDescending(c => c.Id).ToList() :
            //   OrderCodition == 1 ? List.OrderBy(c => c.Email).ToList() : List.OrderByDescending(c => c.Email).ToList();

            //Paging Items
            var model = new PagingList
            {
                Entity = List,
                PagingItems = GetPageItems(ListCount, page_size, page)
            };

            ViewData["Start"] = model.PagingItems.Start;

            if (Request.IsAjaxRequest())
            {
                var result = new
                {
                    List = this.RenderPartialToString("_List", List),
                    Paging = this.RenderPartialToString("_Paging"),
                };

                return Json(result);
            }
            else
                return View(model);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Role.Create")]
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Role.Create")]
        public ActionResult Create(IdentityRole Model)
        {
            if (ModelState.IsValid)
            {
                var roleStore = new RoleStore<IdentityRole>(db);
                var roleManager = new RoleManager<IdentityRole>(roleStore);

                var role = roleManager.FindByName(Model.Name);
                if (role == null)
                {
                    role = new IdentityRole(Model.Name);
                    roleManager.Create(role);
                    return Redirect("/cpanel/accounts");
                }
            }
            return View();
        }

        //[Authorize(Roles = "Dev,SupperAdmin")]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Role.Permissions")]
        public ActionResult Permissions(string url = "", string userId = null, bool state = false)
        {
            Assembly asm = Assembly.GetAssembly(typeof(Sarookwearlication));

            var controlleractionlist = asm.GetTypes().Where(type => typeof(Controller)
                   .IsAssignableFrom(type) || typeof(AsyncController).IsAssignableFrom(type))
                    .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public))
                    .Where(m => !m.GetCustomAttributes(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), true).Any())
                    .Select(x => new { Controller = x.DeclaringType.Name.Replace("Controller", ""), Action = x.Name, ReturnType = x.ReturnType.Name, Attributes = String.Join(",", x.GetCustomAttributes().Select(a => a.GetType().Name.Replace("Attribute", ""))) })
                    .OrderBy(x => x.Controller).ThenBy(x => x.Action).ToList();


            var List = controlleractionlist.Where(c => c.Attributes.Contains("ClaimsAuthorize") && (c.ReturnType.Equals("ActionResult") || c.ReturnType.Equals("Task`1")||c.ReturnType.Equals("JsonResult"))).GroupBy(c => c.Controller);


            UserClaims model = new UserClaims();

            foreach (var controller in List)
            {
                List<PermissionsViewModel> actionList = new List<PermissionsViewModel>();
                foreach (var action in controller)
                {

                    actionList.Add(new PermissionsViewModel { Action = action.Action, Type = action.Attributes.Contains("HttpGet") ? "Get" : "" });
                }
                model.permissions.Add(controller.Key, actionList);
            }

           
            //model.Users = db.Users.ToList();
            model.Groups = db.ProductCategories;
            if (userId!=null)
            {
                var user = db.Users.Find(userId);
                model.UserGroups = user.Categories;
            }
            

            if (Request.IsAjaxRequest())
            {
                if (userId != "")
                {
                    var findUser = db.Users.Find(userId);

                    var identity = (ClaimsIdentity)User.Identity;
                    IEnumerable<Claim> claims = identity.Claims;

                    model.UserClaim = findUser.Claims;
                }

                var result = new
                {
                    permissions = this.RenderPartialToString("_permissions", model),
                    groups = this.RenderPartialToString("_userGroups", model)
                };

                return Json(result);
            }

            return View(model);
        }

        [HttpPost]
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Role.UpdatePermissions")]
        public ActionResult UpdatePermissions(PermissionsViewModel model, string url)
        {
            var claims = UserManager.GetClaims(model.UserId);

            var user = db.Users.Find(model.UserId);

            foreach (var item in claims)
                UserManager.RemoveClaim(model.UserId, item);

            for (int i = 0; i < model.Permission.Count; i++)
            {
                if (UserManager.GetClaims(model.UserId).SingleOrDefault(c => c.Type.Equals("Permission") && c.Value.Equals(model.Permission[i])) == null)
                    UserManager.AddClaim(model.UserId, new Claim("Permission", model.Permission[i]));
            }

            user.Categories.Clear();

            foreach (var item in model.Group)
            {
                var group = db.ProductCategories.Find(item);
                user.Categories.Add(group);
            }

            db.SaveChanges();

            ViewData["SavePermission"] = "OK!";

            return url == null ? RedirectToAction("Permissions", "Accounts", new { area = "cpanel" }) : RedirectToAction("Index", "Accounts", new { area = "cpanel" }); ;

        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Role.Delete")]
        public ActionResult Delete(string Id)
        {
            var roleStore = new RoleStore<IdentityRole>(db);
            var roleManager = new RoleManager<IdentityRole>(roleStore);

            var role = roleManager.FindById(Id);

            if (role == null)
                return new HttpStatusCodeResult(HttpStatusCode.NotFound);

            roleManager.Delete(role);

            return Redirect("/cpanel/Role");
        }
    }

    public class MyAction
    {
        public string Name { get; set; }

        public bool IsHttpPost { get; set; }
    }

    public class MyController
    {
        public string Name { get; set; }

        public string Namespace { get; set; }

        public IEnumerable<MyAction> MyActions { get; set; }
    }

    public class MyArea
    {
        public string Name { get; set; }

        public IEnumerable<string> Namespace { get; set; }

        public IEnumerable<MyController> MyControllers { get; set; }
    }
}
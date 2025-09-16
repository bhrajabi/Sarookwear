using DevTrends.MvcDonutCaching;
using Mvcapp.Helpers.Filters;
using MVCapp.Models.DBModels;
using MVCapp.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using PagedList;
using System.Globalization;
using System.Reflection;
using System.Threading.Tasks;
using MVCapp.ViewModels;
using MVCapp.Resources;


namespace MVCapp.Controllers
{
    [Authorize(Roles = "SupperAdmin")]
    public class AdminController : BaseController
    {

        #region Initial

        string result = string.Empty;
        string groupItems;
        string Group_gField;
        List<tblProduct> lstTotal;
        DB db = new DB();
        #endregion

        public AdminController()
        {
            try
            {
                if (!Request.Cookies.AllKeys.Contains("adminLang_"))
                {
                    //افزودن کوکی جدید
                    var cookie = new HttpCookie("adminLang_", "fa");
                    cookie.Expires = DateTime.Now.AddMonths(1);
                    cookie.HttpOnly = true;
                    Response.Cookies.Add(cookie);
                }
                
            }
            catch (Exception)
            {

            }
        }
        public JsonResult ChangeLang()
        {
            string lang = Request.Form["lang"].ToString();

            try
            {
                if (Request.Cookies.AllKeys.Contains("adminLang_"))
                {
                    var cookie = new HttpCookie("adminLang_", lang);
                    cookie.Expires = DateTime.Now.AddMonths(1);
                    cookie.HttpOnly = true;
                    Response.Cookies.Set(cookie);
                }
                else
                {
                    //افزودن کوکی جدید
                    var cookie = new HttpCookie("adminLang_", lang);
                    cookie.Expires = DateTime.Now.AddMonths(1);
                    cookie.HttpOnly = true;
                    Response.Cookies.Add(cookie);
                }
            }
            catch (Exception)
            {

            }



            return Json(true);
        }

        public ActionResult Index()
        {
            var model = new adminViewModel();
            model.comments = db.blComments.Select();
            model.users = db.blUser.Select();

            return View(model);
        }

        #region PopUP

        public ActionResult Popup()
        {
            return View(db.blPopup.Select());
        }
        [HttpGet]
        public ActionResult NewPopup()
        {
            return View();
        }

        [HttpPost]
        public ActionResult NewPopup(tblPopup model)
        {
            if (ModelState.IsValid)
            {
                if (db.blPopup.Add(model))
                {
                    return MessageBox.Show("اطلاعات با موفقیت ثبت شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ثبت اطلاعات!", MessageType.Error);
                }
            }
            else

                return MessageBox.Show("خطا در مقادیر ارسالی!", MessageType.Error);
        }

        public ActionResult EditPopup(int id)
        {
            var find = db.blPopup.Find(id);

            return View(find);
        }

        //
        // POST: /Admin/Edit/5
        [HttpPost]
        public ActionResult EditPopup(tblPopup model)
        {
            if (ModelState.IsValid)
            {
                if (db.blPopup.Update(model))
                {
                    return MessageBox.Show("اطلاعات با موفقیت ثبت شد", MessageType.Success);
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

        //
        // GET: /Admin/Delete/5
        public ActionResult DeletePopup(int id)
        {

            return View(db.blPopup.Find(id));
        }

        //
        // POST: /Admin/Delete/5
        [HttpPost]
        public ActionResult DeletePopup(int id, tblPopup model)
        {


            if (db.blPopup.Delete(id))
            {
                return RedirectToAction("Popup");
            }
            return View();

        }
        #endregion

        #region Menus

        public async Task<ActionResult> MenusIndex(string name = null)
        {
            var lang = Request.Cookies["adminLang_"].Value;

            var model = await db.blMenu.WhereAsync(c => c.lang == lang);
            if (name != null)
            {
                model = model.Where(c => c.fname.Contains(name)).ToList();
                ViewBag.Text = name;
            }
            return View(model);
        }

        public static List<Type> GetSubClasses<T>()
        {
            return Assembly.GetCallingAssembly().GetTypes().Where(type => type.IsSubclassOf(typeof(T))).ToList();
        }

        [HttpPost]
        public string getAction()
        {
            string ControllerName = Request.Form["Controller"];
            string s = string.Empty;

            if (ControllerName != null)
            {
                ControllerName = ControllerName + "Controller";
                Assembly asm = Assembly.GetAssembly(typeof(MVCapp.MvcApplication));
                var controlleractionlist = asm.GetTypes()
                    .Where(type => typeof(System.Web.Mvc.Controller).IsAssignableFrom(type))
                    .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public))
                    .Where(m => !m.GetCustomAttributes(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), true).Any())
                    .Select(x => new { Controller = x.DeclaringType.Name, Action = x.Name, ReturnType = x.ReturnType.Name, Attributes = String.Join(",", x.GetCustomAttributes().Select(a => a.GetType().Name.Replace("Attribute", ""))) })
                    .OrderBy(x => x.Action).ToList();

                var Result = controlleractionlist.Where(c => c.Controller == ControllerName && c.Attributes != "HttpPost" && c.ReturnType == "ActionResult");

                foreach (var item in Result)
                {
                    s = s + "," + item.Action;
                }
            }
            return s;

        }

        [HttpGet]
        public ActionResult AddMenu()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddMenu(tblMenu model, HttpPostedFileBase menuImage)
        {
            if (ModelState.IsValid)
            {
                string aliasname = model.aliasname.Trim().Replace(' ', '-');

                model.fid = db.blMenu.Select().OrderByDescending(p => p.fid).First().fid + 1;
                if (menuImage != null)
                    model.menuImage = @"/Media/Menu/" + menuImage.FileName;

                result = "";

                model.gfiled = model.fid.ToString() + fieldName(model.fid);

                model.aliasname = aliasname;

                model.lang = Request.Cookies["adminLang_"].Value;

                if (db.blMenu.Add(model))
                {
                    if (menuImage != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Menu\\" + menuImage.FileName;
                        menuImage.InputStream.ResizeImageByWidth(500, path, Utilty.ImageComperssion.Normal);
                    }

                    ViewData["id"] = "Group_ParentId";
                    ViewData["name"] = "Group.ParentId";
                    return Json(new JsonData
                    {
                        Html = indentMenu(0, ""),
                        Script = MessageBox.Show("با موفقیت ذخیره شد", MessageType.Success).Script
                    });

                }
                else
                {

                    return Json(new JsonData
                    {
                        Html = indentMenu(0, ""),
                        Script = MessageBox.Show("خطا در ثبت اطلاعات", MessageType.Error).Script
                    });
                }


            }
            else
            {
                return Json(new JsonData
                {
                    Html = indentMenu(0, ""),
                    Script = MessageBox.Show(ModelState.GetErrors(), MessageType.Error).Script
                });
            }
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult DeleteGroup(int id)
        {
            if (db.blMenu.Delete(id))
            {
                ViewData["id"] = "Group_ParentId";
                ViewData["name"] = "Group.ParentId";


                return Json(new JsonData()
                {
                    Script = MessageBox.Show("با موفقیت حذف شد", MessageType.Success).Script,
                    Success = true,
                    Html = this.RenderPartialToString("_MenuList", db.blMenu.Select().ToList())
                });

            }
            else
            {
                return Json(new JsonData
                {
                    Script = MessageBox.Show("حذف نشد", MessageType.Error).Script,
                    Success = false,
                    Html = ""
                });
            }
        }

        [HttpGet]
        public async Task<ActionResult> EditMenu(string name, int Id)
        {
            var model = new MenuViewModel();
            var lang = Request.Cookies["adminLang_"].Value;
            model.Menus = await db.blMenu.WhereAsync(c => c.lang == lang);
            model.Menu = db.blMenu.Single(c => c.fid == Id && c.aliasname == name);
            ViewData["selectedid"] = model.Menu.fpid;

            return View(model);
        }

        [HttpPost]
        //[AjaxOnly]
        public ActionResult EditMenu(MenuViewModel model, HttpPostedFileBase menuImage)
        {
            var lang = Request.Cookies["adminLang_"].Value;
            model.Menus = db.blMenu.Where(c => c.lang == lang);

            if (ModelState.IsValid)
            {
                if (menuImage != null)
                    model.Menu.menuImage = @"/Media/Menu/" + menuImage.FileName;

                result = "";
                model.Menu.gfiled = model.Menu.fid.ToString() + fieldName(model.Menu.fid);


                if (db.blMenu.Update(model.Menu))
                {

                    if (menuImage != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Menu\\" + menuImage.FileName;
                        menuImage.InputStream.ResizeImageByWidth(500, path, Utilty.ImageComperssion.Normal);
                    }

                    TempData["type"] = 1;
                    TempData["Message"] = "ویرایش با موفقیت انجام شد";


                    return RedirectToAction("MenusIndex");

                }
                else
                {
                    TempData["type"] = 3;
                    TempData["Message"] = "خطا در ثبت داده!";

                    return View("EditMenu", model);
                }
            }
            else
            {
                return View("EditMenu", model);
            }
        }

        public string fieldName(int id)
        {
            try
            {
                db.blMenu = new Repository<tblMenu>();

                var get = db.blMenu.Find(id);

                if (get != null && get.fpid != null)
                {

                    result = result + "," + get.fpid.ToString();

                    return fieldName((int)get.fpid);
                }
                else

                    return result;
            }
            catch (Exception)
            {
                return "";
            }

        }

        [HttpPost]
        public ActionResult getMenus()
        {
            return Json(indentMenu(0, ""));
        }

        private string indentMenu(int? parentId, string space)
        {
            var lang = Request.Cookies["adminLang_"].Value;
            var _list = db.blMenu.Where(p => p.lang == lang && p.fpid == parentId);
            foreach (var item in _list)
            {
                groupItems = groupItems + "<option  aliasname=" + item.aliasname + " value=" + item.fid + " fpid=" + item.fid + " parentid=" + item.fpid + " >" + space + item.fname + "</option>";
                indentMenu(item.fid, space + "-- &nbsp");
            }
            return groupItems;
        }

        public ActionResult publishMenu(string name, bool state)
        {
            var findMenu = db.blMenu.Single(c => c.aliasname.Equals(name));
            findMenu.published = !state;
            db.blMenu.Save();
            //var cacheManager = new OutputCacheManager();
            //cacheManager.RemoveItem("Home", "Menu");
            return RedirectToAction("MenusIndex");
        }

        #endregion


        #region Wiki
        public ActionResult WikiIndex()
        {
            return View(db.blwiki.Select());
        }

        public ActionResult CreateWiki()
        {
            return View();
        }

        //
        // POST: /wiki/Create
        [HttpPost]
        public ActionResult CreateWiki(tblwiki model, HttpPostedFileBase img)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (img != null)
                        model.img = @"/Media/wiki/" + img.FileName;

                    var lastId = db.blwiki.Select().OrderByDescending(p => p.id).First().id + 1;
                    model.id = lastId;

                    if (db.blwiki.Add(model))
                    {
                        if (img != null)
                        {
                            string path = Server.MapPath("~") + "Media\\wiki\\" + img.FileName;
                            img.InputStream.ResizeImageByWidth(500, path, Utilty.ImageComperssion.Normal);
                        }

                        return RedirectToAction("WikiIndex", db.blwiki.Select());
                    }
                    else
                    {
                        return View();
                    }

                }
                else
                {
                    return View();
                }
            }
            catch
            {
                return View();
            }
        }

        public ActionResult DeleteWiki(int id)
        {
            return View(db.blwiki.Find(id));
        }

        [HttpPost]
        public ActionResult DeleteWiki(int id, tblwiki collection)
        {
            try
            {
                if (db.blwiki.Delete(id))
                {
                    return RedirectToAction("WikiIndex", db.blwiki.Select());
                }
                else
                    return View(db.blwiki.Find(id));

            }
            catch
            {
                return View(db.blwiki.Find(id));
            }
        }

        public ActionResult EditWiki(int id)
        {
            return View(db.blwiki.Find(id));
        }

        [HttpPost]
        public ActionResult EditWiki(int id, tblwiki model, HttpPostedFileBase img)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (img != null)
                        model.img = @"/Media/wiki/" + img.FileName;

                    if (db.blwiki.Update(model))
                    {
                        if (img != null)
                        {
                            string path = Server.MapPath("~") + "Media\\wiki\\" + img.FileName;
                            img.InputStream.ResizeImageByWidth(500, path, Utilty.ImageComperssion.Normal);
                        }

                        return RedirectToAction("WikiIndex", db.blwiki.Select());
                    }
                    else
                    {
                        return View(db.blwiki.Find(id));
                    }

                }
                else
                {
                    return View(db.blwiki.Find(id));
                }
            }
            catch
            {
                return View(db.blwiki.Find(id));
            }
        }

        [HttpPost]
        public JsonResult getkey()
        {
            string key = Request.Form["key"];
            var getinfo = db.blwiki.Where(c => c.title.Trim().Equals(key));
            Thread.Sleep(500);
            return Json(getinfo, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region ProductCategory

        public ActionResult ProductGroup(string name = null, int GroupName = -1,int page = 1, int PageItemCount = 10)
        {
            var model = new ProductCategoryViewModel();
            var lang = Request.Cookies["adminLang_"].Value;

            model.ListCategories = model.Categories = db.tblProductCategories.AsNoTracking().Where(c => c.lang == lang).OrderByDescending(c => c.fid);

            if (GroupName > -1)
            {
                model.ListCategories = model.ListCategories.Where(c => c.fpid == GroupName).ToList();
            }
            if (name != null)
            {
                model.ListCategories = model.ListCategories.Where(c => c.fname.Contains(name)).ToList();

                ViewBag.Text = name;
            }
            ViewData["PageItemCount"] = PageItemCount;

            return View(model);
        }

        [HttpPost]
        public ActionResult getProductCategories()
        {
            string list = indentGroup(null, "");
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        private string indentGroup(int? parentId, string space)
        {
            var lang = Request.Cookies["adminLang_"].Value;
            foreach (var item in db.blproductCategory.Where(p => p.lang == lang && p.fpid == parentId))
            {
                groupItems = groupItems + "<option data-id=" + item.fid + " value=" + item.aliasname + ">" + item.fid.ToString() + space + item.fname + "</option>";
                indentGroup(item.fid, space + "-- &nbsp");
            }
            return groupItems;
        }


        public ActionResult AddProductGroup()
        {
            var model = new ShowViewModels();

            var lang = Request.Cookies["adminLang_"].Value;
            model.ProductGroups = db.blproductCategory.Where(c => c.lang == lang && c.published == true);

            return View(model);
        }

        [HttpPost]

        public ActionResult AddProductGroup(ShowViewModels model, string Content, HttpPostedFileBase pic)
        {
            //if (model.ProductGroup.spec != null)
            //{
            var lang = Request.Cookies["adminLang_"].Value;
            if (!string.IsNullOrEmpty(model.ProductGroup.aliasname))
            {
                model.ProductGroup.aliasname = model.ProductGroup.aliasname.Replace(" ", "-");
            }
            else
            {
                model.ProductGroup.aliasname = model.ProductGroup.fname.Replace(" ", "-");//ایجاد نام فرعی
            }

            var gfild = db.blproductCategory.Single(c => c.fid == model.ProductGroup.fpid);//پیدا کردن گروه بر اساس کد والد

            model.ProductGroup.fid = (int)db.blproductCategory.Select().OrderByDescending(p => p.fid).First().fid + 1;//ایجاد کد گروه

            string result = model.ProductGroup.fid + groupMasterId(gfild);//ایجاد کلید مسیر

            model.ProductGroup.gfiled = result;

            model.ProductGroup.lang = Request.Cookies["adminLang_"].Value;
            model.ProductGroup.colorFilter = true;


            if (db.blproductCategory.Add(model.ProductGroup))
            {
                return Json(new JsonData
                {
                    Success = true,
                    Html = this.RenderPartialToString("_ProductGroupList", db.blproductCategory.Where(c => c.lang == lang && c.published == true)),
                    Script = MessageBox.Show("گروه جدید با موفقیت ذخیره شد", MessageType.Success).Script,
                });
            }
            else
            {
                return Json(new JsonData
                {
                    Success = false,
                    Html = this.RenderPartialToString("_ProductGroupList", db.blproductCategory.Where(c => c.lang == lang && c.published == true)),
                    Script = MessageBox.Show("خطایی رخ داده است", MessageType.Error).Script,
                });
            }

        }

        [HttpGet]
        public ActionResult EditProductGroup(string Name)
        {
            var model = new ShowViewModels();

            model.ProductGroup = db.blproductCategory.Single(c => c.aliasname == Name);

            return View(model);
        }
        [HttpGet]
        public ActionResult DeleteCategory(int Id)
        {
            db.blproductCategory.SqlCommand("DELETE FROM [dbo].[tblProductCategory] WHERE fid='" + Id + "'");

            return RedirectToAction("ProductGroup");
        }

        [HttpPost]
        public ActionResult EditProductGroup(ShowViewModels model, string Content, HttpPostedFileBase pic)
        {

            if (db.blproductCategory.Update(model.ProductGroup))
            {
                TempData["type"] = 1;
                TempData["Message"] = "ویرایش با موفقیت انجام شد";
            }
            else
            {
                TempData["type"] = 2;
                TempData["Message"] = "ویرایش انجام نشد!";
            }


            model.ProductGroups = db.blproductCategory.Where(c => c.published == true);

            return View(model);
        }

        private string groupMasterId(tblProductCategory model)
        {
            if (model != null)
            {
                Group_gField = Group_gField + "," + model.fid.ToString();

                var callItem = db.blproductCategory.Single(c => c.fid == model.fpid);

                groupMasterId(callItem);
            }

            return Group_gField;
        }

        [HttpPost]
        public ActionResult GetGroupSpec(int id)
        {
            if (id > 0)
            {
                var items = db.blproductCategory.Single(c => c.fid == id);
                var resultData = new
                {
                    html = items.spec
                };
                return Json(resultData, JsonRequestBehavior.AllowGet);
            }
            return View();
        }

        [HttpPost]
        public ActionResult getGroupCompany(int id)
        {
            if (id > 0)
            {
                var findCategory = db.blproductCategory.Single(c => c.fid == id);

                string[] gfild = findCategory.gfiled.Split(',');
                var items = db.blCompany.Where(c => gfild.Count(a => a == c.CategoryId.ToString()) > 0);

                return Json(items, JsonRequestBehavior.AllowGet);
            }
            return View();
        }

        [HttpPost]
        public ActionResult getGroupModel(int id)
        {
            if (id > 0)
            {
                var findCategory = db.blproductCategory.Single(c => c.fid == id);
                string[] gfild = findCategory.gfiled.Split(',');
                var items = db.blProductModel.Where(c => gfild.Count(a => a == c.CategoryId.ToString()) > 0);

                return Json(items, JsonRequestBehavior.AllowGet);
            }
            return View();
        }

        [HttpPost]
        public ActionResult getGroupType(int id)
        {
            if (id > 0)
            {
                var findCategory = db.blproductCategory.Single(c => c.fid == id);
                string[] gfild = findCategory.gfiled.Split(',');
                var items = db.blProductType.Where(c => gfild.Count(a => a == c.CategoryId.ToString()) > 0);

                return Json(items, JsonRequestBehavior.AllowGet);
            }
            return View();
        }

        [HttpPost]
        public ActionResult getGroupChanel(int id)
        {
            if (id > 0)
            {
                var findCategory = db.blproductCategory.Single(c => c.fid == id);
                string[] gfild = findCategory.gfiled.Split(',');
                var items = db.blCCTVChanels.Where(c => gfild.Count(a => a == c.CategoryId.ToString()) > 0);

                return Json(items, JsonRequestBehavior.AllowGet);
            }
            return View();
        }
        [HttpGet]
        public ActionResult AddProductGroupModel(string Name)
        {
            var model = new ProductGroupViewModel();

            model.ProductModels = db.blProductModel.Select().OrderBy(c => c.CategoryId);
            model.ProductTypes = db.blProductType.Select().OrderBy(c => c.CategoryId);
            model.Companies = db.blCompany.Select().OrderBy(c => c.CategoryId);
            model.CCTVChanels = db.blCCTVChanels.Select().OrderBy(c => c.CategoryId);

            return View(model);
        }

        [HttpPost]
        public ActionResult AddModel()
        {
            var model = new ProductGroupViewModel();

            int Id = Convert.ToInt32(Request.Form["catId"]);
            string Val = Request.Form["val"];

            model.ProductModel.CategoryId = Id;
            model.ProductModel.name = Val;

            db.blProductModel.Add(model.ProductModel);

            model.ProductModels = db.blProductModel.Select();

            return Json(model.ProductModels.OrderBy(c => c.CategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult AddType()
        {
            var model = new ProductGroupViewModel();

            int Id = Convert.ToInt32(Request.Form["catId"]);

            string Val = Request.Form["val"];

            model.ProductType.CategoryId = Id;
            model.ProductType.name = Val;

            db.blProductType.Add(model.ProductType);

            model.ProductTypes = db.blProductType.Select();

            return Json(model.ProductTypes.OrderBy(c => c.CategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult AddCompany()
        {
            var model = new ProductGroupViewModel();

            int Id = Convert.ToInt32(Request.Form["catId"]);

            string Val = Request.Form["val"];

            model.Company.CategoryId = Id;
            model.Company.name = Val;

            db.blCompany.Add(model.Company);

            model.Companies = db.blCompany.Select();

            return Json(model.Companies.OrderBy(c => c.CategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult DeleteCompany()
        {
            var model = new ProductGroupViewModel();

            int Id = Convert.ToInt32(Request.Form["Id"]);

            db.blCompany.Delete(Id);

            model.Companies = db.blCompany.Select();

            return Json(model.Companies.OrderBy(c => c.CategoryId), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult AddChanel()
        {
            var model = new ProductGroupViewModel();

            int Id = Convert.ToInt32(Request.Form["catId"]);

            string Val = Request.Form["val"];

            model.CCTVChanel.CategoryId = Id;
            model.CCTVChanel.name = Val;

            db.blCCTVChanels.Add(model.CCTVChanel);

            model.CCTVChanels = db.blCCTVChanels.Select();

            return Json(model.CCTVChanels.OrderBy(c => c.CategoryId), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Products
        public ActionResult ProductIndex(int page = 1, int PageItemCount = 24, string SearchText = null, string GroupName = null)
        {

            var lang = Request.Cookies["adminLang_"].Value;
            lstTotal = new List<tblProduct>();

            ViewData["GroupName"] = GroupName;
            ViewData["PageItemCount"] = PageItemCount;

            if (!string.IsNullOrEmpty(GroupName) && GroupName != "-1")
            {
                var ID = Convert.ToInt32(GroupName);

                lstTotal = fillAllSubProduct(ID);
            }
            else
                lstTotal = db.blProduct.Select().OrderBy(c => c.ExtraCats).ToList();

            lstTotal = lstTotal.Where(c => c.lang == lang).ToList();

            int totalItemCount = lstTotal.Count();

            if (!string.IsNullOrEmpty(SearchText))
            {
                lstTotal = lstTotal.Where(c => c.name.Contains(SearchText)).ToList();
            }

            var model = new ShowViewModels
            {
                CurrentPage = page,
                ProductGroups = db.blproductCategory.Select(),
                Products = lstTotal.OrderByDescending(p => p.id).Skip((page - 1) * PageItemCount).Take(PageItemCount).ToList(),
                TotalItemCount = totalItemCount,
                TotalItemInPage = PageItemCount,
                Action = "ProductIndex",
                Controller = "Admin",
                Viewer = "Products"
            };

            return View(model);
        }

        private List<tblProduct> fillAllSubProduct(int categoryId)
        {
            foreach (var item in db.blproductCategory.Where(p => p.fid == categoryId))
            {
                lstTotal.AddRange(item.tblProducts);

                foreach (var items in item.tblProductCategory1)
                {
                    fillAllSubProduct(items.fid);
                }
            }

            return lstTotal;
        }

        public ActionResult GetPersianProducts()
        {
            return PartialView("_Products", db.blProduct.Where(c => c.lang == "fa"));
        }
        public ActionResult ProductCreate()
        {
            var lang = Request.Cookies["adminLang_"].Value;
            var model = new ShowViewModels
            {
                Menus = db.blMenu.Where(c => c.lang == lang),
                Labels = db.bllabel.Select(),
                Colors = db.blcolor.Where(c => c.lang == lang),
                ProductGroups = db.blproductCategory.Where(c => c.lang == lang)
            };
            return View(model);
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult ProductCreate(ShowViewModels model, HttpPostedFileBase masterImage, List<HttpPostedFileBase> Pictures, List<HttpPostedFileBase> Files, List<string> DownloadsTitle, List<HttpPostedFileBase> Videos, List<string> VideosTitle)
        {
            if (ModelState.IsValid)
            {
                string FileName = Guid.NewGuid().ToString() + Path.GetExtension(masterImage.FileName);

                if (masterImage != null)
                {
                    model.Product.masterImage = @"/Media/products/" + FileName;
                    model.Product.thumbnileImage = @"/Media/products/Thumbnil/" + FileName;
                    model.Product.mediumImage = @"/Media/products/medium/" + FileName;
                }
                else
                {
                    return MessageBox.Show("تصویر محصول انتخاب نشده است!", MessageType.Error);
                }

                if (model.Product.color != null)
                    model.Product.color = model.Product.color.Remove(0, 1);

                if (model.Product.relatedProducts != null)
                    model.Product.relatedProducts = model.Product.relatedProducts.Remove(0, 1);

                model.Product.aliasName = model.Product.aliasName.Trim().Replace(" ", "-").Replace("/", "-").Replace("\\", "-");

                if (model.Product.spec != null)
                    model.Product.spec = model.Product.spec.Remove(0, 1);

                var findlast = db.blProduct.Select().OrderByDescending(c => c.id).FirstOrDefault();

                model.Product.ExtraCats = ++findlast.ExtraCats;

                model.Product.lang = Request.Cookies["adminLang_"].Value;

                var newProduct = db.blProduct.AddRow(model.Product);

                if (db.blProduct.Save())
                {
                    try
                    {
                        //Master image
                        string pathMaster = Server.MapPath("~") + "Media\\products\\" + FileName;

                        // masterImage.InputStream.ResizeMasterImage(900, 900, pathMaster, background);

                        masterImage.InputStream.ResizeImage(900, 900, pathMaster);

                        //medium image
                        string pathmedium = Server.MapPath("~") + "Media\\products\\medium\\" + FileName;
                        masterImage.InputStream.ResizeImage(400, 400, pathmedium);

                        //Thumbnil image
                        string pathThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + FileName;
                        masterImage.InputStream.ResizeImage(180, 180, pathThumbnil);

                        //More Pic

                        int Index = 0;
                        if (Pictures != null && Pictures[0] != null)
                            foreach (var item in Pictures)
                            {
                                string pid = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName);
                                tblProductMoreImage more = new tblProductMoreImage
                                {
                                    productId = newProduct.id,
                                    image = @"/Media/products/" + pid,
                                    thumbnil = @"/Media/products/Thumbnil/" + pid,
                                    mediumImage = @"/Media/products/medium/" + pid,
                                };

                                if (db.blmore.Add(more))
                                {
                                    //More Master image
                                    string pathMoreMaster = Server.MapPath("~") + "Media\\products\\" + pid;

                                    // item.InputStream.ResizeMasterImage(900, 900, pathMoreMaster, background); //More Thumbnil image

                                    item.SaveAs(pathMoreMaster);

                                    string pathMoreThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + pid;
                                    item.InputStream.ResizeImage(180, 180, pathMoreThumbnil);

                                    //medium image
                                    string pathMoremedium = Server.MapPath("~") + "Media\\products\\medium\\" + pid;
                                    item.InputStream.ResizeImage(400, 400, pathMoremedium);

                                }
                            }

                        //Downloads
                        Index = 0;
                        if (Files != null && Files[0] != null)
                            foreach (var itemdown in Files)
                            {
                                string pid = Guid.NewGuid().ToString() + Path.GetExtension(itemdown.FileName);
                                tblProductDownload down = new tblProductDownload
                                {
                                    productId = newProduct.id,
                                    title = itemdown.FileName,
                                    link = @"/Media/Files/" + pid
                                };

                                if (db.blDownload.Add(down))
                                {
                                    itemdown.SaveAs(Server.MapPath("~") + "Media\\Files\\" + pid);
                                }
                                Index++;
                            }

                        Index = 0;
                        if (Videos != null && Videos[0] != null)
                            foreach (var itemdown in Videos)
                            {
                                tblProductVideo video = new tblProductVideo
                                {
                                    ProductId = newProduct.id,
                                    Title = itemdown.FileName,
                                    Link = @"/Media/Video/" + itemdown.FileName
                                };

                                if (db.blVideo.Add(video))
                                {
                                    itemdown.SaveAs(Server.MapPath("~") + "Media\\Video\\" + itemdown.FileName);
                                }
                                Index++;
                            }

                        return MessageBox.Show("ثبت محصول با موفقیت انجام شد", MessageType.Success);
                    }
                    catch (Exception err)
                    {
                        return MessageBox.Show(err.Message, MessageType.Error);
                    }
                }
                else
                {
                    return MessageBox.Show("ثبت اطلاعات ناموفق بود!", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }

        public ActionResult ProductEdit(int Id)
        {
            var model = new ShowViewModels
            {
                Menus = db.blMenu.Select(),
                Companies = db.blCompany.Select(),
                Labels = db.bllabel.Select(),
                Colors = db.blcolor.Select(),
                ProductGroups = db.blproductCategory.Select(),
                Product = db.blProduct.Find(Id),
                ProductThumbniles = db.blmore.Where(c => c.productId == Id),


            };
            ViewData["selectedid"] = model.Product.categoryId;
            return View(model);
        }

        public ActionResult ProductDelete(int Id)
        {
            var findproduct = db.blProduct.Single(c => c.id == Id);

            db.blProduct.Delete(Id);

            return RedirectToAction("ProductIndex");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult ProductEdit(ShowViewModels model, HttpPostedFileBase masterImage, List<HttpPostedFileBase> Pictures, List<HttpPostedFileBase> Files, List<string> DownloadsTitle, List<HttpPostedFileBase> Videos, List<string> VideosTitle)
        {
            if (ModelState.IsValid)
            {

                string FileName = string.Empty;

                if (masterImage != null)
                {
                    FileName = Guid.NewGuid().ToString() + Path.GetExtension(masterImage.FileName);
                    model.Product.masterImage = @"/Media/products/" + FileName;
                    model.Product.thumbnileImage = @"/Media/products/Thumbnil/" + FileName;
                    model.Product.mediumImage = @"/Media/products/medium/" + FileName;
                }

                model.Product.aliasName = model.Product.aliasName.Trim().Replace(" ", "-").Replace("/", "-").Replace("\\", "-");

                if (model.Product.spec != null && model.Product.spec.Substring(0, 1) == ",")
                    model.Product.spec = model.Product.spec.Remove(0, 1);

                if (db.blProduct.Update(model.Product))
                {
                    try
                    {
                        if (masterImage != null)
                        {
                            //Master image
                            string pathMaster = Server.MapPath("~") + "Media\\products\\" + FileName;

                            // masterImage.InputStream.ResizeMasterImage(900, 900, pathMaster, background);

                            masterImage.InputStream.ResizeImage(900, 900, pathMaster);

                            //medium image
                            string pathmedium = Server.MapPath("~") + "Media\\products\\medium\\" + FileName;
                            masterImage.InputStream.ResizeImage(400, 400, pathmedium);

                            //Thumbnil image
                            string pathThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + FileName;
                            masterImage.InputStream.ResizeImage(180, 180, pathThumbnil);
                        }

                        //More Pic

                        int Index = 0;
                        if (Pictures != null && Pictures[0] != null)
                            foreach (var item in Pictures)
                            {
                                string pid = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName);

                                tblProductMoreImage more = new tblProductMoreImage
                                {
                                    productId = model.Product.id,
                                    image = @"/Media/products/" + pid,
                                    thumbnil = @"/Media/products/Thumbnil/" + pid,
                                    mediumImage = @"/Media/products/medium/" + pid,
                                };

                                if (db.blmore.Add(more))
                                {
                                    //More Master image
                                    string pathMoreMaster = Server.MapPath("~") + "Media\\products\\" + pid;

                                    // item.InputStream.ResizeMasterImage(900, 900, pathMoreMaster, background); //More Thumbnil image

                                    item.SaveAs(pathMoreMaster);

                                    string pathMoreThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + pid;
                                    item.InputStream.ResizeImage(180, 180, pathMoreThumbnil);

                                    //medium image
                                    string pathMoremedium = Server.MapPath("~") + "Media\\products\\medium\\" + pid;
                                    item.InputStream.ResizeImage(400, 400, pathMoremedium);

                                }
                            }

                        //Downloads
                        Index = 0;
                        if (Files != null && Files[0] != null)

                            foreach (var itemdown in Files)
                            {
                                string pid = Guid.NewGuid().ToString() + Path.GetExtension(itemdown.FileName);

                                tblProductDownload down = new tblProductDownload
                                {
                                    productId = model.Product.id,
                                    title = itemdown.FileName,
                                    link = @"/Media/Files/" + pid
                                };

                                if (db.blDownload.Add(down))
                                {
                                    itemdown.SaveAs(Server.MapPath("~") + "Media\\Files\\" + pid);
                                }
                                Index++;
                            }

                        Index = 0;
                        if (Videos != null && Videos[0] != null)
                            foreach (var itemdown in Videos)
                            {

                                string pid = Guid.NewGuid().ToString() + Path.GetExtension(itemdown.FileName);
                                tblProductVideo video = new tblProductVideo
                                {
                                    ProductId = model.Product.id,
                                    Title = VideosTitle[Index],
                                    Link = @"/Media/Video/" + pid
                                };

                                if (db.blVideo.Update(video))
                                {
                                    itemdown.SaveAs(Server.MapPath("~") + "Media\\Video\\" + pid);
                                }
                                Index++;
                            }

                        return MessageBox.Show("ثبت محصول با موفقیت انجام شد", MessageType.Success);
                    }
                    catch (Exception err)
                    {
                        return MessageBox.Show(err.Message, MessageType.Error);
                    }
                }
                else
                {
                    return MessageBox.Show("ثبت اطلاعات ناموفق بود!", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult ProductCopy(ShowViewModels model, HttpPostedFileBase masterImage, List<HttpPostedFileBase> Pictures, List<HttpPostedFileBase> Files, List<string> DownloadsTitle, List<HttpPostedFileBase> Videos, List<string> VideosTitle, string Language)
        {
            if (ModelState.IsValid)
            {
                if (masterImage != null)
                {
                    model.Product.masterImage = @"/Media/products/" + masterImage.FileName;
                    model.Product.thumbnileImage = @"/Media/products/Thumbnil/" + masterImage.FileName;
                    model.Product.mediumImage = @"/Media/products/medium/" + masterImage.FileName;
                }

                model.Product.aliasName = model.Product.aliasName.Trim().Replace(" ", "-").Replace("/", "-").Replace("\\", "-");

                if (model.Product.spec != null && model.Product.spec.Substring(0, 1) == ",")
                    model.Product.spec = model.Product.spec.Remove(0, 1);

                model.Product.id = 0;
                model.Product.lang = Language;
                model.Product.published = false;

                if (db.blProduct.Add(model.Product))
                {
                    try
                    {
                        if (masterImage != null)
                        {
                            //Master image
                            string pathMaster = Server.MapPath("~") + "Media\\products\\" + masterImage.FileName;

                            // masterImage.InputStream.ResizeMasterImage(900, 900, pathMaster, background);

                            masterImage.InputStream.ResizeImage(900, 900, pathMaster);

                            //medium image
                            string pathmedium = Server.MapPath("~") + "Media\\products\\medium\\" + masterImage.FileName;
                            masterImage.InputStream.ResizeImage(400, 400, pathmedium);

                            //Thumbnil image
                            string pathThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + masterImage.FileName;
                            masterImage.InputStream.ResizeImage(180, 180, pathThumbnil);
                        }

                        //More Pic

                        int Index = 0;
                        if (Pictures != null && Pictures[0] != null)
                            foreach (var item in Pictures)
                            {
                                tblProductMoreImage more = new tblProductMoreImage
                                {
                                    productId = model.Product.id,
                                    image = @"/Media/products/" + item.FileName,
                                    thumbnil = @"/Media/products/Thumbnil/" + item.FileName,
                                    mediumImage = @"/Media/products/medium/" + item.FileName,
                                };

                                if (db.blmore.Add(more))
                                {
                                    //More Master image
                                    string pathMoreMaster = Server.MapPath("~") + "Media\\products\\" + item.FileName;

                                    // item.InputStream.ResizeMasterImage(900, 900, pathMoreMaster, background); //More Thumbnil image

                                    item.SaveAs(pathMoreMaster);

                                    string pathMoreThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + item.FileName;
                                    item.InputStream.ResizeImage(180, 180, pathMoreThumbnil);

                                    //medium image
                                    string pathMoremedium = Server.MapPath("~") + "Media\\products\\medium\\" + item.FileName;
                                    item.InputStream.ResizeImage(400, 400, pathMoremedium);

                                }
                            }

                        //Downloads
                        Index = 0;
                        if (Files != null && Files[0] != null)
                            foreach (var itemdown in Files)
                            {
                                tblProductDownload down = new tblProductDownload
                                {
                                    productId = db.blProduct.Select().OrderByDescending(p => p.id).First().id,
                                    title = DownloadsTitle[Index],
                                    link = @"/Media/Files/" + itemdown.FileName
                                };

                                if (db.blDownload.Add(down))
                                {
                                    itemdown.SaveAs(Server.MapPath("~") + "Media\\Files\\" + itemdown.FileName);
                                }
                                Index++;
                            }

                        Index = 0;
                        if (Videos != null && Videos[0] != null)
                            foreach (var itemdown in Videos)
                            {
                                tblProductVideo video = new tblProductVideo
                                {
                                    ProductId = db.blProduct.Select().OrderByDescending(p => p.id).First().id,
                                    Title = VideosTitle[Index],
                                    Link = @"/Media/Video/" + itemdown.FileName
                                };

                                if (db.blVideo.Add(video))
                                {
                                    itemdown.SaveAs(Server.MapPath("~") + "Media\\Video\\" + itemdown.FileName);
                                }
                                Index++;
                            }

                        return MessageBox.Show("ثبت محصول با موفقیت انجام شد", MessageType.Success);
                    }
                    catch (Exception err)
                    {
                        return MessageBox.Show(err.Message, MessageType.Error);
                    }
                }
                else
                {
                    return MessageBox.Show("ثبت اطلاعات ناموفق بود!", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }


        [HttpPost]
        public ActionResult ChangeProductStatus()
        {
            try
            {
                int id = Convert.ToInt32(Request.Form["id"]);

                int st = Convert.ToInt32(Request.Form["val"]);

                var p = db.blProduct.Find(id);

                p.published = st == 1 ? true : false;

                db.blProduct.Save();

                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SortProduct()
        {
            try
            {
                string itemsIds = Request.Form["itemsId"];
                string[] Ids = itemsIds.Remove(0, 1).Split(',');

                for (int i = 0; i < Ids.Length; i++)
                {
                    string[] items = Ids[i].Split('-');

                    int id = items[0].ToInt32();
                    int value = items[1].ToInt32();

                    var p = db.blProduct.Single(c => c.id == id);

                    p.ExtraCats = value;

                    db.blProduct.Save();
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult getMore(int id)
        {
            var find = db.blProduct.Single(c => c.id == id);

            return Json(null);
        }

        #endregion

        #region News
        public ActionResult NewsGroupsIndex()
        {
            var lang = Request.Cookies["adminLang_"].Value;
            return View(db.blNewsGroup.Where(c => c.lang == lang));
        }

        public ActionResult NewsGroupsCreate()
        {
            return View();
        }

        [HttpPost]
        public ActionResult NewsGroupsCreate(tblNewsGroup entity)
        {
            if (ModelState.IsValid)
            {
                entity.lang = Request.Cookies["adminLang_"].Value;
                if (db.blNewsGroup.Add(entity))
                {
                    return MessageBox.Show("اطلاعات با موفقیت ثبت شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ثبت اطلاعات", MessageType.Error);
                }

            }
            else
            {
                return MessageBox.Show("عنوان را وارد کنید", MessageType.Success);
            }
        }

        public ActionResult EditNewsGroup(int id)
        {
            return View(db.blNewsGroup.Find(id));
        }

        [HttpPost]

        public ActionResult EditNewsGroup(tblNewsGroup entity)
        {
            if (ModelState.IsValid)
            {
                if (db.blNewsGroup.Update(entity))
                {
                    return MessageBox.Show("اطلاعات با موفقیت ویرایش شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ویرایش اطلاعات", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show("عنوان را وارد کنید", MessageType.Success);
            }
        }

        public ActionResult DeleteNewsGroup(int id)
        {
            return View(db.blNewsGroup.Find(id));
        }



        [HttpPost]
        public ActionResult DeleteNewsGroup(tblNewsGroup entity, int id)
        {
            if (db.blNewsGroup.Delete(db.blNewsGroup.Find(id)))
            {
                return MessageBox.Show("اطلاعات با موفقیت حذف شد", MessageType.Success);
            }
            else
            {
                return MessageBox.Show("خطا در حذف اطلاعات", MessageType.Error);
            }
        }

        public ActionResult NewsIndex(int ItemYear = 0, int page = 1, int PageItemCount = 20, string SearchText = null, string GroupId = null, string PublishStat = null, int ContentType = 0)
        {
            var lang = Request.Cookies["adminLang_"].Value;

            var news = db.blNews.Where(c => c.lang == lang);

            if (ContentType != 0)
            {
                news = news.Where(c => c.type == ContentType);
            }

            if (ItemYear != 0)
            {
                news = news.Where(c => c.year == ItemYear);
            }

            ViewData["Year"] = ItemYear;
            ViewData["PageItemCount"] = PageItemCount;
            ViewData["GroupId"] = GroupId;
            ViewData["ContentType"] = ContentType;

            int totalItemCount = news.Count();
            if (!string.IsNullOrEmpty(SearchText))
            {
                news = news.Where(c => c.title.Contains(SearchText));
            }

            if (!string.IsNullOrEmpty(GroupId) && GroupId != "0")
            {
                var ID = Convert.ToInt32(GroupId);
                news = news.Where(c => c.GroupId == (int)ID);
            }
            if (PublishStat == "on")
            {
                news = news.Where(c => c.isPublish == true);
            }

            ShowViewModels model = new ShowViewModels();
            model.CurrentPage = page;
            model.Newses = news.OrderByDescending(p => p.id).Skip((page - 1) * PageItemCount).Take(PageItemCount).ToList();
            model.NewsGroups = db.blNewsGroup.Select();
            model.TotalItemCount = totalItemCount;
            model.TotalItemInPage = PageItemCount;
            model.Action = "NewsIndex";
            model.Controller = "Admin";
            model.Viewer = "NewsList";

            return View(model);


        }

        public async Task<ActionResult> NewsCreate()
        {
            NewsViewModel model = new NewsViewModel();

            var lang = Request.Cookies["adminLang_"].Value;

            model.NewsGroups = db.blNewsGroup.Where(c => c.lang == lang);
            model.Authores = await db.blAuthor.SelectAsync();
            return View(model);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult NewsCreate(NewsViewModel entity, HttpPostedFileBase mainImage)
        {
            if (ModelState.IsValid)
            {
                if (entity.News.date == null)
                {
                    return MessageBox.Show("تاریخ انتخاب نشده است", MessageType.Error);
                }
                string Name = Guid.NewGuid().ToString();
                string extention = string.Empty;
                string fileName = string.Empty;

                if (mainImage != null)
                {
                    extention = Path.GetExtension(mainImage.FileName);
                    fileName = Name + extention;

                    entity.News.mainImage = @"/Media/News/" + fileName;
                    entity.News.thumbnil = @"/Media/News/Thumbnil/" + fileName;
                }
                else
                {
                    return MessageBox.Show("تصویر خبر انتخاب نشده است!", MessageType.Error);
                }

                DateTime dt = entity.News.date.ToMiladi();
                PersianCalendar pc = new PersianCalendar();

                entity.News.year = pc.GetYear(dt);

                entity.News.aliasName = entity.News.title.Replace(" ", "-");
                entity.News.lang = Request.Cookies["adminLang_"].Value;
                entity.News.visited = 0;

                if (db.blNews.Single(c => c.aliasName == entity.News.aliasName) != null)
                {
                    return MessageBox.Show("عنوان وارد شده تکراری می باشد", MessageType.Error);
                }
                if (db.blNews.Add(entity.News))
                {
                    //Master image
                    string pathMoreMaster = Server.MapPath("~") + "Media\\News\\" + fileName;
                    mainImage.InputStream.ResizeImage(900, 500, pathMoreMaster);

                    //Thumbnil image
                    string pathMoreThumbnil = Server.MapPath("~") + "Media\\News\\Thumbnil\\" + fileName;
                    mainImage.InputStream.ResizeImage(250, 200, pathMoreThumbnil);

                    return MessageBox.Show("اطلاعات با موفقیت ثبت شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ثبت اطلاعات", MessageType.Error);
                }

            }
            else
            {
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }

        public async Task<ActionResult> NewsEdit(int Id)
        {
            NewsViewModel model = new NewsViewModel();

            model.NewsGroups = db.blNewsGroup.Select();//selsct groups
            model.News = db.blNews.Find(Id);//find news by id
            model.Authores = await db.blAuthor.SelectAsync();//author list
            var dt = model.News.date.ToMiladi().ToPersianDate();
            model.NewsMoreImages = db.blNewsMoreImage.Where(c => c.pid == Id);
            model.Day = dt.Day;//get Day
            model.Month = dt.Month;// get Month
            model.Year = (int)model.News.year;//get Year
            return View(model);
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult NewsEdit(string Id, NewsViewModel entity, HttpPostedFileBase mainImage, List<HttpPostedFileBase> moreImage)
        {
            if (ModelState.IsValid)
            {
                string Name = Guid.NewGuid().ToString();
                string extention = string.Empty;
                string fileName = string.Empty;

                if (mainImage != null)
                {
                    extention = Path.GetExtension(mainImage.FileName);
                    fileName = Name + extention;

                    entity.News.mainImage = @"/Media/News/" + fileName;

                    entity.News.thumbnil = @"/Media/News/Thumbnil/" + fileName;
                }

                DateTime dt = entity.News.date.ToMiladi().Date;

                PersianCalendar pc = new PersianCalendar();

                entity.News.year = pc.GetYear(dt);

                entity.News.aliasName = entity.News.title.Replace(" ", "-");
                if (db.blNews.Update(entity.News))
                {
                    if (mainImage != null)
                    {
                        //Master image
                        string pathMoreMaster = Server.MapPath("~") + "Media\\News\\" + fileName;
                        mainImage.InputStream.ResizeImage(900, 500, pathMoreMaster);

                        //Thumbnil image
                        string pathMoreThumbnil = Server.MapPath("~") + "Media\\News\\Thumbnil\\" + fileName;
                        mainImage.InputStream.ResizeImage(250, 200, pathMoreThumbnil/*, Utilty.ImageComperssion.Normal*/);
                    }
                    if (moreImage != null && moreImage.Count != 0)
                        foreach (var item in moreImage)
                        {

                            string _Name = Guid.NewGuid().ToString();
                            string _extention = string.Empty;
                            string _fileName = string.Empty;

                            _extention = Path.GetExtension(item.FileName);
                            _fileName = _Name + _extention;


                            tblNewsImage obj_more = new tblNewsImage
                            {
                                pid = entity.News.id,
                                type = entity.News.type,
                                srcimage = @"/Media/News/" + _fileName,
                                thumbnile = @"/Media/News/Thumbnil/" + _fileName

                            };

                            if (db.blNewsMoreImage.Add(obj_more))
                            {
                                //Master image
                                string pathMoreMaster = Server.MapPath("~") + "Media\\News\\" + _fileName;
                                item.InputStream.ResizeImage(900, 500, pathMoreMaster);

                                //Thumbnil image
                                string pathMoreThumbnil = Server.MapPath("~") + "Media\\News\\Thumbnil\\" + _fileName;
                                item.InputStream.ResizeImage(150, 83, pathMoreThumbnil);

                            }
                        }
                    return MessageBox.Show("اطلاعات با موفقیت ویرایش شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ویرایش اطلاعات", MessageType.Error);
                }

            }
            else
            {
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Warning);
            }
        }

        [HttpPost]
        public bool DeleteNewsMoreImage()
        {
            int Id = Convert.ToInt32(Request.Form["Id"]);
            var getItem = db.blNewsMoreImage.Find(Id);
            if (db.blNewsMoreImage.Delete(getItem))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public ActionResult DeleteNews(int Id)
        {
            return View(db.blNews.Find(Id));
        }
        [HttpPost]
        public ActionResult DeleteNews(int Id, tblNew model)
        {
            db.blNews.Delete(Id);
            return RedirectToAction("NewsIndex");
        }
        #endregion

        #region Comments
        public async Task<ActionResult> UserComments(int page = 1, int PageItemCount = 10, string SearchText = null, int GroupId = 0, string PublishState = "")
        {
            var news = await db.blComments.SelectAsync();

            if (GroupId != 0)
            {
                news = news.Where(c => c.ItemType == GroupId).ToList();
            }
            if (!string.IsNullOrEmpty(SearchText))
            {
                news = news.Where(c => c.ItemTitle.Contains(SearchText)).ToList();
            }

            if (PublishState != "")
            {
                bool published = Convert.ToBoolean(PublishState);
                news = news.Where(c => c.Published == published).ToList();
            }

            int totalItemCount = news.Count();
            ShowViewModels model = new ShowViewModels();
            model.CurrentPage = page;
            model.Comments = news.OrderByDescending(p => p.Id).Skip((page - 1) * PageItemCount).Take(PageItemCount).ToList();
            model.TotalItemCount = totalItemCount;
            model.TotalItemInPage = PageItemCount;
            model.Action = "UserComments";
            model.Controller = "Admin";
            model.Viewer = "CommentsList";

            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> ChangeCommentState(int Id, bool Type)
        {
            var obj = await db.blComments.FindAsync(Id);
            if (Type)
            {
                obj.Published = true;
            }
            else
            {
                obj.Published = false;
            }
            if (await db.blComments.SaveAsync())
            {
                return Json(new JsonData
                {
                    Html = "",
                    Success = true,
                    Script = MessageBox.Show("با موفقیت ثبت شد", MessageType.Success).Script

                });
            }
            else
            {
                return Json(new JsonData
                {
                    Html = "",
                    Success = false,
                    Script = MessageBox.Show("خطایی رخ داده است", MessageType.Error).Script

                });
            }
        }

        public async Task<ActionResult> CommentsDetails(int Id)
        {
            return View(await db.blComments.FindAsync(Id));
        }

        public async Task<ActionResult> CommentsDelete(int Id)
        {
            return View(await db.blComments.FindAsync(Id));
        }
        [HttpPost]
        public async Task<ActionResult> CommentsDelete(tblComment model, int Id)
        {
            var obj = await db.blComments.FindAsync(Id);
            if (await db.blComments.DeleteAsync(obj))
            {
                return RedirectToAction("UserComments");
            }
            else
            {

            }
            return View(obj);
        }

        public async Task<ActionResult> CommentsEdit(int Id)
        {
            return View(await db.blComments.FindAsync(Id));
        }
        [HttpPost]
        [AjaxOnly]
        public async Task<ActionResult> CommentsEdit(tblComment model, int Id)
        {

            var obj = await db.blComments.FindAsync(Id);

            obj.ItemComment = model.ItemComment;

            var result = await db.blComments.SaveAsync();


            if (result)
            {
                return MessageBox.Show("ویرایش نظر انجام شد", MessageType.Success);
            }
            else
            {
                return MessageBox.Show("خطایی رخ داده است", MessageType.Error);
            }
            //else
            //{
            //    return MessageBox.Show("ویرایشی انجام نشده است", MessageType.Information);
            //}

        }

        [HttpPost]
        public ActionResult UpdateComment()
        {
            try
            {
                int id = Convert.ToInt32(Request.Form["id"]);

                int st = Convert.ToInt32(Request.Form["val"]);

                var p = db.blComments.Find(id);

                p.Published = st == 1 ? true : false;

                db.blComments.Save();

                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Employee

        public ActionResult EmployeeDesc()
        {
            return View(db.blEmpDesc.Select());
        }

        public ActionResult CreateEmployeeDesc()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> CreateEmployeeDesc(tblEmployeeDesc model)
        {
            if (ModelState.IsValid)
            {

                if (await db.blEmpDesc.AddAsync(model))
                {
                    return MessageBox.Show("ثبت اطلاعات با موفقیت انجام شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ثبت اطلاعات", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show("خطا در مقادیر وارد شده", MessageType.Warning);
            }

        }

        public ActionResult EditEmployeeDesc(int Id)
        {
            return View(db.blEmpDesc.Find(Id));
        }
        [HttpPost]
        public async Task<ActionResult> EditEmployeeDesc(tblEmployeeDesc model)
        {
            if (ModelState.IsValid)
            {
                if (await db.blEmpDesc.UpdateAsync(model))
                {
                    return MessageBox.Show("ویرایش اطلاعات با موفقیت انجام شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ویرایش اطلاعات", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show("خطا در مقادیر وارد شده", MessageType.Warning);
            }

        }

        public ActionResult DeleteEmployeeDesc(int Id)
        {
            return View(db.blEmpDesc.Find(Id));
        }
        [HttpPost]
        public async Task<ActionResult> DeleteEmployeeDesc(tblEmployeeDesc model, int Id)
        {
            if (await db.blEmpDesc.DeleteAsync(db.blEmpDesc.Find(Id)))
            {
                return MessageBox.Show("حذف اطلاعات با موفقیت انجام شد", MessageType.Success);
            }
            else
            {
                return MessageBox.Show("خطا در حذف اطلاعات", MessageType.Error);
            }

        }

        #endregion

        #region Projects


        public ActionResult ProjectGroup()
        {
            return View(db.blProjectGroup.Select());
        }

        public ActionResult CreateProjectGroup()
        {
            return View();
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult CreateProjectGroup(tblProjectsGroup model, HttpPostedFileBase img)
        {
            if (ModelState.IsValid)
            {
                if (img != null)
                    model.img = @"/Media/Projects/" + img.FileName;

                if (db.blProjectGroup.Add(model))
                {
                    string Image = Server.MapPath("~") + "Media\\Projects\\" + img.FileName;
                    img.InputStream.ResizeImage(128, 128, Image);

                    return MessageBox.Show("ثبت اطلاعات با موفقیت انجام شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ثبت اطلاعات", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show("خطا در مقادیر وارد شده", MessageType.Warning);
            }

        }

        public ActionResult EditProjectGroup(int Id)
        {
            return View(db.blProjectGroup.Find(Id));
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult EditProjectGroup(tblProjectsGroup model, HttpPostedFileBase img)
        {
            if (ModelState.IsValid)
            {
                if (img != null)
                    model.img = @"/Media/Projects/" + img.FileName;

                if (db.blProjectGroup.Update(model))
                {

                    string Image = Server.MapPath("~") + "Media\\Projects\\" + img.FileName;
                    img.InputStream.ResizeImage(128, 128, Image);


                    return MessageBox.Show("ویرایش اطلاعات با موفقیت انجام شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ویرایش اطلاعات", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show("خطا در مقادیر وارد شده", MessageType.Warning);
            }

        }

        public ActionResult DeleteProjectGroup(int Id)
        {
            return View(db.blProjectGroup.Find(Id));
        }
        [HttpPost]
        public ActionResult DeleteProjectGroup(tblProjectsGroup model, int Id)
        {
            if (db.blProjectGroup.Delete(db.blProjectGroup.Find(Id)))
            {
                return MessageBox.Show("حذف اطلاعات با موفقیت انجام شد", MessageType.Success);
            }
            else
            {
                return MessageBox.Show("خطا در حذف اطلاعات", MessageType.Error);
            }

        }

        public ActionResult ProjectDeitales(int Id)
        {
            var model = new tblProject();

            var find = db.blProject.Select().LastOrDefault();

            if (find != null)
                model = find;

            model.tblProjectsGroup = db.blProjectGroup.Find(Id);

            return View(model);
        }
        [HttpPost]

        public ActionResult ProjectDeitales(tblProject model)
        {
            if (ModelState.IsValid)
            {
                if (model.Id == 0)
                {
                    var find = db.blProject.Select().LastOrDefault();
                    if (find == null)
                    {
                        model.Id = 1;
                    }
                    else
                    {
                        model.Id = ++find.Id;
                    }

                    if (db.blProject.Add(model))
                    {
                        return RedirectToAction("ProjectGroup");
                    }
                }
                else
                {
                    if (db.blProject.Update(model))
                    {
                        return RedirectToAction("ProjectGroup");
                    }
                }

            }
            return View(model);
        }
        #endregion

        #region Qustion

        public ActionResult Questions(int page = 1, int PageItemCount = 20, string StrSearch = null)
        {
            ShowViewModels model = new ShowViewModels();
            var QuestionList = db.blQuestion.Select();

            if (!string.IsNullOrEmpty(StrSearch))
            {
                QuestionList = QuestionList.Where(c => c.Qustion.Contains(StrSearch.Trim()));
            }
            model.CurrentPage = page;
            model.ServiceQuestions = QuestionList.OrderByDescending(p => p.Id).Skip((page - 1) * PageItemCount).Take(PageItemCount).ToList();
            model.TotalItemCount = QuestionList.Count();
            model.TotalItemInPage = PageItemCount;
            model.Action = "Questions";
            model.Controller = "Admin";
            model.Viewer = "QustionIndex";

            return View(model);
        }

        public ActionResult CreateQuestions()
        {
            return View();
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult CreateQuestions(tblServiceQustion model)
        {
            if (ModelState.IsValid)
            {
                if (db.blQuestion.Add(model))
                {
                    return MessageBox.Show("ثبت اطلاعات با موفقیت انجام شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ثبت اطلاعات", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show("خطا در مقادیر وارد شده", MessageType.Error);
            }

        }

        public ActionResult EditQuestions(int Id)
        {
            return View(db.blQuestion.Find(Id));
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult EditQuestions(tblServiceQustion model)
        {
            if (ModelState.IsValid)
            {
                if (db.blQuestion.Update(model))
                {
                    return MessageBox.Show("ویرایش اطلاعات با موفقیت انجام شد", MessageType.Success);
                }
                else
                {
                    return MessageBox.Show("خطا در ویرایش اطلاعات", MessageType.Error);
                }
            }
            else
            {
                return MessageBox.Show("خطا در مقادیر وارد شده", MessageType.Warning);
            }

        }

        public ActionResult DeleteQuestions(int Id)
        {
            return View(db.blQuestion.Find(Id));
        }
        [HttpPost]
        [AjaxOnly]
        public ActionResult DeleteQuestions(tblServiceQustion model, int Id)
        {
            if (db.blQuestion.Delete(db.blQuestion.Find(Id)))
            {
                return MessageBox.Show("حذف اطلاعات با موفقیت انجام شد", MessageType.Success);
            }
            else
            {
                return MessageBox.Show("خطا در حذف اطلاعات", MessageType.Error);
            }

        }

        #endregion

        #region Setting
        public ActionResult Setting()
        {
            var Info = db.blSetting.Select().FirstOrDefault();

            if (Info != null)
            {
                return View(Info);
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult Setting(tblSetting Model, HttpPostedFileBase Logo, List<HttpPostedFileBase> files)
        {

            #region Pictures

            //Logo
            if (Logo != null)
            {
                Model.Logo = @"/Content/Media/" + Logo.FileName;
            }

            //Pictures

            if (files[0] != null)
            {
                Model.Picture1 = @"/Content/Media/Slideshow/" + files[0].FileName;
            }

            if (files[1] != null)
            {
                Model.Picture2 = @"/Content/Media/Slideshow/" + files[1].FileName;
            }

            if (files[2] != null)
            {
                Model.Picture3 = @"/Content/Media/Slideshow/" + files[2].FileName;
            }

            if (files[3] != null)
            {
                Model.Picture4 = @"/Content/Media/Slideshow/" + files[3].FileName;
            }

            if (files[4] != null)
            {
                Model.Picture5 = @"/Content/Media/Slideshow/" + files[4].FileName;
            }

            #endregion

            if (db.blSetting.Select().Count() == 0)
            {
                if (db.blSetting.Add(Model))
                {
                    #region AddPictuers

                    if (Logo != null)
                    {
                        string path = Server.MapPath("~") + "Media\\" + Logo.FileName;
                        Logo.InputStream.ResizeImage(200, 200, path, Utilty.ImageComperssion.Normal);
                    }

                    if (files[0] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[0].FileName;
                        files[0].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    if (files[1] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[1].FileName;
                        files[1].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    if (files[2] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[2].FileName;
                        files[2].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    if (files[3] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[3].FileName;
                        files[3].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    if (files[4] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[4].FileName;
                        files[4].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    #endregion

                    ViewData["Message"] = "1";
                }
                else
                {
                    ViewData["Message"] = "0";
                }
            }
            else
            {
                if (db.blSetting.Update(Model))
                {
                    #region UpdatePictures

                    if (Logo != null)
                    {
                        string path = Server.MapPath("~") + "Media\\" + Logo.FileName;
                        Logo.InputStream.ResizeImage(200, 200, path, Utilty.ImageComperssion.Normal);
                    }

                    if (files[0] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[0].FileName;
                        files[0].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    if (files[1] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[1].FileName;
                        files[1].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    if (files[2] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[2].FileName;
                        files[2].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    if (files[3] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[3].FileName;
                        files[3].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    if (files[4] != null)
                    {
                        string path = Server.MapPath("~") + "Media\\Slideshow\\" + files[4].FileName;
                        files[4].InputStream.ResizeImage(1000, 300, path, Utilty.ImageComperssion.Normal);

                    }
                    #endregion

                    ViewData["Message"] = "1";
                }
                else
                {
                    ViewData["Message"] = "0";
                }
            }
            var Info = db.blSetting.Select().First();

            if (Info != null)
            {
                return View(Info);
            }
            else
            {
                return View();
            }
        }

        #endregion

        #region Upload

        public ActionResult FileManager()
        {
            return View();
        }

        #endregion

        #region Slideshow

        public ActionResult Slideshow()
        {
            return View();
        }
        public ActionResult NewSlideshow()
        {
            var lang = Request.Cookies["adminLang_"].Value;
            var model = new SlideshowViewModel();
            model.ProductCategory = db.blproductCategory.Where(c => c.lang == lang);
            return View(model);
        }
        [HttpPost]
        public ActionResult NewSlideshow(SlideshowViewModel model, HttpPostedFileBase Image, HttpPostedFileBase Icon)
        {
            model.ProductCategory = db.blproductCategory.Select();

            if (Image != null)
            {
                model.MainSlideShow.Image = @"/Parallex/images/" + Image.FileName;
            }
            if (Icon != null)
            {
                model.MainSlideShow.Icon = @"/Parallex/images/main/" + TempData["lang"].ToString() + "/" + Icon.FileName;
            }
            var cetegory = db.blproductCategory.Single(c => c.fid == model.MainSlideShow.CategoryId);

            ViewData["selectedid"] = model.MainSlideShow.CategoryId;

            model.MainSlideShow.Url = "/Products/Category/" + cetegory.aliasname;

            model.MainSlideShow.lang = Request.Cookies["adminLang_"].Value;

            if (db.blMainSlideShow.Add(model.MainSlideShow))
            {
                Image.SaveAs(Server.MapPath("~") + "\\Parallex\\images\\" + Image.FileName);
                Icon.SaveAs(Server.MapPath("~") + "\\Parallex\\images\\main\\" + TempData["lang"].ToString() + "\\" + Icon.FileName);
                ViewBag.Message = "ثبت با موفقیت انجام شد";
            }
            else
            {
                ViewBag.Message = "ثبت ناموفق";
            }
            return View(model);
        }
        #endregion

        
    }
}

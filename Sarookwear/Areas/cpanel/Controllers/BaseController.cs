using Microsoft.AspNet.Identity;
using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Areas.Mobile.Services;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    [Authorize(Roles = "SupperAdmin,Manager")]
    public class BaseController : Controller
    {
        public ApplicationDbContext db;
        private readonly ISettingService settingService;

        public string ResultValue;
        public int _Lang { get; set; }
        public string _userId { get; set; }
        public int CompanyId { get; set; }

        private MemoryCache _cache = MemoryCache.Default;
        private readonly string SettingCachKey = "Setting";

        public BaseController()
        {
            db = new ApplicationDbContext();
            this.settingService = new SettingService();
        }
        public ApplicationUser GetUser
        {
            get
            {
                return db.Users.Find(User.Identity.GetUserId());
            }
        }

        public string GetUserId()
        {
            return User.Identity.GetUserId();
        }

        public string GetLanguageId()
        {
            if (Request.Cookies["LanguageId"] != null)
                return Request.Cookies["LanguageId"].Value;
            return "fa";
        }

        private IList<tblProductCategory> allParentsList = new List<tblProductCategory>();
        public string AllParents(int id)
        {
            var find = db.ProductCategories.Find(id);

            while ((find.fpid != null))
            {
                allParentsList.Add(find);
                find = db.ProductCategories.Find(find.fpid);
            }

            return string.Join(",", allParentsList.Select(c => c.fid));
        }
        public ActionResult SetLanguage(string id = "fa")
        {
            Response.Cookies["LanguageId"].Value = id;
            return Json(true);
        }

        public PagingItem GetPageItems(int ListCount, int page_size, int page)
        {
            var obj = new PagingItem();
            obj.TotalItems = ListCount;
            obj.PageNumbers = Math.Ceiling((decimal)ListCount / (decimal)page_size).ToInt32();
            obj.Start = ((page - 1) * page_size) == 0 ? 0 : ((page - 1) * page_size);
            obj.End = (page * page_size) > ListCount ? ListCount : (page * page_size);
            obj.CurrentPage = page;
            return obj;
        }

        public tblSetting Setting
        {
            get
            {
                return settingService.GetSetting();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }

        public ActionResult DBSave()
        {
            try
            {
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
            catch (Exception err)
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                });
            }
        }
        ~BaseController()
        {
            db.Dispose();
        }
    }
}

public static class _App
{
    public static string Version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString(2);
    public static string LockSerial { get; set; }
    public static int CompanyId { get; set; }
    public static string UserId { get; set; }

    public static ApplicationDbContext db = new ApplicationDbContext();

}
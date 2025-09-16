using Microsoft.AspNet.Identity;
using Sarookwear.App_Start;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Areas.Mobile.Services;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.shop.Controllers
{
    public class BaseController : Controller
    {
        private readonly ISettingService settingService;
        public ApplicationDbContext db;
        public string ResultValue;
        public List<tblProduct> ProductsList { get; set; }
        public List<tblProduct> ModelList;
        public string _Lang { get; set; }
        public string _userId { get; set; }
        public int CompanyId { get; set; }

        private MemoryCache _cache = MemoryCache.Default;
        private readonly string SettingCachKey = "Setting";


        public InMemoryCache cacheProvider { get; set; }
        public BaseController()
        {
            db = new ApplicationDbContext();
            cacheProvider = new InMemoryCache();
            GetLanguageId();

            this.settingService = new SettingService();
        }

        public ApplicationUser GetCurrentUser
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
        public void GetLanguageId()
        {
            _Lang = Thread.CurrentThread.CurrentCulture.Parent.Name;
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

        public tblSetting Setting
        {
            get
            {
                var getSettingValue = _cache.Get(SettingCachKey);
                if (getSettingValue != null)
                {
                    return getSettingValue as tblSetting;
                }
                else
                {
                    var setting = settingService.GetSetting();
                    _cache.Add(SettingCachKey, setting, DateTimeOffset.UtcNow.AddDays(1));

                    return setting;
                }
            }
        }

    }
}
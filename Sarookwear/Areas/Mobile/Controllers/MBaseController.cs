using Microsoft.AspNet.Identity;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Areas.Mobile.Services;
using Sarookwear.Models.DBModels;
using System;
using System.Runtime.Caching;
using System.Web.Mvc;

namespace Sarookwear.Areas.Mobile.Controllers
{
    public class MBaseController : Controller
    {
        private readonly ISettingService settingService;
        protected readonly IUserService  _userService;

        private MemoryCache _cache = MemoryCache.Default;
        private readonly string SettingCachKey = "Setting";

        public MBaseController()
        {
            this.settingService = new SettingService();
            _userService = new UserService();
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

        public bool IsDevelopment
        {
            get
            {
                return Environment.MachineName == "DESKTOP-56TGDAN";
            }
        }

        public bool IsProduction
        {
            get
            {
                return Environment.MachineName != "DESKTOP-56TGDAN";
            }
        }

        public ApplicationUser Account
        {
            get
            {
                return _userService.GetUserById(User.Identity.GetUserId());
            }
        }


        public new JsonResult IResponse(object result = null)
        {
            return Json(new
            {
                IsSuccess = true,
                Result = result
            });
        }

        public new JsonResult IResponse(string errorMessage, string errorCode = null)
        {
            return Json(new
            {
                IsSuccess = false,
                ErrorMessage = errorMessage,
                ErrorCode = errorCode
            });
        }
    }
}
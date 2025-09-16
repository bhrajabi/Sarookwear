using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Sarookwear.Areas.Mobile.DTO;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Areas.Mobile.Services;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.Mobile.Controllers
{
    [Authorize]
    public class MAccountController : MBaseController
    {
        private readonly IUserService userService;
        private readonly ISmsService smsService;


        private ApplicationSignInManager _signInManager;

        private ApplicationUserManager _userManager;

        public MAccountController()
        {
            this.userService = new UserService();
            smsService = new SmsService();
        }

        public MAccountController(ApplicationSignInManager signInManager, ApplicationUserManager userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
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


        [Route("account/request-verify-code")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> RequestVerifyCode([System.Web.Http.FromBody] VerifyCodeRequestDTO model)
        {
            if (!IsValidCaptcha(model.Captcha)) return IResponse(Messages.InvalidCaptcha);

            var Code = Common.GenerateVerificationCode(5);
            var Key = Common.GenerateTimeStampKey(model.PhoneNumber + "-" + Code, 2);
            await smsService.SendOTP(model.PhoneNumber, Code);
            var result = new
            {
                MaskedPhoneNumber = MaskPhoneNumber(model.PhoneNumber),
                PhoneNumber = model.PhoneNumber.Encrypt(),
                Expiry = 120,
                Key,
            };

            return IResponse(result);
        }

        [Route("account/verify-code")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> VerifyCode([System.Web.Http.FromBody] VerifyCodeDTO model)
        {
            var phoneNumber = model.PhoneNumber.Decrypt();

            if (!IsValidKey(phoneNumber + "-" + model.Code, model.Key)) return IResponse(Messages.InvalidUserOrVerificationCode);

            var user = userService.GetUser(phoneNumber);

            if (user != null) await userService.Login(user,SignInManager, phoneNumber);
            else await userService.Register(UserManager, SignInManager, phoneNumber);

            return IResponse();
        }

        public ActionResult UserProfile()
        {
            var user = userService.GetUserById(User.Identity.GetUserId());
            var user_model = new UserDTO
            {
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Proviance = user.Proviance,
                City = user.City,
                PostalCode = user.PostalCode,
                Address = user.Address
            };
            return View(user_model);
        }

        [HttpPost]
        [Route("account/update-profile")]
        public JsonResult UserProfile(UserDTO model)
        {
            var user = new UserView();
            if (!ModelState.IsValid) return IResponse(Messages.InvalidData);

            user.UserName = User.Identity.Name;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.Proviance = model.Proviance;
            user.City = model.City;
            user.PostalCode = model.PostalCode;
            user.Address = model.Address;

            userService.UpdateUser(user);

            return IResponse();
        }

        public ActionResult UserInfo()
        {
            return View();
        }

        public ActionResult UserOrders()
        {
            var model = userService.UserOrders(Account.UserName);

            return View(model);
        }

        public ActionResult Tikets()
        {
            var model = userService.UserOrders(Account.UserName);

            return View(model);
        }

        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return Redirect("/mobile");
        }

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        private bool IsValidKey(string data, string key)
        {
            return Common.IsValidTimeStampKey(data, key);
        }

        private bool IsValidCaptcha(string captcha)
        {
            var captchas = new List<string>();

            foreach (string key in Session.Keys)
            {
                if (key.StartsWith("CaptchaResult_"))
                {
                    captchas.Add(Session[key].ToString());
                }
            }

            return captchas.Any(x => x == captcha);
        }

        private static string MaskPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length < 8)
            {
                phoneNumber = "09" + DateTime.Now.Ticks.ToString();
                if (phoneNumber.Length > 11) phoneNumber = phoneNumber.Substring(0, 15);
            }
            var mask = new char[phoneNumber.Length];
            for (int i = 0; i < mask.Length; i++)
            {
                mask[i] = i > 1 && i < mask.Length - 2 ? 'X' : phoneNumber[i];
            }
            return new string(mask);
        }
    }
}
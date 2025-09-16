using Sarookwear.Models.DBModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DataType = System.ComponentModel.DataAnnotations.DataType;

namespace Sarookwear.Models.ViewModels {
    public class ExternalLoginConfirmationViewModel {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class ExternalLoginListViewModel {
        public string ReturnUrl { get; set; }
    }

    public class SendCodeViewModel {
        public string SelectedProvider { get; set; }
        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }
        public string ReturnUrl { get; set; }
        public bool RememberMe { get; set; }
    }

    public class VerifyCodeViewModel {
        [Required]
        public string Provider { get; set; }

        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }
        public string ReturnUrl { get; set; }

        [Display(Name = "Remember this browser?")]
        public bool RememberBrowser { get; set; }

        public bool RememberMe { get; set; }
    }

    public class ForgotViewModel {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class LoginViewModel {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required]
        public bool AgreeToTermsAndConditions { get; set; }
    }

    public class AddUserViewModel {
        public AddUserViewModel() {
            //UsersInfos = new List<TUsersInfo>();
        }
        public string Id { get; set; }
        [Required]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "کلمه عبور")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه عبور")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required]
        [Display(Name = "نام")]
        public string FirstName { get; set; }
        [Required]
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }

        [Required]
        [Phone]
        [Display(Name = "شماره تماس")]
        public string PhoneNumber { get; set; }

        [StringLength(15)]
        [Display(Name = "شماره ملی")]
        public string Identity { get; set; }

        [StringLength(15)]
        [Display(Name = "شماره موبایل")]
        public string MobileNumber { get; set; }

        public string RoleId { get; set; }

        [Display(Name = "فعال سازی")]
        public bool EmailConfirmed { get; set; }

        public bool IsShopingUser { get; set; }



        //public List<TUsersInfo> UsersInfos { get; set; }

    }

    public class ResetPasswordViewModel {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }

    public class ForgotPasswordViewModel {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class Role {
        public int Id { get; set; }
        public string RoleName { get; set; }
    }

    public class UsersRoles {
        public int Id { get; set; }
        public string RoleName { get; set; }
        public string UserName { get; set; }
    }
    public class ResetPassword
    {
        [Required(ErrorMessage ="کلمه عبور نمیتواند خالی بماند",AllowEmptyStrings =false)]
        [StringLength(100, ErrorMessage = "طول کلمه بور میبایست 6 کاراکتر باشد", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه عبور")]
        [Compare("Password", ErrorMessage = "کلمه عبور و تکرار یکسان نیست")]
        public string Confirm { get; set; }

        [Required]
        public string UserId { get; set; }
        [Required(ErrorMessage = "کد اعتبار سنجی نمیتواند خالی بماند", AllowEmptyStrings = false)]
        public string Code { get; set; }
    }
    public class ChangePassword
    {
        [Required(ErrorMessage = "کد اعتبار سنجی نمیتواند خالی بماند", AllowEmptyStrings = false)]
        public string Code { get; set; }

        [Required(ErrorMessage = "کلمه عبور نمیتواند خالی بماند", AllowEmptyStrings = false)]
        [StringLength(100, ErrorMessage = "طول کلمه بور میبایست 6 کاراکتر باشد", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه عبور")]
        [Compare("Password", ErrorMessage = "کلمه عبور و تکرار یکسان نیست")]
        public string Confirm { get; set; }
        
        [Required(ErrorMessage = "کلمه عبور فعلی را وارد نمایید", AllowEmptyStrings = false)]
        public string CurrentPassword { get; set; }
    }
    public class ForgotPassword
    {
        public string CurrentPass { get; set; }
        public string NewPass { get; set; }
    }
}

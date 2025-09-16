using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sarookwear.Areas.cpanel.Models.ViewModel

{
    public class AccountViewModel
    {
        
    }
    public class ChangePassword
    {
        [Required(ErrorMessage = "کلمه عبور فعلی را وارد کنید ")]
        [Display(Name = "کلمه عبور فعلی")]
        [DataType(DataType.Password)]
        public string Current { get; set; }

        [Required(ErrorMessage = "کلمه عبور جدید را وارد کنید ")]
        [StringLength(100, ErrorMessage = "حداقل 6 کاراکتر", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "کلمه عبور جدید")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه عبور جدید")]
        [Compare("Password", ErrorMessage = "تکرار کلمه عبور نادرست است")]
        public string ConfirmPassword { get; set; }
      
    }
}
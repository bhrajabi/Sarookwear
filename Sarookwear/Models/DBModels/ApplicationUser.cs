namespace Sarookwear.Models.DBModels
{
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public class ApplicationUser : IdentityUser
    {
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            return userIdentity;
        }

        public ApplicationUser()
        {
            Categories = new HashSet<tblProductCategory>();
        }

        [StringLength(128)]
        [Display(Name = "نام")]
        public string FirstName { get; set; }

        [StringLength(128)]
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }
        public DateTime Crd { get; set; }
        [StringLength(15)]
        [Display(Name = "موبایل")]
        public string Mobile { get; set; }
        [Display(Name = "آدرس")]
        public string Address { get; set; }
        [Display(Name = "کد پستی")]
        public string PostalCode { get; set; }
        [StringLength(15)]
        [Display(Name = "شماره ملی")]
        public string IdNumber { get; set; }
        [Display(Name = "تاریخ تولد")]
        public DateTime? BirthDate { get; set; }
        [Display(Name = "شهر")]
        public string City { get; set; }
        [Display(Name = "استان")]
        public string Proviance { get; set; }
        [Display(Name = "شماره کارت بانکی")]
        public string CardNumber { get; set; }

        public bool IsShopingUser { get; set; } = false;


        public virtual ICollection<UserInfoAddress> UserInfoAddress { get; set; }
        public virtual ICollection<ProductComment> ProductComments { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<ProductFavorite> ProductFavorite { get; set; }
        public virtual ICollection<tblProductCategory> Categories { get; set; }
        public virtual ICollection<SMSOutbox> SMSOutboxes { get; set; }


        //*************************************
        //public virtual ICollection<TCategory> Categories { get; set; }

        #region Relations

        //public virtual TCart Cart { get; set; }
        //public virtual ICollection<TUserCommentVoteMapping> UserCommentVoteMapping { get; set; }

        #endregion

    }
}

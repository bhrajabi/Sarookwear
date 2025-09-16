namespace Sarookwear.Models.DBModels
{
    using Areas.cpanel.Models.ViewModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Web.Mvc;

    [Table("tblProductCategory")]
    public partial class tblProductCategory
    {
        public tblProductCategory()
        {
            Childrens = new HashSet<tblProductCategory>();
            Products = new HashSet<tblProduct>();
            Users = new HashSet<ApplicationUser>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int fid { get; set; }

        [Display(Name ="دسته بندی")]
        public int? fpid { get; set; }

        [Display(Name = "تخفیف")]
        public int? DiscountId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "عنوان")]
        public string fname { get; set; }

        [StringLength(100)]
        [Display(Name = "نام مستعار")]
        public string fname1 { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "نام دسته بندی در URL")]
        public string aliasname { get; set; }
        [Display(Name = "ترتیب نمایش")]
        public int? sortedId { get; set; }
        [AllowHtml]
        public string spec { get; set; }

        [StringLength(100)]
        [Display(Name = "تصویر")]
        public string pic { get; set; }

        [StringLength(200)]
        [AllowHtml]
        [Display(Name = "توضیحات")]
        public string desc { get; set; }

        [StringLength(100)]
        public string gfiled { get; set; }
        [Display(Name = "انتشار")]
        public bool published { get; set; }

        [StringLength(400)]
        [Display(Name = "کلید متا")]
        public string metakey { get; set; }

        [Display(Name = "توضیحات متا")]
        public string metaDesc { get; set; }

        [StringLength(2)]
        public string lang { get; set; }

        [Display(Name = "قابلیت فروش")]
        public bool Shopping { get; set; }

        [Display(Name = "حداقل قیمت ")]
        public int? MinPrice { get; set; }

        [Display(Name = "حداکثر قیمت")]
        public int? MaxPrice { get; set; }


        public bool ServiceOk { get; set; }

        [Display(Name = "تصویر بنر")]
        public string Banner { get; set; }

        [Display(Name = "آیکون")]
        public string Icon { get; set; }

        public virtual ICollection<tblProductCategory> Childrens { get; set; }
        public virtual tblProductCategory Parent { get; set; }
        public virtual ICollection<tblProduct> Products { get; set; }
        public virtual ICollection<CategorySpecification> CategorySpecs { get; set; }

        public virtual ICollection<ApplicationUser> Users { get; set; }

        [ForeignKey("DiscountId")]
        public virtual Discount Discount { get; set; }

    }
}

namespace Sarookwear.Models.DBModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Web.Mvc;

    public partial class tblProduct
    {
        public tblProduct()
        {
            tblProductMoreImages = new HashSet<tblProductMoreImage>();
            ProductOptions = new HashSet<ProductOption>();
            OptionSpec = new List<ProductOptionSpec>();
        }

        public long id { get; set; }

        [Display(Name = "دسته بندی")]
        public int? categoryId { get; set; }

        [Display(Name = "تخفیف")]
        public int? DiscountId { get; set; }

        public int? ExtraCats { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "عنوان")]
        public string name { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "نام مستعار")]
        public string aliasName { get; set; }

        [AllowHtml]
        [Display(Name = "توضیح کوتاه")]
        public string sDescription { get; set; }

        [AllowHtml]
        [Display(Name = "توضیحات")]
        public string description { get; set; }
        [Display(Name = "مشخصات فنی")]
        public string spec { get; set; }
        [Display(Name = "کد")]
        public string Code { get; set; }

        [Display(Name = "جدید")]
        public bool isNew { get; set; }
        [Display(Name = "ویژه")]
        public bool isFeatured { get; set; }

        [StringLength(200)]
        public string masterImage { get; set; }

        [StringLength(200)]
        [Display(Name = "تصویر اصلی")]
        public string mediumImage { get; set; }

        [StringLength(200)]
        public string thumbnileImage { get; set; }

        [Display(Name = "امکان خرید")]
        public bool? buyAvailable { get; set; }

        [StringLength(200)]
        [Display(Name = "برچسب")]
        public string lable { get; set; }

        [Display(Name = "موجودی")]
        public int? stock { get; set; }

        [Display(Name = "قیمت")]
        public long newPrice { get; set; } = 0;

        public long? oldPrice { get; set; }

        [StringLength(50)]
        [Display(Name = "وضعیت")]
        public string status { get; set; }

        [StringLength(50)]
        public string color { get; set; }

        [Display(Name = "جدول سایز بندی")]
        public string SizeImage { get; set; }

        public DateTime? registerDate { get; set; }

        public int? groupID { get; set; }

        public int? manufacturer { get; set; }

        [StringLength(500)]
        [Display(Name = "عنوان سئو")]
        public string SeoTitle { get; set; }

        [StringLength(500)]
        [Display(Name = "کلید متا")]
        public string metaKey { get; set; }

        [StringLength(500)]
        [Display(Name = "توضیحات متا")]
        public string metaDesc { get; set; }

        public int? Like { get; set; }

        public int? disLike { get; set; }
        [Display(Name = "انتشار")]
        public bool published { get; set; }

        [StringLength(100)]
        public string relatedProducts { get; set; }
        [Display(Name = "گارانتی")]
        public int? garanti { get; set; }

        public int? score { get; set; }

        public int? visited { get; set; }

        public int? numberSale { get; set; }

        [Display(Name = "قابلیت مقایسه")]
        public bool? isCompare { get; set; }

        public int? Model { get; set; }

        public int? Type { get; set; }

        public int? Chanel { get; set; }

        [StringLength(2)]
        public string lang { get; set; }

        [Display(Name = "قابلیت فروش")]
        public bool ForSale { get; set; }

        public bool Important { get; set; }

        [Display(Name = "تماس برای استعلام قمیت")]
        public bool CallForPrice { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int? DisplayOrder { get; set; } = 0;

        [NotMapped]
        public List<ProductOptionSpec> OptionSpec { get; set; }

        public virtual tblProductCategory tblProductCategory { get; set; }

        public virtual ICollection<tblProductMoreImage> tblProductMoreImages { get; set; }

        public virtual ICollection<ProductOption> ProductOptions { get; set; }

        public virtual ICollection<ProductComment> ProductComments { get; set; }

        [ForeignKey("DiscountId")]
        public virtual Discount Discount { get; set; }

        

        public virtual ICollection<OrderItems> OrderItems { get; set; }
        public virtual ICollection<tblProductDownload> Downloads { get; set; }
        public virtual ICollection<ProductFavorite> ProductFavorite { get; set; }
        public virtual ICollection<ProductBell> ProductBell { get; set; }
        public virtual ICollection<ColorSizeStock>  ColorSizeStocks { get; set; }

    }

    public class ProductOptionSpec
    {
        public int Id { get; set; }
        public int Stock { get; set; }
        public int Price { get; set; }
    }

    
}

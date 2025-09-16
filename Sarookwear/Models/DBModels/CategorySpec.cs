using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Sarookwear.Models.DBModels
{
    public class CategorySpecification
    {

        public int Id { get; set; }
        public int? ParentId { get; set; }
        [Display(Name = "عنوان")]
        public string Name { get; set; }
        public string Lang { get; set; }
        [Display(Name = "انتشار")]
        public bool Published { get; set; }
        [Display(Name = "اولویت نمایش")]
        public int DisplayOrder { get; set; }
        [Display(Name = "قابلیت فیلتر")]
        public bool Filterable { get; set; }
        [Display(Name = "تاثیر قیمت")]
        public bool PriceCheck { get; set; }
        [Display(Name = "نوع")]
        public int Type { get; set; }
        [Display(Name = "قابلیت شناسایی")]
        public bool SelectFlag { get; set; }
        [Display(Name = "نمایش در صفحه محصول")]
        public bool inProduct { get; set; }
        public virtual ICollection<CategorySpecification> Childrens { get; set; }
        [ForeignKey("ParentId")]
        public virtual CategorySpecification Parent { get; set; }
        public virtual ICollection<tblProductCategory> Categories { get; set; }
        public virtual ICollection<CategorySpecificationItem> CategorySpecificationItems { get; set; }
    }


    public class CategorySpecificationItem
    {
        public int Id { get; set; }
        [Display(Name = "عنوان")]
        public string Name { get; set; }
        [Display(Name = "رنگ")]
        [StringLength(10)]
        public string Color { get; set; }
        [Display(Name = "انتشار")]
        public bool Published { get; set; }
        [Display(Name = "اولویت نمایش")]
        public int DisplayOrder { get; set; }
        public int CategorySpecificationId { get; set; }
        [Display(Name = "قیمت موثر")]
        public int Price { get; set; }
        [Display(Name = "موجودی")]
        public int Stock { get; set; }
        [Display(Name = "تراز متن")]
        public bool Direction { get; set; }

        [ForeignKey("CategorySpecificationId")]
        public virtual CategorySpecification CategorySpecification { get; set; }
        public virtual ICollection<ProductOption> ProductOptions { get; set; }
        public virtual ICollection<ColorSizeStock> ColorSizeStocks { get; set; }
    }

    public class ProductOption
    {
        public int Id { get; set; }
        public int CategorySpecificationItemsId { get; set; }
        public long ProductId { get; set; }
        [Display(Name = "قیمت موثر")]
        public int Price { get; set; }
        [Display(Name = "موجودی")]
        public int Stock { get; set; }

        [ForeignKey("CategorySpecificationItemsId")]
        public virtual CategorySpecificationItem CategorySpecificationItem { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProduct Product { get; set; }

    }

    public class ColorSizeStock
    {
        public int Id { get; set; }
        public long ProductId { get; set; }
        public int ColorId { get; set; }
        public int SizeId  { get; set; }
        public int Stock { get; set; }
        public int Price { get; set; }
        public string Image { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProduct Product { get; set; }

        [ForeignKey("ColorId")]
        public virtual CategorySpecificationItem Color { get; set; }

        [ForeignKey("SizeId")]
        public virtual CategorySpecificationItem Size { get; set; }
    }

}
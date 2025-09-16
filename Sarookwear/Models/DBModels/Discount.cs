using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sarookwear.Models.DBModels
{
    public class Discount
    {
        public int Id { get; set; }
        
        [Display(Name ="عنوان")]
        public string Title { get; set; }
        [Display(Name = "درصد تخفیف")]
        public int Percent { get; set; }
        [Display(Name = "انتشار")]
        public bool Published { get; set; }
        [Display(Name = "تصویر")]
        public string Image { get; set; }

        public virtual ICollection<tblProduct> Products{ get; set; }
        public virtual ICollection<tblProductCategory> Categories { get; set; }
    }
}
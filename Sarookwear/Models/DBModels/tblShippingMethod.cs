using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;

namespace Sarookwear.Models.DBModels
{
    public partial class tblShippingMethod
    {
        [Display(Name = "کد")]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [Display(Name = "مبلغ")]
        public int Price { get; set; }
        
        [Display(Name = "تصویر")]
        public string Icon { get; set; }

        [Display(Name = "شرح")]
        public string Description { get; set; }

        [Display(Name = "انتشار")]
        public bool Published { get; set; }
    }
}

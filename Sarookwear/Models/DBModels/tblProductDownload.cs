namespace Sarookwear.Models.DBModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class tblProductDownload
    {
        public int Id { get; set; }

        [Display(Name ="محصول")]
        public long ProductId { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [Required]
        [StringLength(300)]
        [Display(Name = "فایل")]
        public string Link { get; set; }
        [Display(Name = "انتشار")]
        public bool Published { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProduct Product { get; set; }
    }
}

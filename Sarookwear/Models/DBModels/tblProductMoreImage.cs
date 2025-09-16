namespace Sarookwear.Models.DBModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblProductMoreImage")]
    public partial class tblProductMoreImage
    {
        public int Id { get; set; }

        public long productId { get; set; }

        [Required]
        [StringLength(200)]
        public string image { get; set; }

        [Required]
        [StringLength(200)]
        public string thumbnil { get; set; }

        [Required]
        [StringLength(200)]
        public string mediumImage { get; set; }

        public virtual tblProduct tblProduct { get; set; }
    }
}

namespace Sarookwear.Models.DBModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblProductModel")]
    public partial class tblProductModel
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }

        [StringLength(100)]
        public string name { get; set; }

        [ForeignKey("CategoryId")]
        public virtual tblProductCategory Category { get; set; }
    }
}

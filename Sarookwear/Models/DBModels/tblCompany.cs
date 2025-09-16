namespace Sarookwear.Models.DBModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblCompany")]
    public partial class tblCompany
    {
        public int id { get; set; }

        public int? CategoryId { get; set; }

        [StringLength(100)]
        public string name { get; set; }
    }
}

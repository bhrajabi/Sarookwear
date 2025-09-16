namespace Sarookwear.Models.DBModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblProductColor")]
    public partial class tblProductColor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string title { get; set; }

        [Required]
        [StringLength(50)]
        public string key { get; set; }

        [StringLength(2)]
        public string lang { get; set; }
    }
}

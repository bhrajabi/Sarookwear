using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Sarookwear.Models.DBModels
{
    public class ProductFavorite
    {
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        public long ProductId { get; set; }


        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
        [ForeignKey("ProductId")]
        public virtual tblProduct Product { get; set; }
    }
}
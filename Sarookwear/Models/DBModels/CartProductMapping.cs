using Sarookwear.Models.DBModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sarookwear.Models.DBModels
{
    public class CartProductMapping {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int Quantity { get; set; }

        #region Relations

        public long ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual tblProduct Product { get; set; }

        public string CartUserId { get; set; }
        [ForeignKey("CartUserId")]
        public virtual Cart CartUser { get; set; }

        //public virtual ICollection<ProductOption> ProductOptions { get; set; }

        #endregion
    }
}
using Sarookwear.Models.DBModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sarookwear.Models.DBModels
{
    public class Cart {
        [Key]
        public string UserId { get; set; }
        public int NotifyCount { get; set; }

        #region Relations

        public virtual ICollection<CartProductMapping> CartProductMapping { get; set; }

        public virtual ApplicationUser User { get; set; }

        #endregion
    }
}
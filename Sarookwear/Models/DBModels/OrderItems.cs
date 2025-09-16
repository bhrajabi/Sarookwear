using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Sarookwear.Models.DBModels
{
    public class OrderItems
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int Qty { get; set; }

        public int OrginalProductCost { get; set; }


        public int? ColorId { get; set; }

        public int? SizeId { get; set; }

        public long ProductId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        #region Relations

        [ForeignKey("ProductId")]
        public virtual tblProduct Product { get; set; }
        #endregion
    }
}
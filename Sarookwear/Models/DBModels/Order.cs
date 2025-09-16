using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Sarookwear.Models.DBModels
{
    public class Order
    {
        public Order()
        {
            OrderItems = new HashSet<OrderItems>();
        }

        public int Id { get; set; }

        public string UserId { get; set; }

        //[Required]
        //[StringLength(400)]
        //public string BillingAddress { get; set; }

        //[StringLength(400)]
        //public string ShippingAddress { get; set; }

        public int OrderStatus_Id { get; set; }

        public int ShippingMethodId { get; set; }

        //public int PeymentMethodId { get; set; }

        public int OrderTax { get; set; }

        public long OrderAmount { get; set; }

        public long TotalAmount { get; set; }

        public int OrderDiscountAmount { get; set; }

        public DateTime PaidDate { get; set; }

        public bool IsDeleted { get; set; }

        public bool IsComplated { get; set; }

        public DateTime Crd { get; set; }

        public long RefID { get; set; }

        public int Tax { get; set; }

        public long AmountWithTax { get; set; }

        public bool isPi { get; set; }

        public string  PostTrackId { get; set; }

        public int OrderId { get; set; }

        public bool IsMobile { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        //[ForeignKey("PeymentMethodId")]
        //public virtual tblpay PaymentMethod { get; set; }

        [ForeignKey("ShippingMethodId")]
        public virtual tblShippingMethod ShippingMethod { get; set; }

        [ForeignKey("OrderStatus_Id")]
        public virtual OrderStatus OrderStatus { get; set; }

        public virtual ICollection<OrderItems> OrderItems { get; set; }
       
    }
}
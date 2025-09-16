using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;

namespace Sarookwear.Areas.Mobile
{
    public class OrderView
    {
        public int Id { get; set; }
        public long RefrenceNumber { get; set; }
        public long TotalAmount { get; set; }
        public int OrderDiscountAmount { get; set; }
        public DateTime Crd { get; set; }
        public IList<OrderItems> Items { get; set; }
        public string Image { get; set; }
    }
}
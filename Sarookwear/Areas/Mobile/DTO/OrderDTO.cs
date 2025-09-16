using System;

namespace Sarookwear.Areas.Mobile.DTO
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public long TotalAmount { get; set; }
        public int OrderDiscountAmount { get; set; }
        public DateTime Crd { get; set; }
    }
}
using Sarookwear.Models.DBModels;
using System.Collections.Generic;

public class CartViewModel
{
    public List<CartProduct> Carts { get; set; } = new List<CartProduct>();
    public CartUser User { get; set; } = new CartUser();
    public int ShipmentId { set; get; }
    public string Shipping { set; get; }
    public long OrderAmount { get; set; }
    public long TotalAmount { get; set; }
    public long ShipmentAmount { get; set; }
    public long? DiscountAmount { get; set; }
    public class CartProduct
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; }
        public string AliasName { get; set; }
        public long? Price { get; set; }
        public long? OldPrice { get; set; }
        public long? Discount { get; set; }

        public int ColorSizeStockId { get; set; }
        public int ColorId { get; set; }
        public string ColorName { get; set; }
        public string ColorValue { get; set; }
        public int SizeId { get; set; }
        public string SizeName { get; set; }
        public int Stock { get; set; }
        public int AffectPrice { get; set; }
        public string Image { get; set; }

        public int Qty { get; set; }
    }

    public class CartUser
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string Mobile { get; set; }
    }

    public class CookieCart
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
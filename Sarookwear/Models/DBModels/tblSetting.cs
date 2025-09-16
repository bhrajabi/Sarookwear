namespace Sarookwear.Models.DBModels
{
    using System.ComponentModel.DataAnnotations;

    public partial class tblSetting
    {
        public int Id { get; set; }

        public string ContactUs { get; set; }
        public string AboutUs { get; set; }
        public string Help { get; set; }
        public string PrivacyPolicy { get; set; }
        [StringLength(100)]
        public string Title { get; set; }
        [StringLength(100)]
        public string Logo { get; set; }
        [StringLength(300)]
        public string Keywords { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        [StringLength(50)]
        public string SmtpServer { get; set; }
        public int? Port { get; set; }
        [StringLength(50)]
        public string Email { get; set; }
        [StringLength(50)]
        public string EmailPassword { get; set; }
        [StringLength(50)]
        public string EmailSenderName { get; set; }
        public long FreeShippingValue { get; set; }
        public bool IsShopping { get; set; }
        public bool OnlyShopingUser { get; set; }
        public bool AddToCart { get; set; }
        public long MinimumOrderTotal { get; set; }
        public bool IsRial { get; set; }
        public string CurrencyId { get; set; }

        public tblSetting()
        {
            CurrencyId = IsRial ? "ریال" : "تومان";
        }
    }
}

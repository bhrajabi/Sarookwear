namespace Sarookwear.Models.DBModels
{
    using System.ComponentModel.DataAnnotations.Schema;

    public class UserInfoAddress
    {
        public int Id { get; set; }
        public string Ostan { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool IsDefault { get; set; }
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
    }
}

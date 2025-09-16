using System.ComponentModel.DataAnnotations;

namespace Sarookwear.Areas.Mobile.DTO
{
    public class UserDTO
    {
        public string UserName { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Proviance { get; set; }
        public string City { get; set; }
        [DataType(DataType.EmailAddress,ErrorMessage ="قالب ایمیل صحیح نیست")]
        public string Email { get; set; }
        public string PostalCode { get; set; }
        public string Address { get; set; }
    }
}
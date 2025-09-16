namespace Sarookwear.Models.DBModels
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public partial class TblUser
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string UserName { get; set; }

        [Required]
        [StringLength(50)]
        public string Password { get; set; }

        [StringLength(50)]
        public string Roles { get; set; }

        [StringLength(10)]
        public string BirthDate { get; set; }

        [StringLength(50)]
        public string Mobile { get; set; }

        [StringLength(50)]
        public string Tell { get; set; }

        public bool? Gender { get; set; }

        public byte? Status { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(11)]
        public string PostalCode { get; set; }

        [StringLength(50)]
        public string Ostan { get; set; }

        [StringLength(50)]
        public string Shahr { get; set; }

        public DateTime? RegisterDate { get; set; }

        public Guid? ActivationLink { get; set; }

        [StringLength(300)]
        public string Image { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sarookwear.Models.DBModels
{
    public class UserPayment
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public long Id { get; set; }


        public int OrderId { get; set; }
        public string UserId { get; set; }
        public string CardNumber { get; set; }
        public long TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
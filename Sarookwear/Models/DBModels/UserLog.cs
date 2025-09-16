using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sarookwear.Models.DBModels
{
    public class UserLog
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public string TrakingSerial { get; set; }

        [StringLength(100)]
        public string CreatedBy { get; set; }
        [StringLength(100)]
        public string Form { get; set; }
        [StringLength(100)]
        public string Action { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sarookwear.Models.DBModels
{
    public class SysLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Serial { get; set; }

        public string From { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
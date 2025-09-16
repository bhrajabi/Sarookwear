using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sarookwear.Models.DBModels
{
    public class SMSPanel
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime Date { get; set; }
        public string Phone { get; set; }

    }
}
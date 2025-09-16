using System;

namespace Sarookwear.Models.DBModels
{
    public class SMSOutbox
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string Mobile { get; set; }
        public DateTime Date { get; set; }
    }
}
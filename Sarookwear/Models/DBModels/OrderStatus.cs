using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sarookwear.Models.DBModels
{
    public class OrderStatus
    {
        public OrderStatus()
        {
            Orders = new HashSet<Order>();
        }

        public int Id { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        [ScaffoldColumn(true)]
        public DateTime? UpdatedDate { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}
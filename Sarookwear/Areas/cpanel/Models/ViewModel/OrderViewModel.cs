using MVCapp.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCapp.Areas.cpanel.Models.ViewModel
{

    public class OrderFilterViewModel
    {
        public IEnumerable<TOrder> Orders{ get; set; }
        public IEnumerable<TOrderStatus> OrderStatus { get; set; }
    }
}
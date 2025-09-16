using MVCapp.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCapp.Areas.cpanel.Models.ViewModel
{
    public class BlogViewModel
    {
        public Blog Blog { get; set; }
        public IEnumerable<BlogImages> Images { get; set; }
    }
}
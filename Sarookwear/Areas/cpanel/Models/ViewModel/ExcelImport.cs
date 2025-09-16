using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sarookwear.Areas.cpanel.Models.ViewModel
{
    public class ExcelImport 
    {
        public ExcelImport()
        {
            Items = new List<Spec>();
        }
        public List<Spec> Items { get; set; }

    }

    public class Spec
    {
        public string Title { get; set; }
        public string Value { get; set; }
    }
}
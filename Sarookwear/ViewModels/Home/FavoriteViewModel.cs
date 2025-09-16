using Sarookwear.Models.DBModels;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class FavoriteViewModel
{
    public IEnumerable<tblProduct> products { get; set; }
    public tblProduct product { get; set; }
    public int Count { get; set; }
}

using Sarookwear.Models.DBModels;
using System.Collections.Generic;


namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface IProductService
    {
        tblProduct GetProduct(long id);
        tblProduct GetProduct(string aliasName);
        IList<tblProduct> Products(int categoryId);
        IList<tblProduct> Products(string name);
        ColorSizeStock GetColorSizeStock(int id);

    }
}

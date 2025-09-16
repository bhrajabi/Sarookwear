using Sarookwear.Models.DBModels;
using System.Collections.Generic;


namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface IProductCategoryService
    {
        tblProductCategory GetCategory(int? id);
        tblProductCategory GetCategory(string aliasName);
        IList<tblProductCategory> SubCategories(int? categoryId);
        IList<tblProductCategory> Categories();
    }
}

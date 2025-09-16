using Sarookwear.Models.DBModels;
using System.Collections.Generic;

namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface IShippingService
    {
        IList<tblShippingMethod> ShippingMethods();
        tblShippingMethod GetShippingMethod(int id);
        tblShippingMethod GetActiveMethod();
    }
}

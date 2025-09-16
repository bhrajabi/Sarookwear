using Sarookwear.Models.DBModels;

namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface ICategorySpecService
    {
        CategorySpecificationItem CategorySpecificationItem(int attrId);
    }
}

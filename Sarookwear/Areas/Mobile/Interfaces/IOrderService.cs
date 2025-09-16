using Sarookwear.Models.DBModels;

namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface IOrderService
    {
        Order OrderBySerial(long serial);
    }
}

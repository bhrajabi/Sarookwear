using Sarookwear.Areas.Mobile.Services;
using Sarookwear.Models.DBModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using static CartViewModel;

namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface ICartService
    {
        (bool, string) BankGateway(int orderId, long factorAmount, string calbackUrl, string userName);
        int CreatePayment(CartViewModel cart, bool isMobile);
        SubmitPaymentResult SubmitPayment(string userName,Order order, long refId, string cardHolderPan);
        string BankResult(string id);
        CartViewModel GetCartItems(string userId, List<CookieCart> cookies);
    }
}

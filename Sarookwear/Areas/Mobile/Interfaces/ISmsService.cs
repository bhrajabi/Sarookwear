using System.Threading.Tasks;

namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface ISmsService
    {
        void ConfirmOrder(string mobileNumbner, string code);
        Task Register(string mobileNumbner);
        Task SendOTP(string mobileNumbner,string code);
    }
}

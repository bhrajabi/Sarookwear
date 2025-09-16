using Sarookwear.Models.DBModels;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface IUserService
    {
        ApplicationUser GetUserById(string userId);
        ApplicationUser GetUser(string userName);
        void UpdateUser(UserView user);

        Task Login(ApplicationUser user, ApplicationSignInManager signInManager, string userName);
        Task Register(ApplicationUserManager userManager, ApplicationSignInManager signInManager, string userName);
        IList<OrderView> UserOrders(string userName);
    }
}

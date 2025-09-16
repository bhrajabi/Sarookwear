using Microsoft.AspNet.Identity;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Threading.Tasks;

namespace Sarookwear.Areas.Mobile.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext db;

        public UserService() => db = new ApplicationDbContext();

        public ApplicationUser GetUserById(string userId)
        {
            return db.Users.Where(x => x.Id == userId).FirstOrDefault();
        }

        public ApplicationUser GetUser(string userName)
        {
            return db.Users.Where(x => x.UserName == userName).FirstOrDefault();
        }

        public void UpdateUser(UserView user)
        {
            var oldUser = GetUser(user.UserName);
            oldUser.UserName = user.UserName;
            oldUser.FirstName = user.FirstName;
            oldUser.LastName = user.LastName;
            oldUser.Email = user.Email;
            oldUser.Proviance = user.Proviance;
            oldUser.City = user.City;
            oldUser.PostalCode = user.PostalCode;
            oldUser.Address = user.Address;

            db.SaveChanges();
        }

        public async Task Login(ApplicationUser user, ApplicationSignInManager signInManager, string userName)
        {
            await signInManager.SignInAsync(user, true, true);
        }

        public async Task Register(ApplicationUserManager userManager, ApplicationSignInManager signInManager, string userName)
        {

            var user = new ApplicationUser
            {
                
                EmailConfirmed = true,
                UserName = userName,
                Email =$"{userName}@sarookwear.com",
                Mobile = userName,
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                AccessFailedCount = 0,
                Crd = DateTime.Now.Date,
                SecurityStamp = Guid.NewGuid().ToString("D")
            };
            userManager.Create(user, userName);

            await signInManager.PasswordSignInAsync(user.Mobile, userName, true, shouldLockout: false);

        }

        public IList<OrderView> UserOrders(string userName)
        {
            var orders = (from o in db.Orders
                         where o.User.UserName == userName
                         select new OrderView
                         {
                             Id = o.Id,
                             TotalAmount = o.OrderAmount,
                             OrderDiscountAmount = o.OrderDiscountAmount,
                             Crd = o.Crd,
                             RefrenceNumber = o.RefID,
                             Items = o.OrderItems.ToList(),
                         }).ToList();


            return orders.ToList();
        }
    }
}

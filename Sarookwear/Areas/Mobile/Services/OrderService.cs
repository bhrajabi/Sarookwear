using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System;
using System.Linq;

namespace Sarookwear.Areas.Mobile.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext db;

        public OrderService()
        {
            db = new ApplicationDbContext();
        }


        public Order OrderBySerial(long serial)
        {
            return db.Orders.Where(x=>x.Id == serial).FirstOrDefault();
        }
    }
}
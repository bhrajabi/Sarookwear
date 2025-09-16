using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System.Collections.Generic;
using System.Linq;

namespace Sarookwear.Areas.Mobile.Services
{
    public class ShippingService : IShippingService
    {
        private readonly ApplicationDbContext db;

        public ShippingService()
        {
            this.db = new ApplicationDbContext();
        }

        public tblShippingMethod GetShippingMethod(int id)
        {
            return db.tblShippingMethods.Find(id);
        }

        public tblShippingMethod GetActiveMethod()
        {
            return db.tblShippingMethods.FirstOrDefault(x => x.Published);
        }

        public IList<tblShippingMethod> ShippingMethods()
        {
            return db.tblShippingMethods.Where(x => x.Published).ToList();
        }
    }
}

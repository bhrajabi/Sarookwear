using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System.Collections.Generic;
using System.Linq;

namespace Sarookwear.Areas.Mobile.Services
{
    public class CategorySpecService : ICategorySpecService
    {
        private readonly ApplicationDbContext db;

        public CategorySpecService()
        {
            db = new ApplicationDbContext();
        }

        public CategorySpecificationItem CategorySpecificationItem(int attrId)
        {
            return db.CategorySpecificationItems.Where(x => x.Id == attrId).FirstOrDefault();
        }
    }
}

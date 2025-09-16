using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sarookwear.Areas.Mobile.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly ApplicationDbContext db;

        public ProductCategoryService()
        {
            this.db = new ApplicationDbContext();
        }

        public tblProductCategory GetCategory(int? id)
        {
            return db.ProductCategories.Where(x => x.fid == id).FirstOrDefault();
        }

        public tblProductCategory GetCategory(string aliasName)
        {
            return db.ProductCategories.Where(x => x.aliasname == aliasName).FirstOrDefault();
        }

        public IList<tblProductCategory> SubCategories(int? categoryId)
        {
            return db.ProductCategories.Where(x => x.fpid == categoryId).ToList();
        }

        public IList<tblProductCategory> Categories()
        {
            return db.ProductCategories.Where(x => x.Shopping && x.published).ToList();
        }
    }
}

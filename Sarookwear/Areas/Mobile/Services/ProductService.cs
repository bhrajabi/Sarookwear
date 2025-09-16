using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarookwear.Areas.Mobile.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext db;

        public ProductService()
        {
            this.db = new ApplicationDbContext();
        }

        public IQueryable<tblProduct> ProductsQuery()
        {
            return db.Products.Where(x => x.published);
        }

        public tblProduct GetProduct(long id)
        {
            return ProductsQuery().Where(x => x.id == id).FirstOrDefault(); ;
        }

        public tblProduct GetProduct(string aliasName)
        {
            return ProductsQuery().Where(x => x.aliasName == aliasName).FirstOrDefault(); ;
        }

        public IList<tblProduct> Products(int categoryId)
        {
            return ProductsQuery().Where(x => x.categoryId == categoryId).ToList();
        }

        public IList<tblProduct> Products(string name)
        {
            return ProductsQuery().Where(x => x.name.Contains(name)).ToList();
        }

        public ColorSizeStock GetColorSizeStock(int id)
        {
            return db.ColorSizeStocks.Find(id);
        }
    }
}

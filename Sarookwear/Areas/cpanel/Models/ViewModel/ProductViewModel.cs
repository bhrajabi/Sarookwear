using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sarookwear.Areas.cpanel.Models.ViewModel
{
    public class ProductViewModel
    {
        public ProductViewModel()
        {
            Culture = new List<ProductCulture>();
        }
        public tblProduct Product { get; set; }
        public List<ProductCulture> Culture { get; set; }
    }

    public class ProductCulture
    {
        public string Name { get; set; }
        public string AliasName { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }
        public string MetaKey { get; set; }
        public string MetaDescription { get; set; }
        public string Spec { get; set; }
    }

    public class CategorySpec
    {
        public  CategorySpec()
        {
            Spec = string.Empty;
        }
        public string Spec { get; set; }
        public int ProductId { get; set; }
        public tblProductCategory Category { get; set; }
        public List<ProductOption> Options{ get; set; }
    }

    public class TProductViewModel
    {
        public TProductViewModel()
        {
            //ProductInfo = new List<TProductInfo>();
            //ProductPictures = new List<TProductPicture>();
            //ProductRelated = new List<TProductRelated>();
            RelatedList = new List<int>();
        }

       // public TProduct Product { get; set; }
        //public List<TProductInfo> ProductInfo { get; set; }
        //public List<TProductPicture> ProductPictures { get; set; }
        //public List<TProductRelated> ProductRelated { get; set; }
        //public TProductsStock ProductsStock { get; set; }
        public IEnumerable<ProductListViewModel> RelatedProductsList { get; set; }
       // public TProductPricing ProductPriceing { get; set; }

        //public ProductAttributeItems ProductAttributeItems { get; set; }
        //public ProductTag ProductTag { get; set; }
        public string AliasName { get; set; }
        public int DiscountId { get; set; }
        public List<int> RelatedList { get; set; }
    }

    public class ProductListViewModel
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string AliasName { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public string Picture { get; set; }
        public decimal oldPrice { get; set; }
        public decimal Price { get; set; }
        public decimal NewPrice { get; set; }
        public int StockQty { get; set; }
        public string SKU { get; set; }
        public bool Published { get; set; }
        public string Unit { get; set; }
        public int OrderQty { get; set; }
    }

    public class ProductDataList
    {
        public string Id { get; set; }
        public int Price { get; set; }
    }
    public class chartData
    {
        public int Month { get; set; }
        public string Lable { get; set; }
        public int Value { get; set; }
    }

    public class UserGroups
    {
        public IEnumerable<tblProductCategory> Groups { get; set; }
    }

}
using MVCapp.Models.DBModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCapp.Areas.cpanel.Models.ViewModel
{
    public class CategoryViewModel
    {
        public CategoryViewModel()
        {
            CategoryDetail = new List<TCategoryDetail>();
        }
        public IEnumerable<TCategory> Categories { get; set; }
        public TCategory Category { get; set; }
        public List<TCategoryDetail> CategoryDetail { get; set; }
        //public IEnumerable<Product> Products { get; set; }

        public int PreCategoryId { get; set; }

    }

    public class CategoryListViewModel
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string Name { get; set; }
        public string ParentName { get; set; }
        public string aliasName { get; set; }
        public int DetailsId { get; set; }
        public int DisplayOrder { get; set; }
        public bool Published { get; set; }
        public string Picture { get; set; }

    }

    public class CategoryView
    {
        public CategoryView()
        {
            Pageing = new Pageing();
        }
        public IEnumerable<CategoryListViewModel> CategoryListViewModel { get; set; }
        public Pageing Pageing { get; set; }
    }

    public class Pageing
    {
        public int TotalItems { get; set; }
        public int PageSize { get; set; }
        public int PagesNumber { get; set; }
        public int Page { get; set; }
        public int Start { get; set; }
        public int End { get; set; }
    }

    public class CategorySpecs
    {
        public IEnumerable<CategoryListViewModel> CatgeoryList { get; set; }
        public IEnumerable<int> CatgeoryListFromSpec { get; set; }
    }
    public class AccountCategories
    {
        public IEnumerable<CategoryListViewModel> CatgeoryList { get; set; }
        public IEnumerable<int> CatgeoryListFromAccount { get; set; }
        public ApplicationUser User { get; set; }
        public List<int> category_item = new List<int>();

    }

    public class SpecificationAttributeViewModel
    {
        public SpecificationAttributeViewModel()
        {
            ProductSpecificationAttributesDetails = new List<TProductSpecificationAttributesDetail>();
            //ProductAttribute = new Models.ProductAttributeItems();
            AttributesOptionsDetials = new List<TProductsAttributOptionsDetailes>();
        }
        public int Id { get; set; }
        public List<TProductSpecificationAttributesDetail> ProductSpecificationAttributesDetails { get; set; }
        //public ProductAttributeItems ProductAttribute { get; set; }
        public string SpecificationAttributeName { get; set; }
        public TProductsSpecification ProductsSpecification { get; set; }
        public IEnumerable<TProductsSpecification> ProductsSpecifications { get; set; }
        public TProductSpecificationDetails ProductSpecificationDetails { get; set; }
        public TProductSpecificationAttribute ProductSpecificationAttribute { get; set; }
        public TProductsAttributeOptions AttributesOptions { get; set; }
        public List<TProductsAttributOptionsDetailes> AttributesOptionsDetials { get; set; }
        public List<EditOption> EditOption { get; set; }
        public int PreSpecification { get; set; }
        public string DetailsHolder { get; set; }
        public int ProductId { get; set; }
    }
    public class EditOption
    {
        public int CatId { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public bool Publish { get; set; }
        public int LanguageId { get; set; }
        public int AdditionalPrice { get; set; }
    }
}
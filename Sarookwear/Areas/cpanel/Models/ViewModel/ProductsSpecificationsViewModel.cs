using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sarookwear.Areas.cpanel.Models.ViewModel

{
    public class ProductsSpecificationsViewModel
    {
        public ProductsSpecificationsViewModel()
        {
            //ProductSpecificationDetails = new List<TProductSpecificationDetails>();
        }
        public int Id { get; set; }
        [Required(ErrorMessage = "گروه مورد نظر را انتخاب نمایید", AllowEmptyStrings = false)]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "نام مشخصه را وارد نمایید", AllowEmptyStrings = false)]
        //public List<TProductSpecificationDetails> ProductSpecificationDetails { get; set; }

        //public TProductsSpecification ProductsSpecification { get; set; }

        public string CategoryName { get; set; }
        public string SpecificationName { get; set; }
        public int PreCategoryId { get; set; }
    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
//using Microsoft.AspNet.Identity.Owin;
using System.Security.Claims;
using Sarookwear.Models.DBModels;
using Microsoft.AspNet.Identity;
using System.Threading;

namespace Sarookwear.Controllers
{
    public  class BaseController : AsyncController
    {
        public ApplicationDbContext db;
        public string ResultValue;
        public List<tblProduct> ProductsList { get; set; }
        public List<tblProduct> ModelList;
        public string _Lang { get; set; }
        public string _userId { get; set; }
        public int CompanyId { get; set; }
        public BaseController()
        {
            db = new ApplicationDbContext();

            //GetLanguageId();
        }
        
        public ApplicationUser GetCurrentUser()
        {
            return db.Users.Find(User.Identity.GetUserId());
        }
        public string GetUserId()
        {
            return User.Identity.GetUserId();
        }
        public void GetLanguageId()
        {
            _Lang = Thread.CurrentThread.CurrentCulture.Parent.Name;
        }

        private IList<tblProductCategory> allParentsList = new List<tblProductCategory>();
        public string AllParents(int id)
        {
            var find = db.ProductCategories.Find(id);

            while ((find.fpid != null))
            {
                allParentsList.Add(find);
                find = db.ProductCategories.Find(find.fpid);
            }

            return string.Join(",", allParentsList.Select(c => c.fid));
        }



    }
}
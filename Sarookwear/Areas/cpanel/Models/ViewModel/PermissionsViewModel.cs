using Microsoft.AspNet.Identity.EntityFramework;
using Sarookwear.Models;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sarookwear.Areas.cpanel.Models.ViewModel
{
    public class PermissionsViewModel
    {
        public PermissionsViewModel()
        {
            Permission = new List<string>();
            Group = new List<int>();
        }
        public string Action { get; set; }
        public List<string> Permission { get; set; }
        public List<int> Group { get; set; }
        public string Type { get; set; }
        public string UserId { get; set; }

    }

    public class UserRole
    {
        public UserRole()
        {
            UserRoles = new List<IdentityUserRole>();
            Roles = new List<string>();
        }
        public IEnumerable<IdentityRole> dbRoles { get; set; }
        public List<IdentityUserRole> UserRoles { get; set; }
        public List<string> Roles { get; set; }
        public string UserName { get; set; }

    }

    public class UserClaims
    {
        public UserClaims()
        {
            permissions = new Dictionary<string, List<PermissionsViewModel>>();
        }
        public Dictionary<string, List<PermissionsViewModel>> permissions { get; set; }
        public IEnumerable<IdentityUserClaim> UserClaim { get; set; }
        public IEnumerable<ApplicationUser> Users { get; set; }
        public IEnumerable<PanelSidebar> PanelSidebar { get; set; }
        public IEnumerable<tblProductCategory> Groups { get; set; }
        public IEnumerable<tblProductCategory> UserGroups { get; set; }
        public string UserId { get; set; }
        public string ClaimType { get; set; }
        public string ClaimValue { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Sarookwear.Helper.Filters
{
    public class ClaimsAuthorizeAttribute : AuthorizeAttribute
    {
        private string ClaimType;
        private string ClaimValue;
        public ClaimsAuthorizeAttribute(string claimType, string claimValue)
        {
            this.ClaimType = claimType;
            this.ClaimValue = claimValue;
        }
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var user = filterContext.HttpContext.User as ClaimsPrincipal;
            if (user != null && user.HasClaim(ClaimType, ClaimValue))
            {
                base.OnAuthorization(filterContext);
            }
            else
            {
                base.HandleUnauthorizedRequest(filterContext);
            }

        }
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            string controller = filterContext.RouteData.Values["controller"].ToString();
            filterContext.Result = new RedirectToRouteResult(new
            RouteValueDictionary(new { controller = controller, action = "Login" }));
        }


    }
    public class ControllerArea : AuthorizeAttribute
    {

        private string Name;
        public ControllerArea(string name)
        {
            Name = name;
        }

    }
}
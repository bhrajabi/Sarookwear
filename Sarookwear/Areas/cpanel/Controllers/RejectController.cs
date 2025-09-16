using MVCapp.Areas.cpanel.Models.ViewModel;
using MVCapp.Helper.Filters;
using MVCapp.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MVCapp.Areas.cpanel.Controllers
{
    public class RejectController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Reject.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1)
        {
            var List = db.Rejects.AsNoTracking().AsEnumerable();

            int ListCount = List.Count();

            List = List.OrderByDescending(c => c.Id).ToList();

            List = List.Skip((page - 1) * page_size).Take(page_size).ToList();

            var reject = new PagingList
            {
                Entity = List,
                PagingItems = GetPageItems(ListCount, page_size, page)
            };

            ViewData["Start"] = reject.PagingItems.Start;


            if (Request.IsAjaxRequest())
            {
                var result = new
                {
                    List = this.RenderPartialToString("_List", List),
                    Count = List.Count(),
                    Paging = this.RenderPartialToString("_Paging", reject.PagingItems),
                };

                return Json(result);
            }
            else
                return View(reject);

        }

    }
}
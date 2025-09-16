using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class SysLogsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Setting.Index")]


        // GET: cpanel/SysLogs
        public ActionResult Index()
        {
            return View(db.SysLogs.OrderByDescending(x=>x.CreatedAt).ToList());
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Setting.Index")]

        // GET: cpanel/SysLogs/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SysLog sysLog = db.SysLogs.Find(id);
            if (sysLog == null)
            {
                return HttpNotFound();
            }
            return View(sysLog);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

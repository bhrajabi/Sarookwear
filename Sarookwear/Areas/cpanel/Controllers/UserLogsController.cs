using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class UserLogsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: cpanel/UserLogs
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Setting.Index")]

        public ActionResult Index()
        {
            return View(db.UserLogs.OrderByDescending(x=>x.CreatedAt
            ).Take(100).ToList());
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Setting.Index")]

        // GET: cpanel/UserLogs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserLog userLog = db.UserLogs.Find(id);
            if (userLog == null)
            {
                return HttpNotFound();
            }
            return View(userLog);
        }
        /*
        // GET: cpanel/UserLogs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: cpanel/UserLogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,TrakingSerial,CreatedBy,Form,Action,Message,CreatedAt")] UserLog userLog)
        {
            if (ModelState.IsValid)
            {
                db.UserLogs.Add(userLog);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(userLog);
        }

        // GET: cpanel/UserLogs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserLog userLog = db.UserLogs.Find(id);
            if (userLog == null)
            {
                return HttpNotFound();
            }
            return View(userLog);
        }

        // POST: cpanel/UserLogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,TrakingSerial,CreatedBy,Form,Action,Message,CreatedAt")] UserLog userLog)
        {
            if (ModelState.IsValid)
            {
                db.Entry(userLog).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(userLog);
        }

        // GET: cpanel/UserLogs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserLog userLog = db.UserLogs.Find(id);
            if (userLog == null)
            {
                return HttpNotFound();
            }
            return View(userLog);
        }

        // POST: cpanel/UserLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            UserLog userLog = db.UserLogs.Find(id);
            db.UserLogs.Remove(userLog);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        */
    }
}

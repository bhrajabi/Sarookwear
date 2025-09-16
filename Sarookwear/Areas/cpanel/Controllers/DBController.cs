using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class DBController : BaseController
    {
        public ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> BackUp()
        {
            string backupDIR = Server.MapPath("D:\\sarookwearDBBak");

            if (!System.IO.Directory.Exists(backupDIR))
            {
                System.IO.Directory.CreateDirectory(backupDIR);
            }
            try
            {
                string cmd = $"EXEC [DBback] '{db.Database.Connection.Database}','{Guid.NewGuid().ToString()}'";
                db.Database.ExecuteSqlCommand(System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction, cmd);

                await db.SaveChangesAsync();

                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت موفق", " با موفقیت انجام شد", AlertMessageType.success).Script,
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت موفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult RestoreDB(HttpPostedFileBase excelFile)
        {

            string filename = excelFile.FileName;
            string targetpath = Server.MapPath("~/Media/Files/DB/");
            excelFile.SaveAs(targetpath + filename);
            string pathToBAKile = targetpath + filename;

            try
            {
                string cmd = "USE master"+ Environment.NewLine +
                              "ALTER DATABASE Sarookwear SET SINGLE_USER WITH ROLLBACK IMMEDIATE" + Environment.NewLine +
                              "RESTORE DATABASE Sarookwear" + Environment.NewLine +
                              $"FROM DISK = '{pathToBAKile}'" + Environment.NewLine +
                              "WITH REPLACE";

                db.Database.ExecuteSqlCommand(System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction, cmd);

                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت موفق", " با موفقیت انجام شد", AlertMessageType.success).Script,
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new AlertData
                {
                    Script = Alert.Show("ثبت موفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                }, JsonRequestBehavior.AllowGet);
            }

        }
    }
}
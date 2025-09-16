using Plugins.P.Utility;
using P.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Configuration;

namespace Controllers
{
    [Authorize(Roles = "SupperAdmin")]
    public class FileManagerController : Controller
    {
        public ActionResult Index(string path = null)
        {
            path = path ?? ConfigurationManager.AppSettings["FileManagerRoot"];
            ViewData["path"] = path;
          
            return View(GetDirectories(path));
        }

        public ExplorerModel GetDirectories(string root = null)
        {
            string path = root;

            string realPath = Server.MapPath(@"~" + path);

            List<Dir> dires = new List<Dir>();
            IEnumerable<string> dirList = Directory.EnumerateDirectories(realPath);
            foreach (string item in dirList)
            {
                DirectoryInfo d = new DirectoryInfo(item);

                dires.Add(new Dir
                {
                    Id = (dires.Count) + 1,
                    DirName = Path.GetFileName(item),
                    DirAccessed = d.LastAccessTime,
                    Path = path,
                });
            }

            List<FileModel> files = new List<FileModel>();
            IEnumerable<string> fileList = Directory.EnumerateFiles(realPath);
            foreach (string file in fileList)
            {
                FileInfo f = new FileInfo(file);

                FileModel fileModel = new FileModel();

                if (f.Extension.ToLower() != "php" && f.Extension.ToLower() != "aspx"
                    && f.Extension.ToLower() != "asp")
                {
                    fileModel.FileName = Path.GetFileName(file);
                    fileModel.Path = path + "/" + Path.GetFileName(file);
                    fileModel.CategoryPath = path;
                    fileModel.FileAccessed = f.LastAccessTime;
                    fileModel.FileSizeText = (f.Length < 1024) ? f.Length.ToString() + " B" : f.Length / 1024 + " KB";

                    files.Add(fileModel);
                }
            }

            ExplorerModel model = new ExplorerModel(dires, files);
            model.Bredcrumbs = new List<Breadcrumbs>();
            var getPathItems = path.Split('/').Where(c => c.ToString() != "");

            //Add root
            foreach (var item in getPathItems)
            {
                Breadcrumbs b = new Breadcrumbs();

                if (model.Bredcrumbs.Count == 0)
                {
                    b.Name = "Home";
                    b.Url = "/" + item;
                }
                else
                {
                    b.Name = item;
                    b.Url = (model.Bredcrumbs[model.Bredcrumbs.Count - 1].Url + "/" + item + "/").Replace("//", "/");
                }

                model.Bredcrumbs.Add(b);
            }

            return model;
        }

        [HttpPost]
        public ActionResult AddFile(string fileName, string path)
        {
            string realPath = Server.MapPath(@"~" + path);

            if (!System.IO.File.Exists(realPath))
            {
                System.IO.File.WriteAllBytes(realPath + "\\" + fileName, new byte[0]);
            }

            return RedirectToAction("Index", new { path = path });
        }

        [HttpPost]
        public ActionResult AddDirectory(string directoryName, string path, string parent)
        {
            string realPath = Server.MapPath(@"~" + path);

            if (!System.IO.Directory.Exists(realPath + "\\" + directoryName))
            {
                System.IO.Directory.CreateDirectory(realPath + "\\" + directoryName);
            }
            return RedirectToAction("Index", new { path = path });
        }
        [HttpPost]
        public ActionResult Upload(List<HttpPostedFileBase> files, string path)
        {
            string realPath = Server.MapPath(@"~" + path);

            foreach (var item in files)
            {
                item.SaveAs(realPath + "\\" + item.FileName.ToGuidFileName());
            }
            return RedirectToAction("Index", new { path = path });
        }

        [HttpPost]
        public ActionResult DeleteDirectory(string path, string delete_item)
        {
            string realPath = Server.MapPath(@"~" + path + "\\" + delete_item);
            System.IO.Directory.Delete(realPath, true);

            return Redirect("/FManager/FileManager/Index?path=" + path);
        }
        [HttpPost]
        public ActionResult DeleteFile(string path, string delete_item)
        {
            string realPath = Server.MapPath(@"~" + path + "\\" + delete_item);
            System.IO.File.Delete(realPath);

            return Redirect("/FManager/FileManager/Index?path=" + path);
        }

        [HttpPost]
        public JsonResult ViewFile()
        {
            return Json(true);
        }
        [HttpPost]
        public FileResult Download(string path)
        {
            string file = Server.MapPath(@"~" + path);

            return File(file, "application/force-download", Path.GetFileName(file));
        }

    }
}
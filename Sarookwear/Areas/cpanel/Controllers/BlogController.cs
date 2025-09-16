using MVCapp.Areas.cpanel.Models.ViewModel;
using MVCapp.Helper.Filters;
using MVCapp.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MVCapp.Areas.cpanel.Controllers
{
    public class BlogController : BaseController
    {
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Blog.Index")]
        public async Task<ActionResult> Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1)
        {
            var List = await db.Blogs.ToListAsync();

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.Title.Contains(search_text)).ToList();
            }
            if (fpid > -1)
            {
                List = List.Where(c => c.Id == fpid).ToList();
            }

            int ListCount = List.Count();

            List = Order == 1 ?
               OrderCodition == 1 ? List.OrderByDescending(c => c.Id).ToList() : List.OrderBy(c => c.Id).ToList() :
               OrderCodition == 1 ? List.OrderByDescending(c => c.Title).ToList() : List.OrderBy(c => c.Title).ToList();

            List = List.Skip((page - 1) * page_size).Take(page_size).ToList();

            var model = new PagingList
            {
                Entity = List,
                PagingItems = GetPageItems(ListCount, page_size, page)
            };

            ViewData["Start"] = model.PagingItems.Start;

            if (Request.IsAjaxRequest())
            {
                var result = new
                {
                    List = this.RenderPartialToString("_List", List),
                    Count = List.Count(),
                    Paging = this.RenderPartialToString("_Paging", model.PagingItems),
                };

                return Json(result);
            }
            else
                return View(model);

        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Blog.Create")]
        public ActionResult Create()
        {
            return View(new Blog());
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Blog.Create")]
        [HttpPost]
        public ActionResult Create(Blog model, List<string> pic, int mainpic)
        {
            model.Date = DateTime.Now;
            model.AliasName = model.Title.NameToAlias();
            var blog = db.Blogs.Add(model);

            for (int i = 0; i < pic.Count; i++)
            {
                blog.Images.Add(new BlogImages
                {
                    Path = pic[i],
                    Published = true,
                    IsMain = mainpic == i
                });
            }

            if (db.SaveChanges() > 0)
            {
                return Json(new AlertData
                {
                    Success = true,
                    Script = Alert.Show("ثبت موفق", "ثبت با موفقیت انجام شد", AlertMessageType.success).Script,
                });
            }
            else
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = Alert.Show("ثبت ناموفق", "خطایی رخ داده است", AlertMessageType.error).Script,
                });
            }
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Blog.Edit")]
        public ActionResult Edit(int id)
        {
            return View(db.Blogs.Find(id));
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Blog.Edit")]
        [HttpPost]
        public ActionResult Edit(Blog model, List<string> pic, int mainpic)
        {
            int blogId = model.Id;
            model.AliasName = model.Title.NameToAlias();
            db.Entry(model).State = EntityState.Modified;

            var blog = db.Blogs.Find(blogId);

            db.BlogImages.RemoveRange(db.BlogImages.Where(c => c.BlogId == blogId));

            for (int i = 0; i < pic.Count; i++)
            {
                blog.Images.Add(new BlogImages
                {
                    Path = pic[i],
                    Published = true,
                    IsMain = mainpic == i
                });
            }


            if (db.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [ClaimsAuthorize(claimType: "Permission", claimValue: "Blog.Delete")]
        public ActionResult Delete(int id)
        {
            Blog obj = db.Blogs.Find(id);

            db.Blogs.Remove(obj);

            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }

}
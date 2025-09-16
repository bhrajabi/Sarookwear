using Microsoft.AspNet.Identity;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;

namespace System.Web.Mvc
{
    public abstract class ResourceWebViewPage<T> : WebViewPage<T>
    {
        ApplicationDbContext db = new ApplicationDbContext();

        public IQueryable<SlideShow> SlideShows => db.SlideShows.Where(x => x.Published).OrderBy(x => x.DisplayOrder);

        public Dictionary<tblProductCategory, bool> MenuList { get; set; }

        public List<tblProductCategory> CategoryList { get; set; }

        public List<tblProduct> ProductsList { get; set; }

        public List<tblProductCategory> path;

        public List<tblProduct> ModelList;

        public string GetLanguageId()
        {
            if (Request.Cookies["LanguageId"] != null)
                return Request.Cookies["LanguageId"].Value;

            return "fa";
        }

        public IEnumerable<OrderStatus> GetOrderStatus()
        {
            return db.OrderStatus.AsEnumerable();
        }

        public bool UserIsConnected
        {
            get
            {
                return Account != null;
            }
        }

        public ApplicationUser Account
        {
            get
            {
                if (!User.Identity.IsAuthenticated) return null;
                var user = db.Users.Find(User.Identity.GetUserId());
                return user;
            }
        }

        public string UserInfo()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = db.Users.Find(User.Identity.GetUserId());
                if (!string.IsNullOrEmpty(user.FirstName) && !string.IsNullOrEmpty(user.LastName))
                {
                    return string.Concat(user.FirstName, " ", user.LastName);
                }
                else
                {
                    return user.UserName;
                }
            }

            return "";
        }

        public ApplicationUser CurrentUser()
        {
            if (User.Identity.IsAuthenticated)
            {
                return db.Users.Find(User.Identity.GetUserId());
            }
            else
            {
                return null;
            }
        }

        public ResourceWebViewPage()
        {
            ProductsList = new List<tblProduct>();
            path = new List<tblProductCategory>();
            CategoryList = new List<tblProductCategory>();
        }

        public tblProductCategory Category(int id)
        {
            return db.ProductCategories.Find(id);
        }

        public IQueryable<tblProductCategory> Groups(int? parentId = null)
        {
            var q1 = from c in db.ProductCategories
                     where c.Shopping && c.published && c.fpid == parentId
                     orderby c.sortedId
                     select c;

            return q1;
        }

        public IQueryable<tblProductCategory> ProductCategories()
        {
            var q1 = from c in db.ProductCategories
                     where c.Shopping && c.published
                     orderby c.sortedId
                     select c;

            return q1;
        }

        public Dictionary<tblProductCategory, bool> GetMenuGroup(List<tblProductCategory> g, bool flag = false)
        {
            if (flag)
                MenuList = new Dictionary<tblProductCategory, bool>();

            foreach (var item in g.Where(c => c.Shopping && c.published).OrderBy(c => c.sortedId))
            {
                if (item.Childrens.Any())
                {
                    MenuList.Add(item, true);

                    GetMenuGroup(item.Childrens.OrderBy(c => c.sortedId).ToList());
                }
                else
                {
                    MenuList.Add(item, false);
                }

            }

            return MenuList;
        }

        private IList<tblProductCategory> _AllParentsList = new List<tblProductCategory>();

        public IEnumerable<tblProductCategory> AllParents(int id)
        {
            var find = db.ProductCategories.Find(id);

            while (find.fpid != null)
            {
                find = db.ProductCategories.Find(find.fpid);
                _AllParentsList.Add(find);
            }


            return _AllParentsList.Reverse();
        }

        public IEnumerable<tblProduct> CategoryProducts(int? categoryID)
        {
            var products = from p in db.Products
                           where p.categoryId == categoryID && p.published && p.ColorSizeStocks.Any()
                           select p;

            return products;
        }

        public string CreateCaptcha()
        {
            (string result, int number) = GenerateCaptcha();

            var captchas = GetCaptchas();
            Session[$"CaptchaResult_{captchas.Count + 1}"] = number;

            return result;
        }

        private List<string> GetCaptchas()
        {
            var captchas = new List<string>();

            foreach (string key in Session.Keys)
            {
                if (key.StartsWith("CaptchaResult_"))
                {
                    captchas.Add(Session[key].ToString());
                }
            }

            return captchas;
        }

        private int GenerateRandomNo()
        {
            int _min = 10000;
            int _max = 99999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }

        public (string, int) GenerateCaptcha()
        {
            var number = GenerateRandomNo();
            string text = number.ToString();

            Bitmap bitmap = new Bitmap(1, 1);
            Font font = new Font("Arial", 38, FontStyle.Strikeout, GraphicsUnit.Pixel);
            Graphics graphics = Graphics.FromImage(bitmap);
            int width = (int)graphics.MeasureString(text, font).Width;
            int height = (int)graphics.MeasureString(text, font).Height;
            bitmap = new Bitmap(bitmap, new Size(width, height));
            graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            graphics.DrawString(text, font, new SolidBrush(Color.FromArgb(179, 56, 56)), 0, 0);
            graphics.Flush();
            graphics.Dispose();

            for (int x = 0; x < bitmap.Height; ++x)
                bitmap.SetPixel(x, x, Color.FromArgb(179, 56, 56));

            for (int x = 0; x < bitmap.Height; ++x)
                bitmap.SetPixel(x, 10, Color.FromArgb(179, 56, 56));

            for (int x = 0; x < bitmap.Height; ++x)
                bitmap.SetPixel(35, x, Color.FromArgb(179, 56, 56));

            for (int x = 0; x < bitmap.Height; ++x)
                bitmap.SetPixel(15, x, Color.FromArgb(179, 56, 56));

            string captchaImage = "";
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] byteImage = ms.ToArray();

                Convert.ToBase64String(byteImage);
                captchaImage = "data:image/jpg;base64," + Convert.ToBase64String(byteImage);

            }

            return (captchaImage, number);
        }

        public IEnumerable<tblProduct> NewProducts(List<tblProduct> products = null, int categoryID = -1)
        {
            if (products != null)
                ProductsList = products;

            var List = ProductsList.Where(c => c.isNew == true).OrderByDescending(c => c.visited).Take(20).AsEnumerable();


            if (categoryID > -1)
            {
                List = List.Where(c => c.categoryId == categoryID);
            }
            return List.Take(20);
        }

        public IEnumerable<tblProduct> MostVisited(List<tblProduct> products = null, int categoryID = -1)
        {
            if (products != null)
                ProductsList = products;

            var List = ProductsList.OrderByDescending(c => c.visited).Take(20).AsEnumerable();

            if (categoryID > -1)
            {
                List = List.Where(c => c.categoryId == categoryID);
            }
            return List;
        }

        public IEnumerable<tblProduct> Featured(List<tblProduct> products = null, int categoryID = -1)
        {
            if (products != null)
                ProductsList = products;

            var List = ProductsList.Where(c => c.isFeatured).OrderByDescending(c => c.visited).Take(20).AsEnumerable();

            if (categoryID > -1)
            {
                List = List.Where(c => c.categoryId == categoryID);
            }
            return List;
        }

        public IEnumerable<tblProduct> CategoryProductsList(int categoryID = -1, bool flag = false)
        {
            var List = ProductsList;

            if (categoryID > -1)
            {
                List = List.Where(c => c.categoryId == categoryID).ToList();
            }

            return List;
        }

        public IEnumerable<tblProduct> RandomProducts(List<tblProduct> products = null, int categoryID = -1, bool flag = false)
        {
            if (products != null)
                ProductsList = products;

            var List = ProductsList;

            if (categoryID > -1)
            {
                List = List.Where(c => c.categoryId == categoryID).ToList();
            }

            return List.OrderBy(n => Guid.NewGuid()).Select(x => x).Take(20);
        }

        public IEnumerable<tblProduct> GetCategoryProducts(int id = 2, bool isNew = false, bool mostVisited = false)
        {
            var Groups = db.ProductCategories.AsNoTracking().Where(c => c.Shopping && c.fid == id && c.lang == "fa" && c.published);

            List<string> lstData = new List<string>();

            foreach (var item in Groups)
            {
                ProductsList = new List<tblProduct>();
                ModelList = new List<tblProduct>();
                var plist = fillAllSubProduct(item);

                if (isNew)
                    plist = plist.OrderByDescending(c => c.id).ToList();

                if (mostVisited)
                    plist = plist.OrderByDescending(c => c.visited).ToList();

                ModelList.AddRange(plist);
            }

            return ModelList != null ? ModelList.Take(30) : null;
        }

        private List<tblProduct> fillAllSubProduct(tblProductCategory category)
        {
            foreach (var items in category.Childrens)
            {
                var list = items.Products.Where(c => c.tblProductCategory.Shopping && c.published == true);
                var result = list.OrderBy(n => Guid.NewGuid()).Select(x => x).Take(6);

                ProductsList.AddRange(result);
                fillAllSubProduct(items);
            }

            return ProductsList.ToList();
        }

        public List<tblProduct> GetProducts()
        {
            var cats = db.ProductCategories.AsNoTracking().AsEnumerable().Where(c => c.Products.Count > 0).Select(c => c.Products);
            foreach (var item in cats)
                ProductsList.AddRange(item);
            return ProductsList;
        }

        public List<tblProduct> GetProductsFromCategory(int categoryId, bool isNew = true, bool mostVisited = true)
        {
            ProductsList = new List<tblProduct>();

            var category = db.ProductCategories.Find(categoryId);

            var plist = fillAllSubProduct(category);

            plist = plist.OrderByDescending(c => c.id).ToList();

            if (isNew)
                plist = plist.Where(c => c.isNew == true).ToList();

            if (mostVisited)
                plist = plist.OrderByDescending(c => c.visited).ToList();

            return plist.OrderBy(n => Guid.NewGuid()).Select(x => x).ToList();
        }

        public List<tblProductCategory> GetParent(tblProductCategory cat)
        {
            if (cat.Parent != null)
            {
                path.Add(cat);
                GetParent(cat.Parent);
            }
            return path;
        }

        public DateTime FirstDateOfMonth()
        {
            var pc = new PersianCalendar();
            return pc.ToDateTime(pc.GetYear(DateTime.Now), pc.GetMonth(DateTime.Now), 1, 0, 0, 0, 0).Date;
        }

        public string GetUserId
        {
            get
            {
                return User.Identity.GetUserId();
            }
        }

        public tblSetting R
        {
            get => db.tblSettings.ToList().Select(x => new tblSetting
            {
                IsShopping = x.IsShopping,
                AddToCart = x.AddToCart,
                OnlyShopingUser = x.OnlyShopingUser,
                MinimumOrderTotal = x.MinimumOrderTotal,
                FreeShippingValue = x.FreeShippingValue,
                CurrencyId = x.IsRial ? "ریال" : "تومان",
                IsRial = x.IsRial
            }).FirstOrDefault();
        }



        public CategorySpecificationItem Attrib(int id)
        {
            return db.CategorySpecificationItems.Find(id);
        }

    }
}
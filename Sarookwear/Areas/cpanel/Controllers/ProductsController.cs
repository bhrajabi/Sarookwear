using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Helper.Filters;
using Sarookwear.Models.DBModels;
using Sarookwear.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Sarookwear.Areas.cpanel.Controllers
{
    public class ProductsController : BaseController
    {

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.Index")]
        public ActionResult Index(int page_size = 20, int page = 1, string search_text = null, int Order = 1, int OrderCodition = 1, int fpid = -1, int Price = -1, int Published = -1)
        {
            db.Configuration.AutoDetectChangesEnabled = false;

            var List = db.Products.AsNoTracking().AsEnumerable().Where(c => c.lang == GetLanguageId());

            db.Configuration.AutoDetectChangesEnabled = true;

            if (!string.IsNullOrEmpty(search_text))
            {
                List = List.Where(c => c.name.ToLower().Contains(search_text.ToLower()) || c.id.ToString().Contains(search_text)).ToList();
            }
            if (fpid > -1)
            {
                List = List.Where(c => c.categoryId == fpid).ToList();
            }

            if (Price == 0)
            {
                List = List.Where(c => c.newPrice > 0).ToList();
            }

            if (Price == 1)
            {
                List = List.Where(c => c.newPrice <= 0).ToList();
            }

            if (Published == 0)
            {
                List = List.Where(c => c.published).ToList();
            }
            else if (Published == 1)
            {
                List = List.Where(c => !c.published).ToList();
            }

            int ListCount = List.Count();
            List = Order == 1 ?
               OrderCodition == 1 ? List.OrderByDescending(c => c.id).ToList() : List.OrderBy(c => c.id).ToList() :
               OrderCodition == 1 ? List.OrderByDescending(c => c.name).ToList() : List.OrderBy(c => c.name).ToList();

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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.Create")]
        public ActionResult Create()
        {
            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(tblProduct p, HttpPostedFileBase masterImage, List<HttpPostedFileBase> Pictures)
        {
            var check = string.Join(";", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));

            if (ModelState.IsValid)
            {
                string FileName = string.Empty;

                if (masterImage != null)
                {
                    FileName = Guid.NewGuid().ToString() + Path.GetExtension(masterImage.FileName);
                    p.masterImage = @"/Media/products/" + FileName;
                    p.thumbnileImage = @"/Media/products/Thumbnil/" + FileName;
                    p.mediumImage = @"/Media/products/medium/" + FileName;
                }
                if (p.spec != null && p.spec.Substring(0, 1) == ",")
                    p.spec = p.spec.Remove(0, 1);


                p.lang = GetLanguageId();

                if (p.DiscountId > 0)
                {
                    var findDiscount = db.Discounts.Find(p.DiscountId);

                    p.oldPrice = p.newPrice;
                    p.newPrice = p.newPrice - ((p.newPrice * findDiscount.Percent) / 100);
                }

                var added = db.Products.Add(p);

                //Options
                var options = p.OptionSpec.Where(c => c.Id > 0);
                foreach (var item in options)
                {
                    db.ProductOptions.Add(new ProductOption { CategorySpecificationItemsId = item.Id, ProductId = p.id, Price = item.Price, Stock = item.Stock });

                }
                if (masterImage != null)
                {
                    //Master image
                    string pathMaster = Server.MapPath("~") + "Media\\products\\" + FileName;

                    // masterImage.InputStream.ResizeMasterImage(900, 900, pathMaster, background);

                    masterImage.InputStream.ResizeImage(800, 878, pathMaster);

                    //medium image
                    string pathmedium = Server.MapPath("~") + "Media\\products\\medium\\" + FileName;
                    masterImage.InputStream.ResizeImage(593, 651, pathmedium);

                    //Thumbnil image
                    string pathThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + FileName;
                    masterImage.InputStream.ResizeImage(277, 369, pathThumbnil);
                }
                //More Pic

                if (Pictures != null && Pictures[0] != null)
                    foreach (var item in Pictures)
                    {
                        string pid = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName);

                        p.tblProductMoreImages.Add(new tblProductMoreImage
                        {
                            image = @"/Media/products/" + pid,
                            thumbnil = @"/Media/products/Thumbnil/" + pid,
                            mediumImage = @"/Media/products/medium/" + pid,
                        });

                        //More Master image
                        string pathMoreMaster = Server.MapPath("~") + "Media\\products\\" + pid;

                        // item.InputStream.ResizeMasterImage(900, 900, pathMoreMaster, background); //More Thumbnil image

                        item.SaveAs(pathMoreMaster);

                        string pathMoreThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + pid;
                        item.InputStream.ResizeImage(277, 369, pathMoreThumbnil);

                        //medium image
                        string pathMoremedium = Server.MapPath("~") + "Media\\products\\medium\\" + pid;
                        item.InputStream.ResizeImage(593, 651, pathMoremedium);

                    }
                if (await db.SaveChangesAsync() > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    var product = await db.Products.FindAsync(p.id);
                    return View(product);
                }
            }

            return View();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.Edit")]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var product = await db.Products.FindAsync(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            if (product.DiscountId > 0)
            {
                product.newPrice = product.oldPrice ?? 0;
            }

            return View(product);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(tblProduct p, HttpPostedFileBase masterImage, List<HttpPostedFileBase> Pictures)
        {
            if (ModelState.IsValid)
            {
                string FileName = string.Empty;

                if (masterImage != null)
                {
                    FileName = Guid.NewGuid().ToString() + Path.GetExtension(masterImage.FileName);
                    p.masterImage = @"/Media/products/" + FileName;
                    p.thumbnileImage = @"/Media/products/Thumbnil/" + FileName;
                    p.mediumImage = @"/Media/products/medium/" + FileName;
                }
                if (p.spec != null && p.spec.Substring(0, 1) == ",")
                    p.spec = p.spec.Remove(0, 1);

                if (p.DiscountId > 0)
                {
                    var findDiscount = db.Discounts.Find(p.DiscountId);

                    p.oldPrice = p.newPrice;
                    p.newPrice = p.newPrice - ((p.newPrice * findDiscount.Percent) / 100);
                }


                db.Entry(p).State = EntityState.Modified;

                if (masterImage != null)
                {
                    //Master image
                    string pathMaster = Server.MapPath("~") + "Media\\products\\" + FileName;

                    // masterImage.InputStream.ResizeMasterImage(900, 900, pathMaster, background);
                    masterImage.InputStream.ResizeImage(800, 878, pathMaster);

                    //medium image
                    string pathmedium = Server.MapPath("~") + "Media\\products\\medium\\" + FileName;
                    masterImage.InputStream.ResizeImage(593, 651, pathmedium);

                    //Thumbnil image
                    string pathThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + FileName;
                    masterImage.InputStream.ResizeImage(277, 369, pathThumbnil);
                }
                //More Pic

                if (Pictures != null && Pictures[0] != null)
                    foreach (var item in Pictures)
                    {
                        string pid = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName);

                        tblProductMoreImage more = new tblProductMoreImage
                        {
                            productId = p.id,
                            image = @"/Media/products/" + pid,
                            thumbnil = @"/Media/products/Thumbnil/" + pid,
                            mediumImage = @"/Media/products/medium/" + pid,
                        };

                        db.tblProductMoreImages.Add(more);

                        //More Master image
                        string pathMoreMaster = Server.MapPath("~") + "Media\\products\\" + pid;

                        // item.InputStream.ResizeMasterImage(900, 900, pathMoreMaster, background); //More Thumbnil image

                        item.SaveAs(pathMoreMaster);

                        string pathMoreThumbnil = Server.MapPath("~") + "Media\\products\\Thumbnil\\" + pid;
                        item.InputStream.ResizeImage(277, 369, pathMoreThumbnil);

                        //medium image
                        string pathMoremedium = Server.MapPath("~") + "Media\\products\\medium\\" + pid;
                        item.InputStream.ResizeImage(593, 651, pathMoremedium);

                    }

                //Options

                var items = db.ProductOptions.Where(c => c.ProductId == p.id);
                db.ProductOptions.RemoveRange(items);
                var options = p.OptionSpec.Where(c => c.Id > 0);

                foreach (var item in options)
                {
                    db.ProductOptions.Add(new ProductOption { CategorySpecificationItemsId = item.Id, ProductId = p.id, Price = item.Price, Stock = item.Stock });

                }

                if (await db.SaveChangesAsync() > 0)
                {
                    return RedirectToAction("Index");
                }
            }


            return RedirectToAction("Edit", p.id);
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.RemoveImage")]
        public ActionResult RemoveImage(int id)
        {
            var findImage = db.tblProductMoreImages.Find(id);
            db.tblProductMoreImages.Remove(findImage);

            return DBSave();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.Delete")]
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var product = await db.Products.FindAsync(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            db.Products.Remove(product);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        //[ClaimsAuthorize(claimType: "Permission", claimValue: "Products.ImportFromExcel")]
        //public ActionResult ImportFromExcel(HttpPostedFileBase excelFile, string id)
        //{
        //    if (excelFile != null)
        //    {
        //        if (excelFile.ContentType == "application/vnd.ms-excel" || excelFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        //        {
        //            string filename = excelFile.FileName;
        //            string targetpath = Server.MapPath("~/Areas/cpanel/Content/Files/Excel/");
        //            excelFile.SaveAs(targetpath + filename);
        //            string pathToExcelFile = targetpath + filename;

        //            var List = new ExcelToGrid.IO().ImportFromFile(pathToExcelFile);
        //            var model = new ExcelImport();
        //            model.Items = new List<Spec>();
        //            int Id = id.ToInt32();
        //            var findGroup = db.tblProductCategories.Find(Id);

        //            var m = new CategorySpec();
        //            m.Category = findGroup;

        //            foreach (DataRow row in List.AsEnumerable())
        //            {
        //                var ID = row[0].ToString();
        //                if (string.IsNullOrEmpty(ID))
        //                {
        //                    break;
        //                }
        //                if (row[0] != null && row[1] != null)
        //                {
        //                    try
        //                    {
        //                        if (row[1].ToString() == "Yes" || row[1].ToString() == "yes")
        //                        {
        //                            row[1] = "دارد";
        //                        }
        //                        if (row[1].ToString() == "No" || row[1].ToString() == "no")
        //                        {
        //                            row[1] = "ندارد";
        //                        }
        //                        model.Items.Add(new Spec
        //                        {
        //                            Title = row[0].ToString(),
        //                            Value = row[1].ToString(),
        //                        });

        //                    }
        //                    catch (Exception ex)
        //                    {
        //                    }
        //                }
        //            }

        //            m.Spec = string.Join(",", model.Items.Select(c => c.Value));

        //            return Json(new AlertData
        //            {
        //                Success = true,
        //                Html = this.RenderPartialToString("_CategorySpec", m),
        //                Model = m.Spec
        //            });
        //        }

        //    }
        //    return View();
        //}

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.SavePaublish")]
        public ActionResult SavePaublish(int id, bool f)
        {
            var find = db.Products.Find(id);
            find.published = f;
            return DBSave();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.SavePaublish")]
        public ActionResult SavePrice(int id, long price)
        {
            var find = db.Products.Find(id);
            if (find.newPrice == price) return Json(new AlertData
            {
                Success = true,
                Script = Alert.Show("ثبت موفق", "ثبت با موفقیت انجام شد", AlertMessageType.success).Script,
            });

            find.newPrice = price;
            return DBSave();
        }

        public ActionResult saveCallForPrice(int id, bool f)
        {
            var find = db.Products.Find(id);
            find.CallForPrice = f;
            return DBSave();
        }


        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.CopySpec")]
        public ActionResult CopySpec(int id)
        {
            var find = db.Products.Find(id);
            List<ProductOption> options = find.ProductOptions.ToList();

            foreach (var item in find.tblProductCategory.Products.Where(c => c.id != id))
            {
                options = (from p in options
                           select new ProductOption
                           {
                               ProductId = item.id,
                               CategorySpecificationItemsId = p.CategorySpecificationItemsId,
                               Price = p.Price,
                               Stock = p.Stock
                           }).ToList();

                db.ProductOptions.AddRange(options);
            }

            return DBSave();
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.Copy")]
        public async Task<ActionResult> Copy(int id)
        {
            var product = await db.Products.FindAsync(id);

            var added = db.Products.Add(new Sarookwear.Models.DBModels.tblProduct
            {
                aliasName = product.aliasName + "_Copy",
                name = product.name + "_Copy",
                buyAvailable = product.buyAvailable,
                categoryId = product.categoryId,
                Code = product.Code,
                description = product.description,
                Discount = product.Discount,
                ForSale = product.ForSale,
                garanti = product.garanti,
                Important = product.Important,
                isCompare = product.isCompare,
                isFeatured = product.isFeatured,
                isNew = product.isNew,
                lable = product.lable,
                lang = product.lang,
                masterImage = product.masterImage,
                mediumImage = product.mediumImage,
                metaDesc = product.metaDesc,
                metaKey = product.metaKey,
                newPrice = product.newPrice,
                numberSale = product.numberSale,
                oldPrice = product.oldPrice,
                registerDate = DateTime.Now,
                sDescription = product.sDescription,
                spec = product.spec,
                status = product.status,
                thumbnileImage = product.thumbnileImage,
                published = false,

            });

            foreach (var item in product.ProductOptions)
            {
                added.ProductOptions.Add(new ProductOption
                {
                    CategorySpecificationItemsId = item.CategorySpecificationItemsId,
                    Price = item.Price,
                    Stock = item.Price
                });
            }
            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.saveColorSizeStock")]
        public ActionResult saveColorSizeStock()
        {
            long id = Request.Form["id"].ToInt64();
            int color = Request.Form["color"].ToInt32();
            int size = Request.Form["size"].ToInt32();
            int stock = Request.Form["stock"].ToInt32();
            int price = Request.Form["price"].ToInt32();
            string image = Request.Form["image"].ToString();

            tblProduct product = db.Products.Find(id);
            if (product.ColorSizeStocks.SingleOrDefault(c => c.ColorId == color && c.SizeId == size) == null)
            {
                product.ColorSizeStocks.Add(new ColorSizeStock
                {
                    ColorId = color,
                    SizeId = size,
                    Stock = stock,
                    Price = price,
                    Image = image
                });
                if (db.SaveChanges() > 0)
                {
                    return Json(new AlertData
                    {
                        Success = true,
                        Script = Alert.Show("ثبت موفق", "ثبت با موفقیت انجام شد", AlertMessageType.success).Script,
                        Html = this.RenderPartialToString("_ColorSizeTable", product.ColorSizeStocks)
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
            else
            {
                return Json(new AlertData
                {
                    Success = false,
                    Script = Alert.Show("ثبت ناموفق", "مورد انتخابی در لیست موجود میباشد", AlertMessageType.error).Script,
                    Html = this.RenderPartialToString("_ColorSizeTable", product.ColorSizeStocks)
                });
            }
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.deleteColorStock")]
        public ActionResult deleteColorStock()
        {
            long id = Request.Form["id"].ToInt64();

            ColorSizeStock stock = db.ColorSizeStocks.Find(id);
            var productStocks = stock.Product.ColorSizeStocks;

            db.ColorSizeStocks.Remove(stock);

            if (db.SaveChanges() > 0)
            {
                return Json(new AlertData
                {
                    Success = true,
                    Script = Alert.Show("ثبت موفق", "حذف با موفقیت انجام شد", AlertMessageType.success).Script,
                    Html = this.RenderPartialToString("_ColorSizeTable", productStocks)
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

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.saveColorSizeStock")]
        public ActionResult SaveStock()
        {

            var id = Request.Form["id"].ToInt64();
            var stockValue = Request.Form["value"].ToInt32();

            var stock = db.ColorSizeStocks.Find(id);
            stock.Stock = stockValue;

            db.Entry(stock).State = EntityState.Modified;
            db.SaveChanges();

            return Json(new AlertData
            {
                Success = true,
                Script = Alert.Show("ثبت موفق", "موجودی بروزرسانی شد", AlertMessageType.success).Script,
            });
        }

        [ClaimsAuthorize(claimType: "Permission", claimValue: "Products.saveColorSizeStock")]
        public ActionResult SaveEffectivePrice()
        {
            var id = Request.Form["id"].ToInt64();
            var stockPrice = Request.Form["value"].ToInt32();

            var stock = db.ColorSizeStocks.Find(id);
            stock.Price = stockPrice;

            db.Entry(stock).State = EntityState.Modified;
            db.SaveChanges();

            return Json(new AlertData
            {
                Success = true,
                Script = Alert.Show("ثبت موفق", "تاثیر قیمت بروزرسانی شد", AlertMessageType.success).Script,
            });
        }
    }
}
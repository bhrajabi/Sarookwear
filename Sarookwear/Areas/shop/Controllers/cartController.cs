using Microsoft.AspNet.Identity;
using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Areas.Mobile;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Areas.Mobile.Services;
using Sarookwear.Models.DBModels;
using SmsIrRestful;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;
using static CartViewModel;

namespace Sarookwear.Areas.shop.Controllers
{
    public class CartController : BaseController
    {
        private readonly ICartService cartService;
        private readonly IUserLogService userLogService;
        private readonly IOrderService orderService;
        private readonly IUserService userService;
       

        private string Key = "Passw0rd";

        public CartController()
        {
            userLogService = new UserLogService();
            cartService = new CartService();
            orderService = new OrderService();
            userService = new UserService();
            
        }


        public ActionResult Index()
        {
            var model = cartService.GetCartItems(User.Identity.GetUserId(), CartItemsInCookies());
            return View(model);
        }

        [HttpPost]
        public ActionResult AddToCart(int Id, byte Count, int varId)
        {
            try
            {
                var cartItem = "Cart_" + Id.ToString() + "_" + varId;

                if (Request.Cookies.AllKeys.Contains(cartItem))
                {
                    //ویرایش کوکی
                    if (Count == 1)
                    {
                        Request.Cookies[cartItem].Value = (Convert.ToInt32(Request.Cookies[cartItem].Value) + 1).ToString();
                    }
                    else
                    {
                        Request.Cookies[cartItem].Value = Count.ToString();
                    }

                    string cookieValue = Request.Cookies[cartItem].Value;
                    var cookie = new HttpCookie(cartItem, cookieValue);
                    cookie.Expires = DateTime.Now.AddMonths(1);
                    cookie.HttpOnly = true;
                    Response.Cookies.Set(cookie);

                }
                else
                {
                    //افزودن کوکی جدید
                    var cookie = new HttpCookie(cartItem, Count.ToString());
                    cookie.Expires = DateTime.Now.AddMonths(1);
                    cookie.HttpOnly = true;
                    Response.Cookies.Add(cookie);
                }
                return Json(new AlertData()
                {
                    Success = true,
                    Script = ToastMessage.Show("توجه", "کالا به سبد خرید شما اضافه شد.", AlertMessageType.success).Script,
                    Count = CartCount()
                });

            }
            catch (Exception)
            {
                return Json(new AlertData()
                {
                    Success = false,
                    Script = ToastMessage.Show("توجه", "کالا به سبد خرید شما اضافه نشد.", AlertMessageType.error).Script,
                    Html = ""
                });
            }

        }

        public ActionResult UpdateCart(int Id, byte Count, int varId)
        {
            try
            {
                var cartItem = "Cart_" + Id.ToString() + "_" + varId;

                var findProduct = db.Products.Find(Id);

                var check = db.ColorSizeStocks.Find(varId);

                if (check.Stock <= Count)
                {
                    return Json(new AlertData()
                    {
                        Success = false,
                        Script = ToastMessage.Show("توجه", "عدم موجودی تعداد درخواستی", AlertMessageType.error).Script,
                        Html = ""
                    });
                }

                if (Request.Cookies.AllKeys.Contains(cartItem))
                {
                    //ویرایش کوکی
                    Request.Cookies[cartItem].Value = Count.ToString();
                    string cookieValue = Request.Cookies[cartItem].Value;
                    var cookie = new HttpCookie(cartItem, cookieValue);
                    cookie.Expires = DateTime.Now.AddMonths(1);
                    cookie.HttpOnly = true;
                    Response.Cookies.Set(cookie);

                }
                else
                {
                    //افزودن کوکی جدید
                    var cookie = new HttpCookie(cartItem, Count.ToString());
                    cookie.Expires = DateTime.Now.AddMonths(1);
                    cookie.HttpOnly = true;
                    Response.Cookies.Add(cookie);
                }
                return Json(new AlertData()
                {
                    Success = true,
                    Script = ToastMessage.Show("توجه", "ویرایش سبد خرید شما با موفقیت انجام شد", AlertMessageType.success).Script,
                    Count = CartCount()
                });

            }
            catch (Exception)
            {
                return Json(new AlertData()
                {
                    Success = false,
                    Script = ToastMessage.Show("توجه", "خطایی در ثبت ویرایش سبد خرید رخ داده است", AlertMessageType.error).Script,
                    Html = ""
                });
            }

        }

        public int CartCount()
        {
            var userId = GetCurrentUser == null ? "" : GetCurrentUser.Id;
            var cartData = cartService.GetCartItems(userId, CartItemsInCookies());
            return cartData != null ? cartData.Carts.Count : 0;
        }

        [Authorize]
        public ActionResult Review()
        {
            var user = db.Users.Find(User.Identity.GetUserId());

            if (user == null)
            {
                return Redirect("/mobile/account/user-profile?url=/cart");
            }

            if (!string.IsNullOrEmpty(user.Address) && !string.IsNullOrEmpty(user.Mobile) && !string.IsNullOrEmpty(user.PostalCode) && !string.IsNullOrEmpty(user.City) && !string.IsNullOrEmpty(user.Proviance))
            {
                return View(cartService.GetCartItems(user.Id, CartItemsInCookies().ToList()));
            }
            else
                return Redirect("/shop/account/editprofile?url=/cart/review");
        }

        [HttpPost]
        public ActionResult RemoveCart(int Id, int varId)
        {
            try
            {
                string CartId = "Cart_" + Id.ToString() + "_" + varId;

                if (Request.Cookies.AllKeys.Contains(CartId))
                {

                    Response.Cookies[CartId].Expires = DateTime.Now.AddDays(-1);
                    Request.Cookies.Remove(CartId);
                    return Json(new AlertData()
                    {
                        Success = true,
                        Script = ToastMessage.Show("توجه", "کالا از سبد خرید شما حذف شد.", AlertMessageType.success).Script,
                        Count = CartCount()
                    });
                }
                else
                {
                    return Json(new AlertData()
                    {
                        Success = false,
                        Script = ToastMessage.Show("توجه", "امکان حذف کالا از سبد خرید وجود ندارد", AlertMessageType.warning).Script,
                        Count = CartCount()
                    });
                }
            }
            catch (Exception)
            {
                return Json(new AlertData()
                {
                    Success = false,
                    Script = MessageBox.Show("کالا از سبد خرید شما حذف نشد.", MessageType.Error).Script,
                    Html = ""
                });
            }
        }

        public async Task<ActionResult> AddToFavorite(long productId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new AlertData()
                {
                    Success = false,
                    ReturnFlag = 2,
                    Script = ToastMessage.Show("توجه", "ابتدا وارد حساب کاربری خود شوید", AlertMessageType.info).Script,
                });
            }
            string userID = GetUserId();
            var find = db.ProductFavorites.SingleOrDefault(c => c.ProductId == productId && c.UserId == userID);
            string message = string.Empty;
            int type = 0;

            if (find == null)
            {
                db.ProductFavorites.Add(new ProductFavorite { ProductId = productId, UserId = userID });
                message = "کالا به لیست مورد علاقه شما اضافه شد.";
                type = 1;
            }
            else
            {
                db.ProductFavorites.Remove(find);
                message = "کالا از لیست مورد علاقه شما حذف شد.";
                type = 0;
            }

            if (await db.SaveChangesAsync() > 0)
            {
                return Json(new AlertData()
                {
                    Success = true,
                    ReturnFlag = type,
                    Script = ToastMessage.Show("توجه", message, AlertMessageType.success).Script,
                });
            }
            else
            {
                return Json(new AlertData()
                {
                    Success = false,
                    Script = ToastMessage.Show("توجه", message, AlertMessageType.error).Script,
                });
            }
        }

        public async Task<ActionResult> AddToBell(long productId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new AlertData()
                {
                    Success = false,
                    ReturnFlag = 2,
                    Script = ToastMessage.Show("توجه", "ابتدا وارد حساب کاربری خود شوید", AlertMessageType.info).Script,
                });
            }

            string userID = GetUserId();
            var find = db.ProductBell.SingleOrDefault(c => c.ProductId == productId && c.UserId == userID);
            string message = string.Empty;
            int type = 0;

            if (find == null)
            {
                db.ProductBell.Add(new ProductBell { ProductId = productId, UserId = userID });
                message = "کالا به لیست گوش به زنگ شما اضافه شد.";
                type = 1;
            }
            else
            {
                db.ProductBell.Remove(find);
                message = "کالا از لیست گوش به زنگ شما حذف شد.";
                type = 0;
            }

            if (await db.SaveChangesAsync() > 0)
            {
                return Json(new AlertData()
                {
                    Success = true,
                    ReturnFlag = type,
                    Script = ToastMessage.Show("توجه", message, AlertMessageType.success).Script,
                });
            }
            else
            {
                return Json(new AlertData()
                {
                    Success = false,
                    Script = ToastMessage.Show("توجه", message, AlertMessageType.error).Script,
                });
            }
        }

        [Authorize]
        public JsonResult CreatePayment()
        {
            var isMobile = Request.Browser.Browser.IsMobile();


            var cartData = cartService.GetCartItems(User.Identity.GetUserId(), CartItemsInCookies());
            var orderId = cartService.CreatePayment(cartData, isMobile);

            (bool IsSuccess, string RefId) = cartService.BankGateway(orderId, cartData.TotalAmount, $"https://{Request.Url.Authority}" + "/shop/cart/submitpayment", cartData.User.UserName);
            if (!IsSuccess) return Json(new AlertData()
            {
                Success = false,
                Script = ToastMessage.Show("توجه", "خطا در ارتباط با درگاه بانکی", AlertMessageType.error).Script,
            });

            return Json(new AlertData
            {
                Success = true,
                Script = ToastMessage.Show("توجه", "سفارش شما با موفقیت ثبت شد شما به درگاه بانک منتقل می شوید", AlertMessageType.success).Script,
                ReturnUrl = "https://bpm.shaparak.ir/pgwchannel/startpay.mellat",
                Html = RefId
            });
        }

        public ActionResult SubmitPayment(string ResCode, string SaleOrderId, string SaleReferenceId, string CardHolderPan)
        {
            userLogService.WriteLog(SaleOrderId, GetCurrentUser != null ? GetCurrentUser.UserName : "", "Cart", "CallBack", $"پاسخ بانک: \r\n ResCode:{ResCode}\r\n OrderId : {SaleOrderId} \r\n SaleReferenceId : {SaleReferenceId} \r\n CardHolderPan :{CardHolderPan}");

            try
            {
                var responseMessage = cartService.BankResult(ResCode);

                if (ResCode != "0")
                {
                    return View(new SubmitPaymentResult
                    {
                        IsSuccess = false,
                        Message = responseMessage
                    });
                }

                var order = orderService.OrderBySerial(SaleOrderId.ToInt64());

                if (order == null)
                {
                    return View(new SubmitPaymentResult
                    {
                        Message = "خطایی رخ داده است.درصورت کسر وجه از حساب شما،مبلغ کسر شده حداکثر تا ۴۸ ساعت آینده به حساب شما بازگردانده خواهد شد",
                        IsSuccess = false
                    });
                }

                var user = userService.GetUserById(order.UserId);

                userLogService.WriteLog(SaleOrderId.ToString(), user.UserName, "Cart", "SubmitPayment", "شروع تایید پرداخت");

                var result = cartService.SubmitPayment(user.UserName, order, SaleReferenceId.ToInt64(), CardHolderPan);

                if (result.IsSuccess)
                {
                    var cookies = Request.Cookies.AllKeys.Where(x => x.StartsWith("Cart_"));
                    foreach (var c in cookies)
                    {
                        Response.Cookies[c].Expires = DateTime.Now.AddYears(-1);
                        Request.Cookies.Remove(c);
                    }
                }

                return View(result);
            }
            catch (Exception ex)
            {
                userLogService.WriteLog(SaleOrderId.ToString(), "", "Cart-EX", "SubmitPayment", $"خطای ثبت سفارش \r {ex.Message}");

                return View(new SubmitPaymentResult
                {
                    Message = $"با عرض پوزش در حال حاضر خطایی رخ داده است.در صورت کسر وجه از حساب شما،مبلغ کسر شده حداکثر تا 48 ساعت آینده به حساب شما بازگردانده خواهد شد",
                    IsSuccess = false
                });
            }
        }

        #region Test

        public ActionResult TestPayment()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public ActionResult TestPayment(string key)
        {
            if (!key.Equals(Key)) throw new Exception("Access denied!");

            userLogService.WriteLog("TestPayment", GetCurrentUser != null ? GetCurrentUser.UserName : "", "Cart", "CallBack-Test", "");


            var user = db.Users.Find(User.Identity.GetUserId());
            var model = new CartViewModel
            {
                TotalAmount = 10000,
                User = new CartUser
                {
                    UserId = user.Id,
                    UserName = user.UserName
                },
            };


            var orderId = cartService.CreatePayment(model, false);

            (bool IsSuccess, string RefId) = cartService.BankGateway(orderId, 10000, $"https://{Request.Url.Authority}" + "/shop/cart/TestPaymentResult", User.Identity.Name);
            if (!IsSuccess) return Json(new AlertData()
            {
                Success = false,
                Script = ToastMessage.Show("توجه", "خطا در ارتباط با درگاه بانکی", AlertMessageType.error).Script,
            }, JsonRequestBehavior.AllowGet);

            return Json(new AlertData
            {
                Success = true,
                Script = ToastMessage.Show("توجه", "سفارش شما با موفقیت ثبت شد شما به درگاه بانک منتقل می شوید", AlertMessageType.success).Script,
                ReturnUrl = "https://bpm.shaparak.ir/pgwchannel/startpay.mellat",
                Html = RefId
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult TestPaymentResult(string ResCode, string SaleOrderId, string SaleReferenceId, string CardHolderPan)
        {
            try
            {
                userLogService.WriteLog(SaleOrderId.ToString(), GetCurrentUser != null ? GetCurrentUser.UserName : "", "Cart", "CallBack-Test", $"پاسخ بانک: \r\n ResCode:{ResCode}\r\n OrderId : {SaleOrderId} \r\n SaleReferenceId : {SaleReferenceId} \r\n CardHolderPan :{CardHolderPan}");
                ViewBag.Message = ResCode + "-" + cartService.BankResult(ResCode);
            }
            catch (Exception ex)
            {
                userLogService.WriteLog("", GetCurrentUser != null ? GetCurrentUser.UserName : "", "Cart", "CallBack-Test - ERROR", $"پاسخ بانک: \r\n {ex.Message} ");

                throw;
            }
            return View();
        }

        #endregion


        private List<CookieCart> CartItemsInCookies()
        {
            var cookies = new List<CookieCart>();

            for (int i = Request.Cookies.Count - 1; i >= 0; i--)
            {
                var c = Request.Cookies[i];

                if (!cookies.Any(x => x.Name == c.Name))
                {
                    cookies.Add(new CookieCart
                    {
                        Name = c.Name,
                        Value = c.Value
                    });
                }
            }

            return cookies.Where(p => p.Name.StartsWith("Cart_")).ToList();
        }

        private bool IsShopingUser => Setting.OnlyShopingUser && GetCurrentUser.IsShopingUser;
    }
}
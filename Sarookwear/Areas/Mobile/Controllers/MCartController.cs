
using Microsoft.AspNet.Identity;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Areas.Mobile.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static CartViewModel;

namespace Sarookwear.Areas.Mobile.Controllers
{

    public class MCartController : MBaseController
    {
        private readonly IProductService productService;
        private readonly IUserService userService;
        private readonly IShippingService shippingService;
        private readonly ICartService cartService;
        private readonly IOrderService orderService;
        private readonly IUserLogService userLogService;

        public MCartController()
        {
            this.productService = new ProductService();
            this.userService = new UserService();
            this.shippingService = new ShippingService();
            userLogService = new UserLogService();
            cartService = new CartService();
            orderService = new OrderService();
        }

        private bool IsShopingUser => Setting.OnlyShopingUser && Account.IsShopingUser;

        [AllowAnonymous]
        public ActionResult Index()

        {
            return View(cartService.GetCartItems(User.Identity.GetUserId(), CartItemsInCookies()));
        }

        [AllowAnonymous]
        public int CartCount()
        {
            var userId = Account == null ? "" : Account.Id;
            var cartData = cartService.GetCartItems(userId, CartItemsInCookies());
            return cartData != null ? cartData.Carts.Count : 0;
        }
        [Authorize]
        public ActionResult ShowCart()
        {
            var user = userService.GetUserById(User.Identity.GetUserId());

            if (user != null && !string.IsNullOrEmpty(user.Address) && !string.IsNullOrEmpty(user.Mobile) && !string.IsNullOrEmpty(user.PostalCode) && !string.IsNullOrEmpty(user.City) && !string.IsNullOrEmpty(user.Proviance))
            {
                return View(cartService.GetCartItems(user.Id, CartItemsInCookies()));
            }
            else
                return Redirect("/mobile/account/user-profile?url=/cart/review");
        }

        [Route("cart/create-payment")]
        [Authorize]
        public JsonResult CreatePayment()
        {
            var isMobile = Request.Browser.Browser.IsMobile();

            var cartData = cartService.GetCartItems(Account.Id, CartItemsInCookies());
            var orderId = cartService.CreatePayment(cartData, isMobile);

            (bool IsSuccess, string RefId) = cartService.BankGateway(orderId, cartData.TotalAmount, $"https://{Request.Url.Authority}" + "/mobile/mcart/submitpayment", cartData.User.UserName);
            if (!IsSuccess) return IResponse(Messages.BankResponseNotOk);

            var result = new
            {
                IsSuccess,
                RefId
            };

            return IResponse(result);
        }

        public ActionResult SubmitPayment(string ResCode, string SaleOrderId, string SaleReferenceId, string CardHolderPan)
        {
            userLogService.WriteLog(SaleOrderId, "", "Cart-MOBILE", "CallBack", $"پاسخ بانک: \r\n ResCode:{ResCode}\r\n OrderId : {SaleOrderId} \r\n SaleReferenceId : {SaleReferenceId} \r\n CardHolderPan :{CardHolderPan}");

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

                userLogService.WriteLog(SaleOrderId.ToString(), user.UserName, "Cart-MOBILE", "SubmitPayment", "شروع تایید پرداخت");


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
                    IsSuccess = false,
                    Message = "خطایی رخ داده است یا درخواست شما نامعتبر است"
                });
            }

        }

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
    }
}
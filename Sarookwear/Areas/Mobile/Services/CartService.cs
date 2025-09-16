using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using static CartViewModel;

namespace Sarookwear.Areas.Mobile.Services
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext db;
        private readonly IUserLogService logService;
        private readonly IShippingService shippingService;
        private readonly IProductService productService;
        private readonly IUserService userService;
        private readonly ISmsService smsService;

        public CartService()
        {
            db = new ApplicationDbContext();
            this.logService = new UserLogService();
            shippingService = new ShippingService();
            productService = new ProductService();
            userService = new UserService();
            smsService = new SmsService();
        }

        private tblSetting Setting
        {
            get
            {
                return db.tblSettings.FirstOrDefault();
            }
        }

        public int CreatePayment(CartViewModel cartData, bool isMobile)
        {
            var tr = db.Database.BeginTransaction();

            logService.WriteLog("CreateOrder", cartData.User.UserName, "Cart", "CreatePayment", "ایجاد سفارش");

            try
            {
                var order = new Order
                {
                    Crd = DateTime.Now,
                    UserId = cartData.User.UserId,
                    OrderAmount = cartData.TotalAmount,
                    OrderDiscountAmount = cartData.DiscountAmount.ToInt32(),

                    OrderStatus_Id = 1,
                    PaidDate = DateTime.Now,
                    ShippingMethodId = 1,
                };

                db.Orders.Add(order);
                db.SaveChanges();

                logService.WriteLog($"Order Created#{order.Id}", cartData.User.UserName, "Cart", "CreatePayment", "ایجاد سفارش");


                foreach (var item in cartData.Carts)
                {
                    db.OrderItems.Add(new OrderItems
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        OrginalProductCost = item.Price.ToInt32(),
                        Qty = item.Qty,
                        ColorId = item.ColorId,
                        SizeId = item.SizeId
                    });
                }

                logService.WriteLog(order.Id.ToString(), cartData.User.UserName, "Cart", "CreatePayment", "ایجاد سفارش");

                db.SaveChanges();
                tr.Commit();

                return order.Id;

            }
            catch (Exception ex)
            {
                logService.WriteLog("Create Payment Error", cartData.User.UserName, "Cart", "CreatePayment", ex.Message);

                tr.Rollback();
                throw;
            }
        }

        public SubmitPaymentResult  SubmitPayment(string userName, Order order, long refId, string cardHolderPan)
        {
            var orderId = order.Id;
            var orderItems = db.OrderItems.Where(x => x.OrderId == order.Id);

            var request = VerifyRequest(userName, order.Id, refId);

            logService.WriteLog(order.Id.ToString(), userName, "Cart", "VerifyRequest", "تایید پرداخت");

            if (!request.IsSuccess) return request;

            foreach (var o in orderItems)
            {
                var v = db.ColorSizeStocks.Where(x => x.ColorId == o.ColorId && x.SizeId == o.SizeId && x.ProductId == o.ProductId).FirstOrDefault();
                v.Stock -= o.Qty;
                db.Entry(v).State = System.Data.Entity.EntityState.Modified;
            }

            db.SaveChanges();
            db.Entry(order).State = System.Data.Entity.EntityState.Detached;

            var _order = db.Orders.Find(orderId);
            _order.RefID = refId;
            _order.IsComplated = true;
            db.Entry(_order).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();

            logService.WriteLog(order.Id.ToString(), userName, "Cart", "SaveChanges", "بروزرسانی سفارش و تکمیل");

            var payment = new UserPayment
            {
                OrderId = order.Id,
                UserId = order.UserId,
                TotalAmount = order.OrderAmount,
                CardNumber = cardHolderPan,
                CreatedAt = DateTime.Now
            };

            db.UserPayments.Add(payment);
            db.SaveChanges();

            logService.WriteLog(order.Id.ToString(), userName, "Cart", "SubmitPayment", $"تکمیل پرداخت \r\n کد مرجع بانک : {refId}");

             smsService.ConfirmOrder(userName, refId.ToString());


            return new SubmitPaymentResult
            {
                Message = "پرداخت شما با موفقیت انجام گردید",
                IsSuccess = true,
                RefId = refId,
                Amount = order.OrderAmount
            };
        }

        private SubmitPaymentResult VerifyRequest(string userName, long orderId, long refId)
        {
            long terminalId = ConfigurationManager.AppSettings["TerminalId"].ToInt64();
            string userId = ConfigurationManager.AppSettings["UserName"];
            string password = ConfigurationManager.AppSettings["UserPassword"];

            logService.WriteLog(orderId.ToString(), userName, "Cart", "VerifyRequest", "شروع تایید تراکنش");

            var bpService = new BPM.PaymentGatewayClient();

            var verifyRequest = bpService.bpVerifyRequest(terminalId, userId, password, orderId, orderId, refId);

            logService.WriteLog(orderId.ToString(), userName, "Cart", "VerifyRequest", $"پایان تایید تراکنش \r {verifyRequest}");


            if (verifyRequest != "0")
            {
                return new SubmitPaymentResult { IsSuccess = false, Message = BankResult(verifyRequest) };
            }


            logService.WriteLog(orderId.ToString(), userName, "Cart", "VerifyRequest", "شروع تایید واریز");


            var settleRequest = bpService.bpSettleRequest(terminalId, userId, password, orderId, orderId, refId);

            // var refund = bpService.bpRefundRequestV2(terminalId, userId, password, orderId, orderId, refId);

            logService.WriteLog(orderId.ToString(), userName, "Cart", "VerifyRequest", $"پایان تایید واریز \r {settleRequest}");


            if (settleRequest != "0")
            {
                return new SubmitPaymentResult { IsSuccess = false, Message = BankResult(settleRequest) };
            }



            logService.WriteLog(orderId.ToString(), userName, "Cart", "SettleRequest", "SettleRequest");


            return new SubmitPaymentResult
            {
                IsSuccess = true
            };
        }

        public (bool, string) BankGateway(int orderId, long factorAmount, string calbackUrl, string userName)
        {
            var bpm = new BPM.PaymentGatewayClient();

            long terminalId = ConfigurationManager.AppSettings["TerminalId"].ToInt64();
            string userId = ConfigurationManager.AppSettings["UserName"];
            string password = ConfigurationManager.AppSettings["UserPassword"];
            string paydate = DateTime.Now.ToString("yyyy/mm/dd").Replace("/", "");
            string payTime = DateTime.Now.ToString("hh:mm:ss").Replace(":", "");

            var response = bpm.bpPayRequest(terminalId, userId, password,
                orderId, Setting.IsRial ? factorAmount : factorAmount * 10, paydate, payTime, "", calbackUrl,
                "0", "", "", "", "", "");

            var result = response.Split(',');

            logService.WriteLog(orderId.ToString(), userName, "Cart", "BankGateway", $"درخواست پرداخت \r\n پاسخ بانک : {response}");
            var responseCode = result[0];

            if (responseCode != "0") return (false, null);
            return (true, result[1]);
        }

        public CartViewModel GetCartItems(string userId, List<CookieCart> cookies)
        {
            var cartData = new CartViewModel();
            long orderAmount = 0;
            long discountAmount = 0;
            var Rial = Setting.IsRial ? 10 : 1;

            foreach (var item in cookies)
            {
                var name = item.Name.Split('_');
                var productId = name[1].ToInt32();
                var color_size_id = name[2].ToInt32();


                var product = productService.GetProduct(productId);
                var color_size = productService.GetColorSizeStock(color_size_id);
                if (product == null || color_size == null) continue;
                var count = Convert.ToInt32(item.Value);

                if (color_size.Stock >= count)
                {
                    var data = new CartProduct
                    {
                        ProductId = product.id,
                        ProductName = product.name,
                        AliasName = product.aliasName,
                        Price = (product.newPrice + color_size.Price) * Rial,
                        OldPrice = product.oldPrice,
                        Discount = product.Discount?.Percent,
                        Image = color_size.Image,
                        ColorId = color_size.ColorId,
                        ColorName = color_size.Color?.Name,
                        ColorValue = color_size.Color?.Color,
                        SizeId = color_size.SizeId,
                        SizeName = color_size.Size?.Name,
                        AffectPrice = color_size.Price * Rial,
                        Qty = Convert.ToInt32(item.Value),
                        ColorSizeStockId = color_size.Id,
                        Stock = color_size.Stock
                    };

                    orderAmount += (product.newPrice * count) + (color_size.Price * count);

                    if (product.oldPrice != null)
                    {
                        discountAmount += (product.oldPrice.ToInt64() - product.newPrice.ToInt64());
                    }

                    cartData.Carts.Add(data);
                }
            }


            cartData.DiscountAmount = discountAmount;
            cartData.OrderAmount = orderAmount;

            var user = userService.GetUserById(userId);
            if (user != null)
            {
                cartData.User.FullName = user.FirstName + " " + user.LastName;
                cartData.User.UserId = user.Id;
                cartData.User.UserName = user.UserName;
                cartData.User.PostalCode = user.PostalCode;
                cartData.User.Address = user.Address;
                cartData.User.Mobile = user.Mobile;

                var active_shipment = shippingService.GetActiveMethod();
                cartData.ShipmentAmount = active_shipment.Price;
                cartData.ShipmentId = active_shipment.Id;


                //var total = orderAmount;
                var setting = db.tblSettings.FirstOrDefault();

                if (setting != null && orderAmount * Rial >= setting.FreeShippingValue * Rial)
                {
                    cartData.ShipmentAmount = 0;
                }

                orderAmount += cartData.ShipmentAmount;
                cartData.OrderAmount = cartData.OrderAmount * Rial;
                cartData.ShipmentAmount = cartData.ShipmentAmount * Rial;
                cartData.TotalAmount = orderAmount * Rial;
            }

            return cartData;
        }

        public string BankResult(string id)
        {
            string result = "";
            switch (id)
            {
                case "-100":
                    result = "پرداخت لغو شده";
                    break;
                case "0":
                    result = "تراكنش با موفقيت انجام شد";
                    break;
                case "11":
                    result = "شماره كارت نامعتبر است ";
                    break;
                case "12":
                    result = "موجودي كافي نيست ";
                    break;
                case "13":
                    result = "رمز نادرست است ";
                    break;
                case "14":
                    result = "تعداد دفعات وارد كردن رمز بيش از حد مجاز است ";
                    break;
                case "15":
                    result = "كارت نامعتبر است ";
                    break;
                case "16":
                    result = "دفعات برداشت وجه بيش از حد مجاز است ";
                    break;
                case "17":
                    result = "كاربر از انجام تراكنش منصرف شده است ";
                    break;
                case "18":
                    result = "تاريخ انقضاي كارت گذشته است ";
                    break;
                case "19":
                    result = "مبلغ برداشت وجه بيش از حد مجاز است ";
                    break;
                case "111":
                    result = "صادر كننده كارت نامعتبر است ";
                    break;
                case "112":
                    result = "خطاي سوييچ صادر كننده كارت ";
                    break;
                case "113":
                    result = "پاسخي از صادر كننده كارت دريافت نشد ";
                    break;
                case "114":
                    result = "دارنده كارت مجاز به انجام اين تراكنش نيست";
                    break;
                case "21":
                    result = "پذيرنده نامعتبر است ";
                    break;
                case "23":
                    result = "خطاي امنيتي رخ داده است ";
                    break;
                case "24":
                    result = "اطلاعات كاربري پذيرنده نامعتبر است ";
                    break;
                case "25":
                    result = "مبلغ نامعتبر است ";
                    break;
                case "31":
                    result = "پاسخ نامعتبر است ";
                    break;
                case "32":
                    result = "فرمت اطلاعات وارد شده صحيح نمي باشد ";
                    break;
                case "33":
                    result = "حساب نامعتبر است ";
                    break;
                case "34":
                    result = "خطاي سيستمي ";
                    break;
                case "35":
                    result = "تاريخ نامعتبر است ";
                    break;
                case "41":
                    result = "شماره درخواست تكراري است ، دوباره تلاش کنید";
                    break;
                case "42":
                    result = "يافت نشد  Sale تراكنش";
                    break;
                case "43":
                    result = "داده شده است  Verify قبلا درخواست";
                    break;
                case "44":
                    result = "يافت نشد  Verfiy درخواست";
                    break;
                case "45":
                    result = "شده است  Settle تراكنش";
                    break;
                case "46":
                    result = "نشده است  Settle تراكنش";
                    break;
                case "47":
                    result = "يافت نشد  Settle تراكنش";
                    break;
                case "48":
                    result = "شده است  Reverse تراكنش";
                    break;
                case "49":
                    result = "يافت نشد  Refund تراكنش";
                    break;
                case "412":
                    result = "شناسه قبض نادرست است ";
                    break;
                case "413":
                    result = "شناسه پرداخت نادرست است ";
                    break;
                case "414":
                    result = "سازمان صادر كننده قبض نامعتبر است ";
                    break;
                case "415":
                    result = "زمان جلسه كاري به پايان رسيده است ";
                    break;
                case "416":
                    result = "خطا در ثبت اطلاعات ";
                    break;
                case "417":
                    result = "شناسه پرداخت كننده نامعتبر است ";
                    break;
                case "418":
                    result = "اشكال در تعريف اطلاعات مشتري ";
                    break;
                case "419":
                    result = "تعداد دفعات ورود اطلاعات از حد مجاز گذشته است ";
                    break;
                case "421":
                    result = "نامعتبر است  IP";
                    break;
                case "51":
                    result = "تراكنش تكراري است ";
                    break;
                case "54":
                    result = "تراكنش مرجع موجود نيست ";
                    break;
                case "55":
                    result = "تراكنش نامعتبر است ";
                    break;
                case "61":
                    result = "خطا در واريز ";
                    break;
                default:
                    result = string.Empty;
                    break;
            }
            return result;
        }
    }
}


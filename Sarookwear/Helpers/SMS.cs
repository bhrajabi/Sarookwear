using IPE.SmsIrClient;
using Newtonsoft.Json;
using Sarookwear.Models.DBModels;
using Sarookwear.SMS;
using SmsIrRestful;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Sarookwear.Helpers
{
    public class SMS
    {
        public string Token { get { return new Token().GetToken("4010d8302db4f9b117ce4ad", "S@r00kwe@r"); } }

        public async Task<bool> SendSMS(string msg, string phoneNumber)
        {
             var smsIr = new SmsIr("QSRy8cfbPzDMfF3sSxQGuktWao96UDci4GMQbVVV2eNWnKGH9jLdm7bU7coc5l4A");

             await smsIr.BulkSendAsync(30007732909923, msg , new string[] { phoneNumber });

            ApplicationDbContext db = new ApplicationDbContext();

            db.SMSOutboxes.Add(new SMSOutbox
            {
                Message = msg,
                Date = DateTime.Now,
                Mobile = phoneNumber
            });

            db.SaveChanges();

            return true;
        }

        public bool SendWithTemplate(string[] numbers, UltraFastParameters[] parameters, int templateId)
        {
            bool status = false;

            for (int i = 0; i < numbers.Length; i++)
            {
                var ultraFastSend = new UltraFastSend()
                {
                    Mobile = numbers[i].ToInt64(),
                    TemplateId = templateId,
                    ParameterArray = parameters
                };

                UltraFastSendRespone ultraFastSendRespone = new UltraFast().Send(Token, ultraFastSend);

                status = ultraFastSendRespone.IsSuccessful;
            }

            return status;
        }


        public bool Send(string msg, string[] numbers)
        {
            var messageSendObject = new MessageSendObject()
            {
                Messages = new List<string> { msg }.ToArray(),
                MobileNumbers = numbers,
                LineNumber = "3000536436",
                SendDateTime = DateTime.Now,
                CanContinueInCaseOfError = true,
            };

            MessageSendResponseObject messageSendResponseObject = new MessageSend().Send(Token, messageSendObject);

            if (messageSendResponseObject.IsSuccessful)
            {
                //ApplicationDbContext db = new ApplicationDbContext();

                //db.SMSOutboxes.Add(new SMSOutbox
                //{
                //    Message = msg,
                //    Date = DateTime.Now,
                //    Mobile = string.Join(",", numbers)
                //});

                //db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }
       

        public enum SendSMSReturnType
        {
            [Description("")]
            None = -10,

            [Description("ارسال با موفقیت انجام شد")]
            SendWasSuccessful = 0,

            [Description("نام کاربر یا کلمه عبور نامعتبر می باشد")]
            InvalidUserNameOrPassword = 1,

            [Description("کاربر مسدود شده است")]
            UserBlocked = 2,

            [Description("شماره فرستنده نامعتبر است")]
            InvalidSenderNumber = 3,

            [Description("محدودیت در ارسال روزانه")]
            LimitationInDailySend = 4,

            [Description("تعداد گیرندگان حداکثر 100 شماره می باشد")]
            LimitationInRecieverCount = 5,

            [Description("خط فرسنتده غیرفعال است")]
            SenderLineIsInactive = 6,

            [Description("متن پیامک شامل کلمات فیلتر شده است")]
            SMSContentFilteredWordsIsIncluded = 7,

            [Description("اعتبار کافی نیست")]
            NoCredit = 8,

            [Description("سامانه در حال بروز رسانی است")]
            SystemBeingUpdated = 9,

            [Description("پیاده سازی نشده است")]
            NotImplemented = 10
        }
    }
}
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;

namespace MvcShop.Helpers.Utilities
{
    public class MailSender
    {
        public string Smtp;
        public int Port;
        public string UserName;
        public string Password;
        public string EmailSender;
        public string EmailSenderName;
        private ApplicationDbContext db;
        public MailSender()
        {
            db = new ApplicationDbContext();
            var info = db.tblSettings.Find(1);

            Smtp = info.SmtpServer;
            Port = (int)info.Port;
            UserName = EmailSender = info.Email;
            Password = info.EmailPassword;
            EmailSenderName = info.EmailSenderName;
        }

        public bool SendMail(string subject, string body, string toMails, string file = null)
        {
            try
            {
                var mailMsg = new MailMessage();
                mailMsg.BodyEncoding = Encoding.UTF8;
                mailMsg.HeadersEncoding = Encoding.UTF8;
                mailMsg.SubjectEncoding = Encoding.UTF8;
                mailMsg.Priority = MailPriority.High;
                mailMsg.Subject = subject;
              

                var bodytext = "<div style=*direction:rtl*>" +
                "<table style=*width:80%;margin: auto;border: 1px solid #ccc;*>" +
                   "<thead>" +
                        "<tr>" +
                            "<td style=*border-bottom: 1px solid #ccc;*>" +
                             "<ol>" +
                              "<li style=*float:right;list-style:none;padding:20px;margin:5px;font-family:Tahoma*>" +
                                        "<a href=*https://www.sarookwear.com/shop/products/درب-بازکن-صوتی-و-تصویری* style=*text-decoration:none;color: #a0a0a0;* target=*_blank*>درب بازکن صوتی</a>" +
                                    "</li>" +
                                    "<li style=*float:right;list-style:none;padding:20px;margin:5px;font-family:Tahoma*>" +
                                        "<a href=*https://www.sarookwear.com/shop/products/سیستم-های-حفاظتی* style=*text-decoration:none;color: #a0a0a0;* target=*_blank*>حفاظتی و امنیتی</a>" +
                                    "</li>" +
                                    "<li style=*float:right;list-style:none;padding:20px;margin:5px;font-family:Tahoma*>" +
                                        "<a href=*https://www.sarookwear.com/shop/products/لوازم-خانگی* style=*text-decoration:none;color: #a0a0a0;* target=*_blank*>لوازم خانگی</a>" +
                                    "</li>" +
                                    "<li style=*float:right;list-style:none;padding:20px;margin:5px;font-family:Tahoma*>" +
                                        "<a href=*https://www.sarookwear.com/shop/products/لامپ-و-چراغ-LED* style=*text-decoration:none;color: #a0a0a0;* target=*_blank*>لامپ و روشنایی</a>" +
                                    "</li>" +
                                    "<li style=*float:right;list-style:none;padding:20px;margin:5px;font-family:Tahoma*>" +
                                        "<a href=*https://www.sarookwear.com/shop/products/درب-های-اتوماتیک* style=*text-decoration:none;color: #a0a0a0;* target=*_blank*>درب اتوماتیک</a>" +
                                    "</li>" +
                                "</ol>" +
                            "</td>" +
                            "<td style=*text-align:center;border-bottom: 1px solid #ccc;*>" +
                                "<a href=*https://www.sarookwear.com* target=*_blank*><img src=*https://www.sarookwear.com/Areas/shop/Content/images/logo.png* alt=*sarookwear* width=*150* style=*line-height:36px; position:relative;top:10px;* /></a>" +
                            "</td>" +
                        "</tr>" +
                    "</thead>" +
                    "<tbody>" +
                        "<tr>" +
                            "<td style=*padding: 20px;*>" + body + "</td>" +
                        "</tr>" +
                        "<tr style=*background:#eee*>" +
                            "<td style=*font-family:Tahoma;padding: 20px;*>آدرس:کریمخان زند-پلاک 103-شرکت ساروک</td>" +
                            "<td style=*font-family:Tahoma;padding: 20px;*>تلفن تماس: 021-88822686 021-88838400</td>" +
                        "</tr>" +
                    "</tbody>" +
                "</table>" +
            "</div>";

                mailMsg.Body = bodytext.Replace('*', '"');
                mailMsg.IsBodyHtml = true;
                mailMsg.From = new MailAddress(UserName, EmailSenderName, Encoding.UTF8);
                mailMsg.Sender = new MailAddress(EmailSender, EmailSenderName, Encoding.UTF8);
                mailMsg.To.Add(new MailAddress(toMails));
                if (file != null)
                {
                    mailMsg.Attachments.Add(new Attachment(file));
                }
                var smtp = new SmtpClient(Smtp, Port);
                smtp.EnableSsl = false;
                smtp.Credentials = new NetworkCredential(UserName, Password);
                smtp.Send(mailMsg);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool SendMails(string subject, string body, string[] toMails, string file = null)
        {
            try
            {
                var mailMsg = new MailMessage();
                mailMsg.BodyEncoding = Encoding.UTF8;
                mailMsg.HeadersEncoding = Encoding.UTF8;
                mailMsg.SubjectEncoding = Encoding.UTF8;
                mailMsg.Priority = MailPriority.High;
                mailMsg.Subject = subject;
                mailMsg.Body = body;
                mailMsg.IsBodyHtml = true;
                mailMsg.From = new MailAddress(UserName, EmailSenderName, Encoding.UTF8);
                mailMsg.Sender = new MailAddress(EmailSender, EmailSenderName, Encoding.UTF8);
                foreach (var mail in toMails)
                {
                    mailMsg.To.Add(new MailAddress(mail));
                }
                if (file != null)
                {
                    mailMsg.Attachments.Add(new Attachment(file));
                }
                var smtp = new SmtpClient(Smtp, Port);
                smtp.EnableSsl = false;
                smtp.Credentials = new NetworkCredential(UserName, Password);
                smtp.Send(mailMsg);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SendMailByAttach(string subject, string body, string attachment, params string[] toMails)
        {
            try
            {
                var mailMsg = new MailMessage();
                mailMsg.BodyEncoding = Encoding.UTF8;
                mailMsg.HeadersEncoding = Encoding.UTF8;
                mailMsg.SubjectEncoding = Encoding.UTF8;
                mailMsg.Priority = MailPriority.High;
                mailMsg.Subject = subject;
                mailMsg.Body = body;
                mailMsg.IsBodyHtml = true;
                mailMsg.From = new MailAddress("ebrahimi_learnfiles@yahoo.com", "محمد جواد ابراهیمی", Encoding.UTF8);
                mailMsg.Sender = new MailAddress("ebrahimi_learnfiles@yahoo.com", "محمد جواد ابراهیمی", Encoding.UTF8);
                mailMsg.Attachments.Add(new Attachment(attachment));
                foreach (var mail in toMails)
                {
                    mailMsg.To.Add(new MailAddress(mail));
                }
                var smtp = new SmtpClient("smtp.mail.yahoo.com", 587);
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential("ebrahimi_learnfiles@yahoo.com", "#261112aQ");
                smtp.Send(mailMsg);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SendMailByAttach(string subject, string body, Attachment attachment, params string[] toMails)
        {
            try
            {
                var mailMsg = new MailMessage();
                mailMsg.BodyEncoding = Encoding.UTF8;
                mailMsg.HeadersEncoding = Encoding.UTF8;
                mailMsg.SubjectEncoding = Encoding.UTF8;
                mailMsg.Priority = MailPriority.High;
                mailMsg.Subject = subject;
                mailMsg.Body = body;
                mailMsg.IsBodyHtml = true;
                mailMsg.From = new MailAddress("ebrahimi_learnfiles@yahoo.com", "محمد جواد ابراهیمی", Encoding.UTF8);
                mailMsg.Sender = new MailAddress("ebrahimi_learnfiles@yahoo.com", "محمد جواد ابراهیمی", Encoding.UTF8);
                mailMsg.Attachments.Add(attachment);
                foreach (var mail in toMails)
                {
                    mailMsg.To.Add(new MailAddress(mail));
                }
                var smtp = new SmtpClient("smtp.mail.yahoo.com", 587);
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential("ebrahimi_learnfiles@yahoo.com", "#261112aQ");
                smtp.Send(mailMsg);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SendMailByAttachList(string subject, string body, string toMail, params string[] attachments)
        {
            try
            {
                var mailMsg = new MailMessage();
                mailMsg.BodyEncoding = Encoding.UTF8;
                mailMsg.HeadersEncoding = Encoding.UTF8;
                mailMsg.SubjectEncoding = Encoding.UTF8;
                mailMsg.Priority = MailPriority.High;
                mailMsg.Subject = subject;
                mailMsg.Body = body;
                mailMsg.IsBodyHtml = true;
                mailMsg.From = new MailAddress("ebrahimi_learnfiles@yahoo.com", "محمد جواد ابراهیمی", Encoding.UTF8);
                mailMsg.Sender = new MailAddress("ebrahimi_learnfiles@yahoo.com", "محمد جواد ابراهیمی", Encoding.UTF8);
                mailMsg.To.Add(new MailAddress(toMail));
                foreach (var item in attachments)
                {
                    mailMsg.Attachments.Add(new Attachment(item));
                }
                var smtp = new SmtpClient("smtp.mail.yahoo.com", 587);
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential("ebrahimi_learnfiles@yahoo.com", "#261112aQ");
                smtp.Send(mailMsg);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SendMailByAttachList2(string subject, string body, string toMail, params Attachment[] attachments)
        {
            try
            {
                var mailMsg = new MailMessage();
                mailMsg.BodyEncoding = Encoding.UTF8;
                mailMsg.HeadersEncoding = Encoding.UTF8;
                mailMsg.SubjectEncoding = Encoding.UTF8;
                mailMsg.Priority = MailPriority.High;
                mailMsg.Subject = subject;
                mailMsg.Body = body;
                mailMsg.IsBodyHtml = true;
                mailMsg.From = new MailAddress("ebrahimi_learnfiles@yahoo.com", "محمد جواد ابراهیمی", Encoding.UTF8);
                mailMsg.Sender = new MailAddress("ebrahimi_learnfiles@yahoo.com", "محمد جواد ابراهیمی", Encoding.UTF8);
                mailMsg.To.Add(new MailAddress(toMail));
                foreach (var item in attachments)
                {
                    mailMsg.Attachments.Add(item);
                }
                var smtp = new SmtpClient("smtp.mail.yahoo.com", 587);
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential("ebrahimi_learnfiles@yahoo.com", "#261112aQ");
                smtp.Send(mailMsg);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SendMail(string smtp, string fromMail, string password, string fromName, string subject, string body, params string[] toMails)
        {
            try
            {
                var mailMsg = new MailMessage();
                mailMsg.BodyEncoding = Encoding.UTF8;
                mailMsg.HeadersEncoding = Encoding.UTF8;
                mailMsg.SubjectEncoding = Encoding.UTF8;
                mailMsg.Priority = MailPriority.High;
                mailMsg.Subject = subject;
                mailMsg.Body = body;
                mailMsg.IsBodyHtml = true;
                mailMsg.From = new MailAddress(fromMail, fromName, Encoding.UTF8);
                mailMsg.Sender = new MailAddress(fromMail, fromName, Encoding.UTF8);
                foreach (var mail in toMails)
                {
                    mailMsg.To.Add(new MailAddress(mail));
                }
                var smtpServer = new SmtpClient(smtp.Split(':')[0], Convert.ToInt32(smtp.Split(':')[1]));
                smtpServer.EnableSsl = true;
                smtpServer.Credentials = new NetworkCredential(fromMail, password);
                smtpServer.Send(mailMsg);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
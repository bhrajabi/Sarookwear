using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System;

namespace Sarookwear.Areas.Mobile.Services
{
    public class UserLogService : IUserLogService
    {
        private readonly ApplicationDbContext db;

        public UserLogService() => db = new ApplicationDbContext();

        public void WriteLog(string trakingSerial, string userName, string action, string form, string message)
        {
            var log = new UserLog
            {
                TrakingSerial = trakingSerial,
                CreatedBy = userName,
                Form = form,
                Action = action,
                Message = message,
                CreatedAt = DateTime.Now
            };

            db.UserLogs.Add(log);
            db.SaveChanges();
        }

        public void WriteSysLog(string from, string message)
        {
            var log = new SysLog
            {
                From = from,
                Message = message,
                CreatedAt = DateTime.Now
            };

            db.SysLogs.Add(log);
            db.SaveChanges();
        }
    }
}

using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System.Linq;

namespace Sarookwear.Areas.Mobile.Services
{
    public class SettingService : ISettingService
    {
        private readonly ApplicationDbContext db;

        public SettingService() => db = new ApplicationDbContext();

        public tblSetting GetSetting()
        {
            return db.tblSettings.FirstOrDefault();
        }
    }
}

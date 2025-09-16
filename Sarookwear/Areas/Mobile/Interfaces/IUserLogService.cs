namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface IUserLogService
    {
        void WriteLog(string trakingSerial, string userName, string action, string form, string message);
        void WriteSysLog(string from, string message);
    }
}

using IPE.SmsIrClient;
using IPE.SmsIrClient.Models.Requests;
using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Sarookwear.Areas.Mobile.Services
{
    public class SmsService : ISmsService
    {
        private readonly ApplicationDbContext db;
        private readonly SmsIr smsIr;


        public SmsService()
        {
            this.db = new ApplicationDbContext();
            smsIr = new SmsIr("PUtxb2uCwqNDyldlBHceaISTmjKTSQjHqMuAdEKAx8fiiOMpUaxqaiSMiTNeIt3R");
        }

        public async Task SendOTP(string mobileNumbner,string code)
        {
            await smsIr.VerifySendAsync(mobileNumbner, 100000, new VerifySendParameter[] { new VerifySendParameter("CODE", code) });
        }

        public async Task Register(string mobileNumbner)
        {
            await smsIr.VerifySendAsync(mobileNumbner, 403627, new VerifySendParameter[] { new VerifySendParameter("USERNAME", mobileNumbner) });
        }

        public void ConfirmOrder(string mobileNumbner,string code)
        {
             smsIr.VerifySend(mobileNumbner, 999849, new VerifySendParameter[] { new VerifySendParameter("CODE", code) });
        }
    }
}

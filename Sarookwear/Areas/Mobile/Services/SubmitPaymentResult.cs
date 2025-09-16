namespace Sarookwear.Areas.Mobile.Services
{
    public class SubmitPaymentResult
    {
        public long RefId { get; set; }
        public string Message { get; set; }
        public long Amount { get; set; }
        public bool IsSuccess { get; set; }
    }
}
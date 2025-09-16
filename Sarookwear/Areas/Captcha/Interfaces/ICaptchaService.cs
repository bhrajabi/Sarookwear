namespace Sarookwear.Areas.Captcha
{
    public interface ICaptchaService
    {
        (string,int) GenerateCaptcha();
    }
}

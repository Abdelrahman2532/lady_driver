namespace LadyDriver.Auth.Application.Interfaces;

public interface IWhatsAppService
{
    Task SendOtpAsync(string phoneNumber, string otp);
}
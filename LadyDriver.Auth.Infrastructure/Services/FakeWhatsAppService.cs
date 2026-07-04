using LadyDriver.Auth.Application.Interfaces;

namespace LadyDriver.Auth.Infrastructure.Services;

public class FakeWhatsAppService : IWhatsAppService
{
    public Task SendOtpAsync(string phoneNumber, string otp)
    {
        Console.WriteLine($"OTP for {phoneNumber} : {otp}");

        return Task.CompletedTask;
    }
}

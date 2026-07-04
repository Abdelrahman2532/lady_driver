using LadyDriver.Auth.Application.Interfaces;

namespace LadyDriver.Auth.Infrastructure.Services;

public class OtpGenerator : IOtpGenerator
{
    public string Generate()
    {
        var random = new Random();

        return random.Next(100000, 999999).ToString();
    }
}
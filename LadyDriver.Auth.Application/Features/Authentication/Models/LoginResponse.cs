namespace LadyDriver.Auth.Application.Features.Authentication.Models;

public class LoginResponse
{
    public string AccessToken { get; set; } = default!;

    public string RefreshToken { get; set; } = default!;
}
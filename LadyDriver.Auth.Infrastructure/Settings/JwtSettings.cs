namespace LadyDriver.Auth.Infrastructure.Settings;

public class JwtSettings
{
    public string Key { get; set; } = default!;

    public string Issuer { get; set; } = default!;

    public string Audience { get; set; } = default!;

    public int ExpireMinutes { get; set; }

    public int RefreshExpireDays { get; set; }
}
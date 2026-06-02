namespace WebApi.Services;

public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
}

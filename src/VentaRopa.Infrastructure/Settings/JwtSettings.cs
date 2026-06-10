namespace VentaRopa.Infrastructure.Settings;

public class JwtSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "VentaRopa.API";
    public string Audience { get; set; } = "VentaRopa.Client";
    public int ExpirationHours { get; set; } = 12;
}

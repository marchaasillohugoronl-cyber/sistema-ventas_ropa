namespace VentaRopa.Infrastructure.Settings;

public class NubefactSettings
{
    public string UrlApi { get; set; } = "https://api.nubefact.com/api/v1";
    public string Token { get; set; } = string.Empty;
    public string Ruc { get; set; } = string.Empty;
    public string SerieBoleta { get; set; } = "B001";
    public string SerieFactura { get; set; } = "F001";
}

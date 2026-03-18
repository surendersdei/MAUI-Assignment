namespace AbhaMicroservice.Application.Configuration;

public class AbdmSettings
{
    public const string SectionName = "AbdmSettings";

    public string BaseUrl { get; set; } = "https://dev.abdm.gov.in";
    public string AbhaBaseUrl { get; set; } = "https://abhasbx.abdm.gov.in";
    public string GatewayBaseUrl { get; set; } = "https://dev.abdm.gov.in/gateway";
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string HipId { get; set; } = string.Empty;
    public int TokenExpiryBufferSeconds { get; set; } = 60;
}

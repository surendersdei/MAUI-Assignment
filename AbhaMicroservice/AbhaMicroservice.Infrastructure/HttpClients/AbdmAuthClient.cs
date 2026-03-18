using System.Net.Http.Json;
using AbhaMicroservice.Application.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AbhaMicroservice.Infrastructure.HttpClients;

public interface IAbdmAuthClient
{
    Task<string> GetGatewayTokenAsync(CancellationToken cancellationToken = default);
    Task<string> GetPublicCertificateAsync(CancellationToken cancellationToken = default);
}

public class AbdmAuthClient : IAbdmAuthClient
{
    private readonly HttpClient _httpClient;
    private readonly AbdmSettings _settings;
    private readonly ILogger<AbdmAuthClient> _logger;
    private string? _cachedToken;
    private DateTime _tokenExpiresAt = DateTime.MinValue;

    public AbdmAuthClient(HttpClient httpClient, IOptions<AbdmSettings> options, ILogger<AbdmAuthClient> logger)
    {
        _httpClient = httpClient;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<string> GetGatewayTokenAsync(CancellationToken cancellationToken = default)
    {
        if (_cachedToken != null && DateTime.UtcNow < _tokenExpiresAt)
        {
            return _cachedToken;
        }

        _logger.LogInformation("Requesting new gateway token from ABDM");

        var tokenRequest = new GatewayTokenRequest
        {
            ClientId = _settings.ClientId,
            ClientSecret = _settings.ClientSecret
        };

        var response = await _httpClient.PostAsJsonAsync(
            $"{_settings.GatewayBaseUrl}/v0.5/sessions",
            tokenRequest,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var tokenResponse = await response.Content.ReadFromJsonAsync<GatewayTokenResponse>(
            cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Failed to deserialize gateway token response");

        _cachedToken = tokenResponse.AccessToken;
        _tokenExpiresAt = DateTime.UtcNow.AddSeconds(
            tokenResponse.ExpiresIn - _settings.TokenExpiryBufferSeconds);

        _logger.LogInformation("Gateway token obtained, expires in {ExpiresIn} seconds", tokenResponse.ExpiresIn);
        return _cachedToken;
    }

    public async Task<string> GetPublicCertificateAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching ABDM public certificate");

        var response = await _httpClient.GetAsync(
            $"{_settings.AbhaBaseUrl}/v3/profile/public/certificate",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        _logger.LogInformation("Public certificate fetched successfully");
        return content;
    }
}

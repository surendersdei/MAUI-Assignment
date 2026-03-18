using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AbhaMicroservice.Application.Configuration;
using AbhaMicroservice.Application.Interfaces.Infrastructure;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AbhaMicroservice.Infrastructure.HttpClients;

public class AbdmHttpClient : Application.Interfaces.Infrastructure.IAbdmHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly IAbdmAuthClient _authClient;
    private readonly AbdmSettings _settings;
    private readonly ILogger<AbdmHttpClient> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public AbdmHttpClient(HttpClient httpClient, IAbdmAuthClient authClient, IOptions<AbdmSettings> options, ILogger<AbdmHttpClient> logger)
    {
        _httpClient = httpClient;
        _authClient = authClient;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<TResponse> PostAsync<TRequest, TResponse>(
        string endpoint,
        TRequest payload,
        string? userBearerToken = null,
        CancellationToken cancellationToken = default)
    {
        var request = await BuildRequestMessageAsync(HttpMethod.Post, endpoint, userBearerToken, cancellationToken);
        request.Content = JsonContent.Create(payload, options: JsonOptions);

        _logger.LogDebug("POST {Endpoint}", endpoint);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return await HandleResponseAsync<TResponse>(response, endpoint, cancellationToken);
    }

    public async Task<TResponse> GetAsync<TResponse>(
        string endpoint,
        string? userBearerToken = null,
        CancellationToken cancellationToken = default)
    {
        var request = await BuildRequestMessageAsync(HttpMethod.Get, endpoint, userBearerToken, cancellationToken);

        _logger.LogDebug("GET {Endpoint}", endpoint);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return await HandleResponseAsync<TResponse>(response, endpoint, cancellationToken);
    }

    public async Task<byte[]> GetBytesAsync(
        string endpoint,
        string? userBearerToken = null,
        CancellationToken cancellationToken = default)
    {
        var request = await BuildRequestMessageAsync(HttpMethod.Get, endpoint, userBearerToken, cancellationToken);

        _logger.LogDebug("GET (bytes) {Endpoint}", endpoint);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }

    private async Task<HttpRequestMessage> BuildRequestMessageAsync(
        HttpMethod method,
        string endpoint,
        string? userBearerToken,
        CancellationToken cancellationToken)
    {
        var gatewayToken = await _authClient.GetGatewayTokenAsync(cancellationToken);
        var request = new HttpRequestMessage(method, endpoint);

        request.Headers.Add("X-CM-ID", "sbx"); // Sandbox CM ID
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gatewayToken);

        if (!string.IsNullOrEmpty(userBearerToken))
        {
            request.Headers.Add("X-Token", $"Bearer {userBearerToken}");
        }

        return request;
    }

    private async Task<TResponse> HandleResponseAsync<TResponse>(
        HttpResponseMessage response,
        string endpoint,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<TResponse>(
                JsonOptions, cancellationToken);
            return result ?? throw new InvalidOperationException($"Empty response from {endpoint}");
        }

        var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
        _logger.LogError("ABDM API error [{StatusCode}] at {Endpoint}: {Error}",
            (int)response.StatusCode, endpoint, errorContent);

        throw new HttpRequestException(
            $"ABDM API returned {(int)response.StatusCode}: {errorContent}",
            null,
            response.StatusCode);
    }
}

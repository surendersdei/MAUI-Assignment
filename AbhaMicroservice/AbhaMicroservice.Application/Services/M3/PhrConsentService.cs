using AbhaMicroservice.Application.Configuration;
using AbhaMicroservice.Application.DTOs.M3;
using AbhaMicroservice.Application.Interfaces.Infrastructure;
using AbhaMicroservice.Application.Interfaces.M3;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AbhaMicroservice.Application.Services.M3;

public class PhrConsentService : IPhrConsentService
{
    private readonly IAbdmHttpClient _abdmClient;
    private readonly AbdmSettings _settings;
    private readonly ILogger<PhrConsentService> _logger;

    public PhrConsentService(
        IAbdmHttpClient abdmClient,
        IOptions<AbdmSettings> options,
        ILogger<PhrConsentService> logger)
    {
        _abdmClient = abdmClient;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<ConsentResponseDto> RequestConsentAsync(
        ConsentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating consent request for patient: {PatientId}",
            request.Consent.Patient.Id);

        return await _abdmClient.PostAsync<ConsentRequestDto, ConsentResponseDto>(
            $"{_settings.GatewayBaseUrl}/v0.5/consent-requests/init",
            request,
            cancellationToken: cancellationToken);
    }

    public async Task<object> FetchConsentAsync(
        FetchConsentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching consent artefact: {ConsentId}", request.ConsentId);

        return await _abdmClient.PostAsync<FetchConsentRequestDto, object>(
            $"{_settings.GatewayBaseUrl}/v0.5/consents/fetch",
            request,
            cancellationToken: cancellationToken);
    }

    public async Task<object> RequestHealthInformationAsync(
        HealthInfoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Requesting health information for consent: {ConsentId}",
            request.HiRequest.Consent.Id);

        return await _abdmClient.PostAsync<HealthInfoRequestDto, object>(
            $"{_settings.GatewayBaseUrl}/v0.5/health-information/cm/request",
            request,
            cancellationToken: cancellationToken);
    }

    public async Task<LinkedRecordsResponseDto> GetLinkedRecordsAsync(
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching linked health records");

        return await _abdmClient.GetAsync<LinkedRecordsResponseDto>(
            $"{_settings.AbhaBaseUrl}/v3/profile/account/linked-records",
            userBearerToken: bearerToken,
            cancellationToken: cancellationToken);
    }

    public async Task<List<PhrAddressDto>> GetPhrAddressesAsync(
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching PHR addresses");

        return await _abdmClient.GetAsync<List<PhrAddressDto>>(
            $"{_settings.AbhaBaseUrl}/v3/profile/account/phr-address",
            userBearerToken: bearerToken,
            cancellationToken: cancellationToken);
    }

    public async Task<CreatePhrAddressResponseDto> CreatePhrAddressAsync(
        CreatePhrAddressRequestDto request,
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating PHR address: {PhrAddress}", request.PhrAddress);

        return await _abdmClient.PostAsync<CreatePhrAddressRequestDto, CreatePhrAddressResponseDto>(
            $"{_settings.AbhaBaseUrl}/v3/profile/account/phr-address",
            request,
            userBearerToken: bearerToken,
            cancellationToken: cancellationToken);
    }
}

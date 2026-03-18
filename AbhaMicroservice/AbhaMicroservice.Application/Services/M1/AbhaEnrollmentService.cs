using AbhaMicroservice.Application.Configuration;
using AbhaMicroservice.Application.DTOs.M1;
using AbhaMicroservice.Application.Interfaces.Infrastructure;
using AbhaMicroservice.Application.Interfaces.M1;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AbhaMicroservice.Application.Services.M1;

public class AbhaEnrollmentService : IAbhaEnrollmentService
{
    private readonly IAbdmHttpClient _abdmClient;
    private readonly AbdmSettings _settings;
    private readonly ILogger<AbhaEnrollmentService> _logger;

    public AbhaEnrollmentService(
        IAbdmHttpClient abdmClient,
        IOptions<AbdmSettings> options,
        ILogger<AbhaEnrollmentService> logger)
    {
        _abdmClient = abdmClient;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<EnrollmentOtpResponseDto> RequestEnrollmentOtpAsync(
        EnrollmentOtpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Requesting enrollment OTP via {OtpSystem}", request.OtpSystem);

        return await _abdmClient.PostAsync<EnrollmentOtpRequestDto, EnrollmentOtpResponseDto>(
            $"{_settings.AbhaBaseUrl}/v3/enrollment/request/otp",
            request,
            cancellationToken: cancellationToken);
    }

    public async Task<AbhaAccountDto> EnrolByAadhaarAsync(
        EnrolByAadhaarRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enrolling ABHA account by Aadhaar OTP, txnId: {TxnId}", request.TxnId);

        return await _abdmClient.PostAsync<EnrolByAadhaarRequestDto, AbhaAccountDto>(
            $"{_settings.AbhaBaseUrl}/v3/enrollment/enrol/byAadhaar",
            request,
            cancellationToken: cancellationToken);
    }

    public async Task<AbhaAccountDto> EnrolByMobileAsync(
        EnrolByMobileRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enrolling ABHA account by mobile OTP, txnId: {TxnId}", request.TxnId);

        return await _abdmClient.PostAsync<EnrolByMobileRequestDto, AbhaAccountDto>(
            $"{_settings.AbhaBaseUrl}/v3/enrollment/enrol/byMobile",
            request,
            cancellationToken: cancellationToken);
    }

    public async Task<AbhaAddressSuggestionsResponseDto> GetAbhaAddressSuggestionsAsync(
        string txnId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching ABHA address suggestions for txnId: {TxnId}", txnId);

        return await _abdmClient.GetAsync<AbhaAddressSuggestionsResponseDto>(
            $"{_settings.AbhaBaseUrl}/v3/enrollment/enrol/suggestion?txnId={Uri.EscapeDataString(txnId)}",
            cancellationToken: cancellationToken);
    }

    public async Task<CreateAbhaAddressResponseDto> CreateAbhaAddressAsync(
        CreateAbhaAddressRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating ABHA address: {AbhaAddress}", request.AbhaAddress);

        return await _abdmClient.PostAsync<CreateAbhaAddressRequestDto, CreateAbhaAddressResponseDto>(
            $"{_settings.AbhaBaseUrl}/v3/enrollment/enrol/abha-address",
            request,
            cancellationToken: cancellationToken);
    }
}

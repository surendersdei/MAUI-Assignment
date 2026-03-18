using AbhaMicroservice.Application.Configuration;
using AbhaMicroservice.Application.DTOs.M2;
using AbhaMicroservice.Application.Interfaces.Infrastructure;
using AbhaMicroservice.Application.Interfaces.M2;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AbhaMicroservice.Application.Services.M2;

public class AbhaLoginService : IAbhaLoginService
{
    private readonly IAbdmHttpClient _abdmClient;
    private readonly AbdmSettings _settings;
    private readonly ILogger<AbhaLoginService> _logger;

    public AbhaLoginService(
        IAbdmHttpClient abdmClient,
        IOptions<AbdmSettings> options,
        ILogger<AbhaLoginService> logger)
    {
        _abdmClient = abdmClient;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<LoginOtpResponseDto> RequestLoginOtpAsync(
        LoginOtpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Requesting login OTP via authMethod: {AuthMethod}", request.AuthMethod);

        return await _abdmClient.PostAsync<LoginOtpRequestDto, LoginOtpResponseDto>(
            $"{_settings.AbhaBaseUrl}/v3/profile/login/request/otp",
            request,
            cancellationToken: cancellationToken);
    }

    public async Task<VerifyLoginOtpResponseDto> VerifyLoginOtpAsync(
        VerifyLoginOtpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Verifying login OTP for txnId: {TxnId}", request.TxnId);

        return await _abdmClient.PostAsync<VerifyLoginOtpRequestDto, VerifyLoginOtpResponseDto>(
            $"{_settings.AbhaBaseUrl}/v3/profile/login/verify/otp",
            request,
            cancellationToken: cancellationToken);
    }

    public async Task<AbhaProfileDto> GetProfileAsync(
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching ABHA profile");

        return await _abdmClient.GetAsync<AbhaProfileDto>(
            $"{_settings.AbhaBaseUrl}/v3/profile/account",
            userBearerToken: bearerToken,
            cancellationToken: cancellationToken);
    }

    public async Task<byte[]> GetAbhaCardAsync(
        string bearerToken,
        string format = "pdf",
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching ABHA card in format: {Format}", format);

        return await _abdmClient.GetBytesAsync(
            $"{_settings.AbhaBaseUrl}/v3/profile/account/abha-card?type={format}",
            userBearerToken: bearerToken,
            cancellationToken: cancellationToken);
    }

    public async Task<byte[]> GetQrCodeAsync(
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching ABHA QR code");

        return await _abdmClient.GetBytesAsync(
            $"{_settings.AbhaBaseUrl}/v3/profile/account/qr-code",
            userBearerToken: bearerToken,
            cancellationToken: cancellationToken);
    }

    public async Task<VerifyLoginOtpResponseDto> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Refreshing ABHA authentication token");

        return await _abdmClient.PostAsync<RefreshTokenRequestDto, VerifyLoginOtpResponseDto>(
            $"{_settings.AbhaBaseUrl}/v3/profile/login/refresh-token",
            request,
            cancellationToken: cancellationToken);
    }

    public async Task<LoginOtpResponseDto> RequestDeleteAccountOtpAsync(
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Requesting delete account OTP");

        return await _abdmClient.PostAsync<object, LoginOtpResponseDto>(
            $"{_settings.AbhaBaseUrl}/v3/profile/account/request/otp",
            new { },
            userBearerToken: bearerToken,
            cancellationToken: cancellationToken);
    }

    public async Task DeleteAccountAsync(
        DeleteAccountRequestDto request,
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting ABHA account for txnId: {TxnId}", request.TxnId);

        await _abdmClient.PostAsync<DeleteAccountRequestDto, object>(
            $"{_settings.AbhaBaseUrl}/v3/profile/account/delete",
            request,
            userBearerToken: bearerToken,
            cancellationToken: cancellationToken);
    }
}

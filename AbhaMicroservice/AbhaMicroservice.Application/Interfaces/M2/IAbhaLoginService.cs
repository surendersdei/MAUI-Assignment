using AbhaMicroservice.Application.DTOs.M2;

namespace AbhaMicroservice.Application.Interfaces.M2;

public interface IAbhaLoginService
{
    /// <summary>
    /// Requests OTP for ABHA login via Aadhaar, mobile, or ABHA number.
    /// M2 - Step 1
    /// </summary>
    Task<LoginOtpResponseDto> RequestLoginOtpAsync(LoginOtpRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifies the OTP and returns authentication tokens.
    /// M2 - Step 2
    /// </summary>
    Task<VerifyLoginOtpResponseDto> VerifyLoginOtpAsync(VerifyLoginOtpRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches the ABHA account profile details using the Bearer token.
    /// M2 - Profile
    /// </summary>
    Task<AbhaProfileDto> GetProfileAsync(string bearerToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the ABHA card as a downloadable byte array (PDF or PNG).
    /// M2 - ABHA Card
    /// </summary>
    Task<byte[]> GetAbhaCardAsync(string bearerToken, string format = "pdf", CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the ABHA QR code as a PNG byte array.
    /// M2 - QR Code
    /// </summary>
    Task<byte[]> GetQrCodeAsync(string bearerToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Refreshes the authentication token using the refresh token.
    /// M2 - Token Refresh
    /// </summary>
    Task<VerifyLoginOtpResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Initiates account deletion OTP.
    /// M2 - Delete Account
    /// </summary>
    Task<LoginOtpResponseDto> RequestDeleteAccountOtpAsync(string bearerToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Confirms ABHA account deletion with OTP verification.
    /// M2 - Confirm Delete
    /// </summary>
    Task DeleteAccountAsync(DeleteAccountRequestDto request, string bearerToken, CancellationToken cancellationToken = default);
}

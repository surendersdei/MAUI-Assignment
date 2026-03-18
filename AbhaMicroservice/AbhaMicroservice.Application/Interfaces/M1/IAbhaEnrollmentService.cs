using AbhaMicroservice.Application.DTOs.M1;

namespace AbhaMicroservice.Application.Interfaces.M1;

public interface IAbhaEnrollmentService
{
    /// <summary>
    /// Sends OTP to the specified mobile or Aadhaar for ABHA enrollment.
    /// M1 - Step 1
    /// </summary>
    Task<EnrollmentOtpResponseDto> RequestEnrollmentOtpAsync(EnrollmentOtpRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifies Aadhaar OTP and creates a new ABHA account.
    /// M1 - Step 2 (Aadhaar-based)
    /// </summary>
    Task<AbhaAccountDto> EnrolByAadhaarAsync(EnrolByAadhaarRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifies mobile OTP and creates a new ABHA account (mobile-only enrollment).
    /// M1 - Step 2 (Mobile-based)
    /// </summary>
    Task<AbhaAccountDto> EnrolByMobileAsync(EnrolByMobileRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves ABHA address suggestions based on the transaction ID.
    /// M1 - Step 3
    /// </summary>
    Task<AbhaAddressSuggestionsResponseDto> GetAbhaAddressSuggestionsAsync(string txnId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an ABHA address (PHR address) for the enrolled account.
    /// M1 - Step 4
    /// </summary>
    Task<CreateAbhaAddressResponseDto> CreateAbhaAddressAsync(CreateAbhaAddressRequestDto request, CancellationToken cancellationToken = default);
}

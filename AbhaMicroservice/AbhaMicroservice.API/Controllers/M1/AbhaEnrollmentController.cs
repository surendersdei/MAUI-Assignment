using AbhaMicroservice.Application.Common;
using AbhaMicroservice.Application.DTOs.M1;
using AbhaMicroservice.Application.Interfaces.M1;
using Microsoft.AspNetCore.Mvc;

namespace AbhaMicroservice.API.Controllers.M1;

/// <summary>
/// M1 - ABHA Enrollment APIs
/// Handles ABHA number creation via Aadhaar or mobile OTP
/// </summary>
[ApiController]
[Route("api/v1/m1/enrollment")]
[Produces("application/json")]
public class AbhaEnrollmentController : ControllerBase
{
    private readonly IAbhaEnrollmentService _enrollmentService;
    private readonly ILogger<AbhaEnrollmentController> _logger;

    public AbhaEnrollmentController(
        IAbhaEnrollmentService enrollmentService,
        ILogger<AbhaEnrollmentController> logger)
    {
        _enrollmentService = enrollmentService;
        _logger = logger;
    }

    /// <summary>
    /// Step 1: Request OTP for ABHA enrollment via Aadhaar or Mobile.
    /// </summary>
    /// <param name="request">OTP request with Aadhaar/mobile and OTP system type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Transaction ID for subsequent steps.</returns>
    [HttpPost("request/otp")]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentOtpResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestOtp(
        [FromBody] EnrollmentOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M1: OTP request via {OtpSystem}", request.OtpSystem);
        var result = await _enrollmentService.RequestEnrollmentOtpAsync(request, cancellationToken);
        return Ok(ApiResponse<EnrollmentOtpResponseDto>.Ok(result));
    }

    /// <summary>
    /// Step 2a: Enrol ABHA account using Aadhaar OTP.
    /// </summary>
    /// <param name="request">Transaction ID and OTP from Aadhaar verification.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>ABHA account details.</returns>
    [HttpPost("enrol/byAadhaar")]
    [ProducesResponseType(typeof(ApiResponse<AbhaAccountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EnrolByAadhaar(
        [FromBody] EnrolByAadhaarRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M1: Enrolling by Aadhaar OTP, txnId: {TxnId}", request.TxnId);
        var result = await _enrollmentService.EnrolByAadhaarAsync(request, cancellationToken);
        return Ok(ApiResponse<AbhaAccountDto>.Ok(result, "ABHA account created successfully"));
    }

    /// <summary>
    /// Step 2b: Enrol ABHA account using Mobile OTP.
    /// </summary>
    /// <param name="request">Transaction ID and OTP from mobile verification.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>ABHA account details.</returns>
    [HttpPost("enrol/byMobile")]
    [ProducesResponseType(typeof(ApiResponse<AbhaAccountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EnrolByMobile(
        [FromBody] EnrolByMobileRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M1: Enrolling by mobile OTP, txnId: {TxnId}", request.TxnId);
        var result = await _enrollmentService.EnrolByMobileAsync(request, cancellationToken);
        return Ok(ApiResponse<AbhaAccountDto>.Ok(result, "ABHA account created via mobile successfully"));
    }

    /// <summary>
    /// Step 3: Get ABHA address suggestions after enrollment.
    /// </summary>
    /// <param name="txnId">Transaction ID from the enrollment step.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of suggested ABHA addresses.</returns>
    [HttpGet("enrol/suggestion")]
    [ProducesResponseType(typeof(ApiResponse<AbhaAddressSuggestionsResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAbhaAddressSuggestions(
        [FromQuery] string txnId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M1: Fetching ABHA address suggestions for txnId: {TxnId}", txnId);
        var result = await _enrollmentService.GetAbhaAddressSuggestionsAsync(txnId, cancellationToken);
        return Ok(ApiResponse<AbhaAddressSuggestionsResponseDto>.Ok(result));
    }

    /// <summary>
    /// Step 4: Create a custom ABHA address after enrollment.
    /// </summary>
    /// <param name="request">Transaction ID and chosen ABHA address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Confirmation of ABHA address creation.</returns>
    [HttpPost("enrol/abha-address")]
    [ProducesResponseType(typeof(ApiResponse<CreateAbhaAddressResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAbhaAddress(
        [FromBody] CreateAbhaAddressRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M1: Creating ABHA address: {AbhaAddress}", request.AbhaAddress);
        var result = await _enrollmentService.CreateAbhaAddressAsync(request, cancellationToken);
        return Ok(ApiResponse<CreateAbhaAddressResponseDto>.Ok(result, "ABHA address created successfully"));
    }
}

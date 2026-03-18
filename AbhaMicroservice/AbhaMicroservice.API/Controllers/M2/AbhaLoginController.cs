using AbhaMicroservice.Application.Common;
using AbhaMicroservice.Application.DTOs.M2;
using AbhaMicroservice.Application.Interfaces.M2;
using Microsoft.AspNetCore.Mvc;

namespace AbhaMicroservice.API.Controllers.M2;

/// <summary>
/// M2 - ABHA Login and Profile APIs
/// Handles ABHA login, profile management, and account operations
/// </summary>
[ApiController]
[Route("api/v1/m2/profile")]
[Produces("application/json")]
public class AbhaLoginController : ControllerBase
{
    private readonly IAbhaLoginService _loginService;
    private readonly ILogger<AbhaLoginController> _logger;

    public AbhaLoginController(
        IAbhaLoginService loginService,
        ILogger<AbhaLoginController> logger)
    {
        _loginService = loginService;
        _logger = logger;
    }

    /// <summary>
    /// Step 1: Request login OTP via Aadhaar, mobile, or ABHA number.
    /// </summary>
    /// <param name="request">Auth value and method (AADHAAR_OTP, MOBILE_OTP, ABHA_NUMBER).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Transaction ID for OTP verification.</returns>
    [HttpPost("login/request/otp")]
    [ProducesResponseType(typeof(ApiResponse<LoginOtpResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestLoginOtp(
        [FromBody] LoginOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M2: Login OTP request via {AuthMethod}", request.AuthMethod);
        var result = await _loginService.RequestLoginOtpAsync(request, cancellationToken);
        return Ok(ApiResponse<LoginOtpResponseDto>.Ok(result));
    }

    /// <summary>
    /// Step 2: Verify OTP and receive authentication tokens.
    /// </summary>
    /// <param name="request">Transaction ID and OTP.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Bearer token, refresh token and expiry details.</returns>
    [HttpPost("login/verify/otp")]
    [ProducesResponseType(typeof(ApiResponse<VerifyLoginOtpResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> VerifyLoginOtp(
        [FromBody] VerifyLoginOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M2: Verifying login OTP for txnId: {TxnId}", request.TxnId);
        var result = await _loginService.VerifyLoginOtpAsync(request, cancellationToken);
        return Ok(ApiResponse<VerifyLoginOtpResponseDto>.Ok(result, "Login successful"));
    }

    /// <summary>
    /// Refresh authentication token using the refresh token.
    /// </summary>
    /// <param name="request">Refresh token request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>New bearer and refresh tokens.</returns>
    [HttpPost("login/refresh-token")]
    [ProducesResponseType(typeof(ApiResponse<VerifyLoginOtpResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RefreshToken(
        [FromBody] RefreshTokenRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _loginService.RefreshTokenAsync(request, cancellationToken);
        return Ok(ApiResponse<VerifyLoginOtpResponseDto>.Ok(result, "Token refreshed"));
    }

    /// <summary>
    /// Get ABHA account profile (requires user bearer token).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>ABHA profile details.</returns>
    [HttpGet("account")]
    [ProducesResponseType(typeof(ApiResponse<AbhaProfileDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var bearerToken = ExtractBearerToken();
        if (string.IsNullOrEmpty(bearerToken))
            return Unauthorized(ApiResponse<object>.Fail("User bearer token is required in Authorization header"));

        _logger.LogInformation("M2: Fetching ABHA profile");
        var result = await _loginService.GetProfileAsync(bearerToken, cancellationToken);
        return Ok(ApiResponse<AbhaProfileDto>.Ok(result));
    }

    /// <summary>
    /// Download ABHA card as PDF or PNG.
    /// </summary>
    /// <param name="format">Format: pdf or png (default: pdf).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>ABHA card file bytes.</returns>
    [HttpGet("account/abha-card")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAbhaCard(
        [FromQuery] string format = "pdf",
        CancellationToken cancellationToken = default)
    {
        var bearerToken = ExtractBearerToken();
        if (string.IsNullOrEmpty(bearerToken))
            return Unauthorized(ApiResponse<object>.Fail("User bearer token is required in Authorization header"));

        _logger.LogInformation("M2: Fetching ABHA card in {Format} format", format);
        var cardBytes = await _loginService.GetAbhaCardAsync(bearerToken, format, cancellationToken);

        var contentType = format.Equals("png", StringComparison.OrdinalIgnoreCase)
            ? "image/png"
            : "application/pdf";

        return File(cardBytes, contentType, $"abha-card.{format}");
    }

    /// <summary>
    /// Get ABHA QR code as PNG image.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>QR code PNG bytes.</returns>
    [HttpGet("account/qr-code")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetQrCode(CancellationToken cancellationToken)
    {
        var bearerToken = ExtractBearerToken();
        if (string.IsNullOrEmpty(bearerToken))
            return Unauthorized(ApiResponse<object>.Fail("User bearer token is required in Authorization header"));

        _logger.LogInformation("M2: Fetching ABHA QR code");
        var qrBytes = await _loginService.GetQrCodeAsync(bearerToken, cancellationToken);
        return File(qrBytes, "image/png", "abha-qr-code.png");
    }

    /// <summary>
    /// Request OTP for account deletion.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Transaction ID for deletion confirmation.</returns>
    [HttpPost("account/request-delete-otp")]
    [ProducesResponseType(typeof(ApiResponse<LoginOtpResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RequestDeleteAccountOtp(CancellationToken cancellationToken)
    {
        var bearerToken = ExtractBearerToken();
        if (string.IsNullOrEmpty(bearerToken))
            return Unauthorized(ApiResponse<object>.Fail("User bearer token is required in Authorization header"));

        var result = await _loginService.RequestDeleteAccountOtpAsync(bearerToken, cancellationToken);
        return Ok(ApiResponse<LoginOtpResponseDto>.Ok(result));
    }

    /// <summary>
    /// Permanently delete ABHA account after OTP verification.
    /// </summary>
    /// <param name="request">Transaction ID and OTP for deletion confirmation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    [HttpPost("account/delete")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteAccount(
        [FromBody] DeleteAccountRequestDto request,
        CancellationToken cancellationToken)
    {
        var bearerToken = ExtractBearerToken();
        if (string.IsNullOrEmpty(bearerToken))
            return Unauthorized(ApiResponse<object>.Fail("User bearer token is required in Authorization header"));

        await _loginService.DeleteAccountAsync(request, bearerToken, cancellationToken);
        return Ok(ApiResponse<object>.Ok(new object(), "ABHA account deleted successfully"));
    }

    private string? ExtractBearerToken()
    {
        var authHeader = Request.Headers.Authorization.ToString();
        if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return authHeader["Bearer ".Length..].Trim();
        return null;
    }
}

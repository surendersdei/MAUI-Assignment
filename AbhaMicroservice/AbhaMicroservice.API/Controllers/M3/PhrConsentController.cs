using AbhaMicroservice.Application.Common;
using AbhaMicroservice.Application.DTOs.M3;
using AbhaMicroservice.Application.Interfaces.M3;
using Microsoft.AspNetCore.Mvc;

namespace AbhaMicroservice.API.Controllers.M3;

/// <summary>
/// M3 - PHR Address, Consent, and Health Record APIs
/// Handles PHR address management, consent workflows, and health data exchange
/// </summary>
[ApiController]
[Route("api/v1/m3")]
[Produces("application/json")]
public class PhrConsentController : ControllerBase
{
    private readonly IPhrConsentService _phrConsentService;
    private readonly ILogger<PhrConsentController> _logger;

    public PhrConsentController(
        IPhrConsentService phrConsentService,
        ILogger<PhrConsentController> logger)
    {
        _phrConsentService = phrConsentService;
        _logger = logger;
    }

    /// <summary>
    /// Get all PHR addresses linked to the ABHA account.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of PHR addresses.</returns>
    [HttpGet("phr-address")]
    [ProducesResponseType(typeof(ApiResponse<List<PhrAddressDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPhrAddresses(CancellationToken cancellationToken)
    {
        var bearerToken = ExtractBearerToken();
        if (string.IsNullOrEmpty(bearerToken))
            return Unauthorized(ApiResponse<object>.Fail("User bearer token is required"));

        _logger.LogInformation("M3: Fetching PHR addresses");
        var result = await _phrConsentService.GetPhrAddressesAsync(bearerToken, cancellationToken);
        return Ok(ApiResponse<List<PhrAddressDto>>.Ok(result));
    }

    /// <summary>
    /// Create a new PHR address for the ABHA account.
    /// </summary>
    /// <param name="request">PHR address request with transaction ID and desired address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created PHR address details.</returns>
    [HttpPost("phr-address")]
    [ProducesResponseType(typeof(ApiResponse<CreatePhrAddressResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreatePhrAddress(
        [FromBody] CreatePhrAddressRequestDto request,
        CancellationToken cancellationToken)
    {
        var bearerToken = ExtractBearerToken();
        if (string.IsNullOrEmpty(bearerToken))
            return Unauthorized(ApiResponse<object>.Fail("User bearer token is required"));

        _logger.LogInformation("M3: Creating PHR address: {PhrAddress}", request.PhrAddress);
        var result = await _phrConsentService.CreatePhrAddressAsync(request, bearerToken, cancellationToken);
        return Ok(ApiResponse<CreatePhrAddressResponseDto>.Ok(result, "PHR address created successfully"));
    }

    /// <summary>
    /// Get linked health records for the authenticated ABHA account.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of linked patient contexts and care contexts.</returns>
    [HttpGet("linked-records")]
    [ProducesResponseType(typeof(ApiResponse<LinkedRecordsResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetLinkedRecords(CancellationToken cancellationToken)
    {
        var bearerToken = ExtractBearerToken();
        if (string.IsNullOrEmpty(bearerToken))
            return Unauthorized(ApiResponse<object>.Fail("User bearer token is required"));

        _logger.LogInformation("M3: Fetching linked health records");
        var result = await _phrConsentService.GetLinkedRecordsAsync(bearerToken, cancellationToken);
        return Ok(ApiResponse<LinkedRecordsResponseDto>.Ok(result));
    }

    /// <summary>
    /// Initiate a consent request for accessing patient health records.
    /// </summary>
    /// <param name="request">Consent request with patient ABHA, HIU details, and data requirements.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Consent request ID.</returns>
    [HttpPost("consent/request")]
    [ProducesResponseType(typeof(ApiResponse<ConsentResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestConsent(
        [FromBody] ConsentRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M3: Creating consent request for patient: {PatientId}",
            request.Consent.Patient.Id);
        var result = await _phrConsentService.RequestConsentAsync(request, cancellationToken);
        return Ok(ApiResponse<ConsentResponseDto>.Ok(result, "Consent request submitted"));
    }

    /// <summary>
    /// Fetch details of an existing consent artefact.
    /// </summary>
    /// <param name="request">Consent fetch request with consent artefact ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Consent artefact details.</returns>
    [HttpPost("consent/fetch")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FetchConsent(
        [FromBody] FetchConsentRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M3: Fetching consent artefact: {ConsentId}", request.ConsentId);
        var result = await _phrConsentService.FetchConsentAsync(request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(result));
    }

    /// <summary>
    /// Request health information transfer using a consent artefact.
    /// </summary>
    /// <param name="request">Health information request with consent ID and key material.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Request acknowledgment.</returns>
    [HttpPost("health-information/request")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestHealthInformation(
        [FromBody] HealthInfoRequestDto request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("M3: Requesting health information for consent: {ConsentId}",
            request.HiRequest.Consent.Id);
        var result = await _phrConsentService.RequestHealthInformationAsync(request, cancellationToken);
        return Accepted(ApiResponse<object>.Ok(result, "Health information request submitted"));
    }

    private string? ExtractBearerToken()
    {
        var authHeader = Request.Headers.Authorization.ToString();
        if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return authHeader["Bearer ".Length..].Trim();
        return null;
    }
}

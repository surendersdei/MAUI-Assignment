using AbhaMicroservice.Application.DTOs.M3;

namespace AbhaMicroservice.Application.Interfaces.M3;

public interface IPhrConsentService
{
    /// <summary>
    /// Creates a consent request for accessing patient health records.
    /// M3 - Consent Step 1
    /// </summary>
    Task<ConsentResponseDto> RequestConsentAsync(ConsentRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches the details of an existing consent artefact.
    /// M3 - Consent Step 2
    /// </summary>
    Task<object> FetchConsentAsync(FetchConsentRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Initiates a health information transfer request using a consent artefact.
    /// M3 - Health Information
    /// </summary>
    Task<object> RequestHealthInformationAsync(HealthInfoRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the list of linked health records for a given ABHA address.
    /// M3 - Linked Records
    /// </summary>
    Task<LinkedRecordsResponseDto> GetLinkedRecordsAsync(string bearerToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all PHR addresses associated with the logged-in ABHA account.
    /// M3 - PHR Addresses
    /// </summary>
    Task<List<PhrAddressDto>> GetPhrAddressesAsync(string bearerToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new PHR address for the ABHA account.
    /// M3 - Create PHR Address
    /// </summary>
    Task<CreatePhrAddressResponseDto> CreatePhrAddressAsync(CreatePhrAddressRequestDto request, string bearerToken, CancellationToken cancellationToken = default);
}

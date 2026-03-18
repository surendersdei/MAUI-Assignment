using System.Text.Json.Serialization;

namespace AbhaMicroservice.Application.DTOs.M3;

// PHR Address
public class PhrAddressDto
{
    [JsonPropertyName("phrAddress")]
    public string PhrAddress { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("preferred")]
    public bool Preferred { get; set; }
}

public class CreatePhrAddressRequestDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("phrAddress")]
    public string PhrAddress { get; set; } = string.Empty;
}

public class CreatePhrAddressResponseDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("phrAddress")]
    public string PhrAddress { get; set; } = string.Empty;
}

// Consent Request
public class ConsentRequestDto
{
    [JsonPropertyName("requestId")]
    public string RequestId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = DateTime.UtcNow.ToString("o");

    [JsonPropertyName("consent")]
    public ConsentDetailDto Consent { get; set; } = new();
}

public class ConsentDetailDto
{
    [JsonPropertyName("purpose")]
    public ConsentPurposeDto Purpose { get; set; } = new();

    [JsonPropertyName("patient")]
    public ConsentPatientDto Patient { get; set; } = new();

    [JsonPropertyName("hiu")]
    public ConsentHiuDto Hiu { get; set; } = new();

    [JsonPropertyName("requester")]
    public ConsentRequesterDto Requester { get; set; } = new();

    [JsonPropertyName("hiTypes")]
    public List<string> HiTypes { get; set; } = [];

    [JsonPropertyName("permission")]
    public ConsentPermissionDto Permission { get; set; } = new();
}

public class ConsentPurposeDto
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("refUri")]
    public string? RefUri { get; set; }
}

public class ConsentPatientDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty; // ABHA Address of the patient
}

public class ConsentHiuDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty; // HIU ID
}

public class ConsentRequesterDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("identifier")]
    public ConsentRequesterIdentifierDto Identifier { get; set; } = new();
}

public class ConsentRequesterIdentifierDto
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;

    [JsonPropertyName("system")]
    public string System { get; set; } = string.Empty;
}

public class ConsentPermissionDto
{
    [JsonPropertyName("accessMode")]
    public string AccessMode { get; set; } = "VIEW"; // VIEW, STORE, QUERY, STREAM

    [JsonPropertyName("dateRange")]
    public ConsentDateRangeDto DateRange { get; set; } = new();

    [JsonPropertyName("dataEraseAt")]
    public string DataEraseAt { get; set; } = string.Empty;

    [JsonPropertyName("frequency")]
    public ConsentFrequencyDto Frequency { get; set; } = new();
}

public class ConsentDateRangeDto
{
    [JsonPropertyName("from")]
    public string From { get; set; } = string.Empty;

    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;
}

public class ConsentFrequencyDto
{
    [JsonPropertyName("unit")]
    public string Unit { get; set; } = "HOUR"; // HOUR, WEEK, DAY, MONTH, YEAR

    [JsonPropertyName("value")]
    public int Value { get; set; } = 1;

    [JsonPropertyName("repeats")]
    public int Repeats { get; set; } = 0;
}

public class ConsentResponseDto
{
    [JsonPropertyName("requestId")]
    public string RequestId { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = string.Empty;

    [JsonPropertyName("consentRequest")]
    public ConsentRequestStatusDto? ConsentRequest { get; set; }
}

public class ConsentRequestStatusDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

// Fetch Consent
public class FetchConsentRequestDto
{
    [JsonPropertyName("requestId")]
    public string RequestId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = DateTime.UtcNow.ToString("o");

    [JsonPropertyName("consentId")]
    public string ConsentId { get; set; } = string.Empty;
}

// Health Information Request
public class HealthInfoRequestDto
{
    [JsonPropertyName("requestId")]
    public string RequestId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = DateTime.UtcNow.ToString("o");

    [JsonPropertyName("hiRequest")]
    public HiRequestDetailDto HiRequest { get; set; } = new();
}

public class HiRequestDetailDto
{
    [JsonPropertyName("consent")]
    public HiRequestConsentDto Consent { get; set; } = new();

    [JsonPropertyName("dateRange")]
    public ConsentDateRangeDto DateRange { get; set; } = new();

    [JsonPropertyName("dataPushUrl")]
    public string DataPushUrl { get; set; } = string.Empty;

    [JsonPropertyName("keyMaterial")]
    public KeyMaterialDto KeyMaterial { get; set; } = new();
}

public class HiRequestConsentDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty; // Consent Artefact ID
}

public class KeyMaterialDto
{
    [JsonPropertyName("cryptoAlg")]
    public string CryptoAlg { get; set; } = "ECDH";

    [JsonPropertyName("curve")]
    public string Curve { get; set; } = "Curve25519";

    [JsonPropertyName("dhPublicKey")]
    public DhPublicKeyDto DhPublicKey { get; set; } = new();

    [JsonPropertyName("nonce")]
    public string Nonce { get; set; } = string.Empty;
}

public class DhPublicKeyDto
{
    [JsonPropertyName("expiry")]
    public string Expiry { get; set; } = string.Empty;

    [JsonPropertyName("parameters")]
    public string Parameters { get; set; } = "Curve25519/32byte random key";

    [JsonPropertyName("keyValue")]
    public string KeyValue { get; set; } = string.Empty;
}

// Linked Health Records
public class LinkedRecordsResponseDto
{
    [JsonPropertyName("abhaAddress")]
    public string AbhaAddress { get; set; } = string.Empty;

    [JsonPropertyName("linkedPatientContexts")]
    public List<LinkedPatientContextDto> LinkedPatientContexts { get; set; } = [];
}

public class LinkedPatientContextDto
{
    [JsonPropertyName("hip")]
    public HipInfoDto Hip { get; set; } = new();

    [JsonPropertyName("patient")]
    public LinkedPatientDto Patient { get; set; } = new();
}

public class HipInfoDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class LinkedPatientDto
{
    [JsonPropertyName("referenceNumber")]
    public string ReferenceNumber { get; set; } = string.Empty;

    [JsonPropertyName("display")]
    public string Display { get; set; } = string.Empty;

    [JsonPropertyName("careContexts")]
    public List<CareContextDto> CareContexts { get; set; } = [];
}

public class CareContextDto
{
    [JsonPropertyName("referenceNumber")]
    public string ReferenceNumber { get; set; } = string.Empty;

    [JsonPropertyName("display")]
    public string Display { get; set; } = string.Empty;
}

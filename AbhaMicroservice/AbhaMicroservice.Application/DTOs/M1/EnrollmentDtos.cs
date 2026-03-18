using System.Text.Json.Serialization;

namespace AbhaMicroservice.Application.DTOs.M1;

// Request OTP
public class EnrollmentOtpRequestDto
{
    [JsonPropertyName("mobile")]
    public string? Mobile { get; set; }

    [JsonPropertyName("aadhaar")]
    public string? Aadhaar { get; set; }

    [JsonPropertyName("otpSystem")]
    public string OtpSystem { get; set; } = "aadhaar"; // "aadhaar" or "mobile"
}

public class EnrollmentOtpResponseDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

// Verify OTP and Enrol by Aadhaar
public class EnrolByAadhaarRequestDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("otp")]
    public string Otp { get; set; } = string.Empty;

    [JsonPropertyName("mobile")]
    public string? Mobile { get; set; }
}

// Enrol by Mobile (after Aadhaar verification)
public class EnrolByMobileRequestDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("otp")]
    public string Otp { get; set; } = string.Empty;
}

// Account details returned after enrollment
public class AbhaAccountDto
{
    [JsonPropertyName("ABHANumber")]
    public string AbhaNumber { get; set; } = string.Empty;

    [JsonPropertyName("preferredAbhaAddress")]
    public string PreferredAbhaAddress { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("gender")]
    public string Gender { get; set; } = string.Empty;

    [JsonPropertyName("yearOfBirth")]
    public string YearOfBirth { get; set; } = string.Empty;

    [JsonPropertyName("monthOfBirth")]
    public string MonthOfBirth { get; set; } = string.Empty;

    [JsonPropertyName("dayOfBirth")]
    public string DayOfBirth { get; set; } = string.Empty;

    [JsonPropertyName("mobile")]
    public string Mobile { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("profilePhoto")]
    public string? ProfilePhoto { get; set; }

    [JsonPropertyName("kycStatus")]
    public string KycStatus { get; set; } = string.Empty;

    [JsonPropertyName("txnId")]
    public string? TxnId { get; set; }
}

// ABHA Address Suggestions
public class AbhaAddressSuggestionsResponseDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("abhaAddressList")]
    public List<string> AbhaAddressList { get; set; } = [];
}

// Create ABHA Address
public class CreateAbhaAddressRequestDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("abhaAddress")]
    public string AbhaAddress { get; set; } = string.Empty;
}

public class CreateAbhaAddressResponseDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("healthIdNumber")]
    public string HealthIdNumber { get; set; } = string.Empty;

    [JsonPropertyName("preferredAbhaAddress")]
    public string PreferredAbhaAddress { get; set; } = string.Empty;

    [JsonPropertyName("isNew")]
    public bool IsNew { get; set; }
}

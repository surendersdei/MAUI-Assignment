using System.Text.Json.Serialization;

namespace AbhaMicroservice.Application.DTOs.M2;

// Login OTP Request
public class LoginOtpRequestDto
{
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty; // mobile/aadhaar/ABHA number

    [JsonPropertyName("authMethod")]
    public string AuthMethod { get; set; } = string.Empty; // "AADHAAR_OTP", "MOBILE_OTP", "ABHA_NUMBER"

    [JsonPropertyName("otpSystem")]
    public string? OtpSystem { get; set; } // "aadhaar" or "abdm"
}

public class LoginOtpResponseDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

// Verify Login OTP
public class VerifyLoginOtpRequestDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("otp")]
    public string Otp { get; set; } = string.Empty;

    [JsonPropertyName("authMethod")]
    public string? AuthMethod { get; set; }
}

public class VerifyLoginOtpResponseDto
{
    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    [JsonPropertyName("expiresIn")]
    public long ExpiresIn { get; set; }

    [JsonPropertyName("refreshToken")]
    public string? RefreshToken { get; set; }

    [JsonPropertyName("refreshExpiresIn")]
    public long RefreshExpiresIn { get; set; }

    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;
}

// Profile/Account Response
public class AbhaProfileDto
{
    [JsonPropertyName("ABHANumber")]
    public string AbhaNumber { get; set; } = string.Empty;

    [JsonPropertyName("preferredAbhaAddress")]
    public string PreferredAbhaAddress { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("gender")]
    public string Gender { get; set; } = string.Empty;

    [JsonPropertyName("dateOfBirth")]
    public string DateOfBirth { get; set; } = string.Empty;

    [JsonPropertyName("mobile")]
    public string Mobile { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("districtName")]
    public string? DistrictName { get; set; }

    [JsonPropertyName("stateName")]
    public string? StateName { get; set; }

    [JsonPropertyName("pincode")]
    public string? Pincode { get; set; }

    [JsonPropertyName("profilePhoto")]
    public string? ProfilePhoto { get; set; }

    [JsonPropertyName("kycStatus")]
    public string KycStatus { get; set; } = string.Empty;

    [JsonPropertyName("kycVerified")]
    public bool KycVerified { get; set; }
}

// ABHA Card Response
public class AbhaCardResponseDto
{
    [JsonPropertyName("abhaCardBytes")]
    public string AbhaCardBytes { get; set; } = string.Empty; // Base64 encoded PDF/PNG
}

// Token Refresh
public class RefreshTokenRequestDto
{
    [JsonPropertyName("refreshToken")]
    public string RefreshToken { get; set; } = string.Empty;
}

// Delete ABHA Account
public class DeleteAccountRequestDto
{
    [JsonPropertyName("txnId")]
    public string TxnId { get; set; } = string.Empty;

    [JsonPropertyName("otp")]
    public string Otp { get; set; } = string.Empty;
}

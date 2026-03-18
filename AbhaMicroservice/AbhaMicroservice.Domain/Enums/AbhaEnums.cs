namespace AbhaMicroservice.Domain.Enums;

public enum OtpSystem
{
    Aadhaar,
    Mobile
}

public enum AuthMethod
{
    Aadhaar,
    Mobile,
    AbhaNumber,
    AbhaAddress
}

public enum ConsentStatus
{
    Requested,
    Granted,
    Denied,
    Revoked,
    Expired
}

public enum HealthInfoType
{
    Prescription,
    DiagnosticReport,
    OPConsultation,
    DischargeSummary,
    ImmunizationRecord,
    HealthDocumentRecord,
    WellnessRecord
}

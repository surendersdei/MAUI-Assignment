# ABHA Microservice

A .NET 8 microservice for **Ayushman Bharat Health Account (ABHA)** API integration as per the ABDM (Ayushman Bharat Digital Mission) specifications.

## Overview

This microservice provides REST APIs for integrating with the ABDM gateway covering three milestones:

| Milestone | Description | Endpoints |
|-----------|-------------|-----------|
| **M1** | ABHA Number Enrollment | `/api/v1/m1/enrollment/*` |
| **M2** | ABHA Login & Profile Management | `/api/v1/m2/profile/*` |
| **M3** | PHR Address, Consent & Health Records | `/api/v1/m3/*` |

## Architecture

Clean Architecture with four layers:

```
AbhaMicroservice/
├── AbhaMicroservice.API/           # ASP.NET Core Web API (Controllers, Middleware, Extensions)
├── AbhaMicroservice.Application/   # Business Logic (Services, Interfaces, DTOs)
├── AbhaMicroservice.Infrastructure/ # External Integrations (ABDM HTTP Clients, Crypto)
└── AbhaMicroservice.Domain/        # Domain Entities and Enums
```

## M1 - ABHA Enrollment APIs

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/v1/m1/enrollment/request/otp` | Step 1: Request OTP via Aadhaar or Mobile |
| POST | `/api/v1/m1/enrollment/enrol/byAadhaar` | Step 2a: Enrol using Aadhaar OTP |
| POST | `/api/v1/m1/enrollment/enrol/byMobile` | Step 2b: Enrol using Mobile OTP |
| GET  | `/api/v1/m1/enrollment/enrol/suggestion` | Step 3: Get ABHA address suggestions |
| POST | `/api/v1/m1/enrollment/enrol/abha-address` | Step 4: Create chosen ABHA address |

## M2 - ABHA Login & Profile APIs

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/v1/m2/profile/login/request/otp` | Step 1: Request login OTP |
| POST | `/api/v1/m2/profile/login/verify/otp` | Step 2: Verify OTP and receive tokens |
| POST | `/api/v1/m2/profile/login/refresh-token` | Refresh authentication token |
| GET  | `/api/v1/m2/profile/account` | Get ABHA profile details |
| GET  | `/api/v1/m2/profile/account/abha-card` | Download ABHA card (PDF/PNG) |
| GET  | `/api/v1/m2/profile/account/qr-code` | Get ABHA QR code |
| POST | `/api/v1/m2/profile/account/request-delete-otp` | Request account deletion OTP |
| POST | `/api/v1/m2/profile/account/delete` | Confirm account deletion |

## M3 - PHR Address, Consent & Health Records APIs

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET  | `/api/v1/m3/phr-address` | Get all PHR addresses |
| POST | `/api/v1/m3/phr-address` | Create new PHR address |
| GET  | `/api/v1/m3/linked-records` | Get linked health records |
| POST | `/api/v1/m3/consent/request` | Initiate consent request |
| POST | `/api/v1/m3/consent/fetch` | Fetch consent artefact details |
| POST | `/api/v1/m3/health-information/request` | Request health information transfer |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- ABDM Sandbox credentials (Client ID, Client Secret) from [sandbox.abdm.gov.in](https://sandbox.abdm.gov.in)

## Configuration

Update `appsettings.json` or use environment variables:

```json
{
  "AbdmSettings": {
    "BaseUrl": "https://dev.abdm.gov.in",
    "AbhaBaseUrl": "https://abhasbx.abdm.gov.in",
    "GatewayBaseUrl": "https://dev.abdm.gov.in/gateway",
    "ClientId": "YOUR_CLIENT_ID",
    "ClientSecret": "YOUR_CLIENT_SECRET",
    "HipId": "YOUR_HIP_ID"
  }
}
```

**Production URLs:**
- Base: `https://abdm.gov.in`
- ABHA: `https://abha.abdm.gov.in`
- Gateway: `https://abdm.gov.in/gateway`

## Running the Service

```bash
# Clone and navigate
cd AbhaMicroservice

# Set your ABDM credentials
export AbdmSettings__ClientId="your-client-id"
export AbdmSettings__ClientSecret="your-client-secret"

# Run
dotnet run --project AbhaMicroservice.API

# Access Swagger UI
open http://localhost:5000
```

## Docker

```bash
# Build image
docker build -f AbhaMicroservice.API/Dockerfile -t abha-microservice .

# Run container
docker run -p 8080:8080 \
  -e AbdmSettings__ClientId="your-client-id" \
  -e AbdmSettings__ClientSecret="your-client-secret" \
  abha-microservice
```

## Authentication Flow

### M1 Enrollment Flow
```
1. POST /api/v1/m1/enrollment/request/otp  (get txnId)
2. POST /api/v1/m1/enrollment/enrol/byAadhaar or /byMobile  (get ABHA details)
3. GET  /api/v1/m1/enrollment/enrol/suggestion?txnId=...  (get address suggestions)
4. POST /api/v1/m1/enrollment/enrol/abha-address  (choose address)
```

### M2 Login Flow
```
1. POST /api/v1/m2/profile/login/request/otp  (get txnId)
2. POST /api/v1/m2/profile/login/verify/otp  (get Bearer token)
3. Use Bearer token in Authorization header for all subsequent calls
```

### M3 Consent Flow
```
1. POST /api/v1/m3/consent/request  (initiate consent)
2. Patient approves via ABHA app (callback handled by gateway)
3. POST /api/v1/m3/consent/fetch  (get consent artefact)
4. POST /api/v1/m3/health-information/request  (request data transfer)
```

## Security Notes

- Sensitive data (OTPs, Aadhaar numbers) must be **RSA encrypted** using ABDM's public certificate before transmission. Use the `ICryptoService.EncryptWithPublicKey()` method.
- Never store `ClientSecret` in source code. Use environment variables or a secrets manager.
- Gateway tokens are automatically managed and cached by `AbdmAuthClient`.
- User bearer tokens (from M2 login) must be passed in the `Authorization: Bearer <token>` header.

## References

- [ABDM Sandbox Documentation](https://sandbox.abdm.gov.in/docs/healthid)
- [ABHA V3 API Guide](https://sandboxcms.abdm.gov.in/uploads/ABDM_ABHA_V3_AP_Is_SOP_V1_1_5_07591bc7f1.pdf)
- [ABDM Integration Guide](https://nirmitee.io/blog/step-by-step-guide-for-abdm-integration/)

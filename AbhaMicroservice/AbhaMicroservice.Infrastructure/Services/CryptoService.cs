using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;

namespace AbhaMicroservice.Infrastructure.Services;

public interface ICryptoService
{
    /// <summary>
    /// Encrypts a plain text value using RSA with the ABDM public certificate.
    /// Required for encrypting OTPs, Aadhaar numbers, and other sensitive data.
    /// </summary>
    string EncryptWithPublicKey(string plainText, string publicKeyPem);

    /// <summary>
    /// Generates a random nonce for use in health data key exchange.
    /// </summary>
    string GenerateNonce();
}

public class CryptoService : ICryptoService
{
    private readonly ILogger<CryptoService> _logger;

    public CryptoService(ILogger<CryptoService> logger)
    {
        _logger = logger;
    }

    public string EncryptWithPublicKey(string plainText, string publicKeyPem)
    {
        _logger.LogDebug("Encrypting data with ABDM public certificate");

        using var rsa = RSA.Create();
        rsa.ImportFromPem(publicKeyPem);

        var dataBytes = Encoding.UTF8.GetBytes(plainText);
        var encryptedBytes = rsa.Encrypt(dataBytes, RSAEncryptionPadding.Pkcs1);
        return Convert.ToBase64String(encryptedBytes);
    }

    public string GenerateNonce()
    {
        var nonce = new byte[32];
        RandomNumberGenerator.Fill(nonce);
        return Convert.ToBase64String(nonce);
    }
}

namespace Mtls.Auth.Api.Authentication;

public class MtlsCertificateProvider : IMtlsCertificateProvider
{
    private readonly X509Certificate2 _certificate;

    public MtlsCertificateProvider(
        SecretClient secretClient,
        ILogger<MtlsCertificateProvider> logger,
        IConfiguration configuration)
    {
        var vaultUri = configuration["KeyVault:VaultUri"];
        var certificateName = configuration["KeyVault:ClientCertificateName"];

        if (!string.IsNullOrEmpty(vaultUri)
            && !string.IsNullOrEmpty(certificateName))
        {
            var secret = secretClient.GetSecret(certificateName);
            var certBytes = string.IsNullOrWhiteSpace(secret?.Value?.Value)
                            ? null
                            : Convert.FromBase64String(secret.Value.Value);

            if (certBytes == null)
            {
                logger.LogWarning("Certificate {CertificateName} not found in Key Vault {KeyVaultUri}.", certificateName, vaultUri);
                return;
            }

            _certificate = new X509Certificate2(certBytes);
            logger.LogInformation("Client certificate {CertificateName} retrieved from Key Vault {KeyVaultUri}.", certificateName, vaultUri);
        }
    }

    public X509Certificate2 GetCertificate() => _certificate;
}
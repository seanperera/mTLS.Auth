namespace Mtls.Auth.Api.Authentication;

public interface IMtlsCertificateProvider
{
    X509Certificate2 GetCertificate();
}
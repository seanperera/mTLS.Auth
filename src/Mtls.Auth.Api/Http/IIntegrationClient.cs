namespace Mtls.Auth.Api.Http;

public interface IIntegrationClient
{
    Task<bool> GetHealth(CancellationToken cancellationToken);
}


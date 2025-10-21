using Microsoft.Extensions.Options;
using Mtls.Auth.Api.Settings;

namespace Mtls.Auth.Api.Http;

public class IntegrationClient(
    HttpClient httpClient,
    IOptions<IntegrationSettings> options) : IIntegrationClient
{    
    public async Task<bool> GetHealth(CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync(options.Value.Endpoints.HealthEndpoint, cancellationToken);

        return response.IsSuccessStatusCode;
    }
}

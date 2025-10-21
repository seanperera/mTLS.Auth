using Azure.Core;
using Azure.Identity;
using Microsoft.Extensions.Options;
using Mtls.Auth.Api.Settings;
using System.Net.Http.Headers;

namespace Mtls.Auth.Api.Authentication;

public class OAuthTokenProvider(IOptions<IntegrationSettings> options) : IOAuthTokenProvider
{        
    private const string AuthScheme = "Bearer";
    private readonly string tenantId = options.Value.Credentials.TenantId;
    private readonly string scope = options.Value.Credentials.Scope;
    private readonly string clientId = options.Value.Credentials.ClientId;
    private readonly string clientSecret = options.Value.Credentials.ClientSecret;


    public async Task<AuthenticationHeaderValue> AuthenticationHeader(CancellationToken cancellationToken = default)
    {     
        var azureCredentials = TokenCredentials((clientId, clientSecret), tenantId);

        var tokenResponse = await azureCredentials.GetTokenAsync(new TokenRequestContext([scope], tenantId), cancellationToken);

        return new AuthenticationHeaderValue(AuthScheme, tokenResponse.Token);
    }

    private static TokenCredential TokenCredentials((string? clientId, string? clientSecret) credential, string tenantId) =>
        credential switch
        {
            ({ } i, { } s) => new ClientSecretCredential(tenantId, i, s),
            _ => new DefaultAzureCredential()
        };
}
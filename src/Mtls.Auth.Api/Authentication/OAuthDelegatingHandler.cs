using Microsoft.Extensions.Options;
using Mtls.Auth.Api.Settings;

namespace Mtls.Auth.Api.Authentication;

public class OAuthDelegatingHandler(IOAuthTokenProvider oAuthTokenProvider) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {        
        request.Headers.Authorization = await oAuthTokenProvider.AuthenticationHeader(cancellationToken);
        return await base.SendAsync(request, cancellationToken);
    }
}


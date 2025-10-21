using System.Net.Http.Headers;

namespace Mtls.Auth.Api.Authentication;

public interface IOAuthTokenProvider
{
    Task<AuthenticationHeaderValue> AuthenticationHeader(CancellationToken cancellationToken = default);
}

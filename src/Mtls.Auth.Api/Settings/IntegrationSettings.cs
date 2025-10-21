namespace Mtls.Auth.Api.Settings;

public record IntegrationSettings
{
    public string ServiceUrl { get; init; } = string.Empty;
    public EndpointsSettings Endpoints { get; init; } = new();
    public CredentialsSettings Credentials { get; init; } = new();
    public bool MtlsEnabled { get; init; }

    public record EndpointsSettings
    {
        public string HealthEndpoint { get; init; } = string.Empty;
    }

    public record CredentialsSettings
    {
        public string ServicrUrl { get; init; } = string.Empty;
        public string Scope { get; init; } = string.Empty;
        public string TenantId { get; init; } = string.Empty;
        public string ApiSubscriptionKey { get; init; } = string.Empty;
        public string ClientId { get; init; } = string.Empty;
        public string ClientSecret { get; init; } = string.Empty;
    }
}
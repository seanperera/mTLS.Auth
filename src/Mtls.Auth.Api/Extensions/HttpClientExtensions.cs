namespace Mtls.Auth.Api.Extentions;

public static class HttpClientExtensions
{
    public static IHttpClientBuilder AddMtlsHttpClient<TClient, TImplementation>(
        this IServiceCollection services,
        string mtlsEnabledSetting)
        where TClient : class
        where TImplementation : class, TClient
    {
        return services.AddHttpClient<TClient, TImplementation>()
            .ConfigurePrimaryHttpMessageHandler(sp =>
            {
                var handler = new HttpClientHandler();
                var logger = sp.GetRequiredService<ILogger<TImplementation>>();  // Get logger from DI

                var config = sp.GetRequiredService<IConfiguration>();
                var mtlsEnabled = config.GetValue<bool>(mtlsEnabledSetting);

                if (!mtlsEnabled)
                    return handler; // Return the handler without client certificate if mTLS is not enabled     

                var certProvider = sp.GetRequiredService<IMtlsCertificateProvider>();
                var cert = certProvider.GetCertificate();
                if (cert != null)
                {
                    handler.ClientCertificates.Add(cert);
                    logger.LogInformation("Client certificate added to the request handler.");
                }
                return handler;
            });
    }
}
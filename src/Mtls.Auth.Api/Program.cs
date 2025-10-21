using Azure.Identity;
using Microsoft.Extensions.Options;
using Mtls.Auth.Api.Http;
using Mtls.Auth.Api.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

builder.Services.AddAzureClients(clientBuilder =>
{
    var vaultUri = builder.Configuration["KeyVault:VaultUri"] ??
                    throw new InvalidOperationException("KeyVault:VaultUri configuration is missing.");
    clientBuilder.AddSecretClient(new Uri(vaultUri));

    // Read App Registration credentials from configuration
    var clientId = builder.Configuration["KeyVault:Credentials:ClientId"] ??
                    throw new InvalidOperationException("KeyVault:Credentials:ClientId configuration is missing.");
    var clientSecret = builder.Configuration["KeyVault:Credentials:ClientSecret"] ??
                    throw new InvalidOperationException("KeyVault:Credentials:ClientSecret configuration is missing.");
    var tenantId = builder.Configuration["KeyVault:Credentials:TenantId"] ??
                    throw new InvalidOperationException("KeyVault:Credentials:TenantId configuration is missing.");

    var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);
    clientBuilder.UseCredential(credential);
});

builder.Services.Configure<IntegrationSettings>(builder.Configuration.GetSection("IntegrationSettings"));

builder.Services.AddTransient<IOAuthTokenProvider, OAuthTokenProvider>();
builder.Services.AddTransient<OAuthDelegatingHandler>();
builder.Services.AddSingleton<IMtlsCertificateProvider, MtlsCertificateProvider>();

builder.Services.AddMtlsHttpClient<IIntegrationClient, IntegrationClient>("IntegrationSettings:MtlsEnabled")
    .ConfigureHttpClient((sp, client) =>
    {
        var settings = sp.GetRequiredService<IOptions<IntegrationSettings>>().Value;
        client.BaseAddress = new Uri(settings.ServiceUrl);

        // Set APIM key header if present
        if (!string.IsNullOrEmpty(settings.Credentials.ApiSubscriptionKey))
        {
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", settings.Credentials.ApiSubscriptionKey);
        }
    })
    .AddHttpMessageHandler<OAuthDelegatingHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mtls Auth API");
});

//app.UseCors();

var products = app.MapGroup("/health");
products.MapHealthApi();

app.Run();

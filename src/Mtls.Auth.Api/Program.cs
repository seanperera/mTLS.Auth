using Azure.Core;
using Azure.Identity;
using Microsoft.Extensions.Options;
using Mtls.Auth.Api.Http;
using Mtls.Auth.Api.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

builder.Services.Configure<IntegrationSettings>(builder.Configuration.GetSection("IntegrationSettings"));

string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

builder.Services.AddAzureClients(clientBuilder =>
{
    var vaultUri = builder.Configuration["KeyVault:VaultUri"] ??
                    throw new InvalidOperationException("KeyVault:VaultUri configuration is missing.");
    clientBuilder.AddSecretClient(new Uri(vaultUri));
    
    TokenCredential credential = environment == "Development" ? new VisualStudioCredential() : new DefaultAzureCredential();
    clientBuilder.UseCredential(credential);
});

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

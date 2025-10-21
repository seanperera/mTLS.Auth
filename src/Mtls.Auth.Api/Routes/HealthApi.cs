using Mtls.Auth.Api.Http;

namespace Mtls.Auth.Api.Routes;

public static class HealthApi
{
    public static RouteGroupBuilder MapHealthApi(this RouteGroupBuilder group)
    {
        group.MapGet("/", GetHealth).WithName("GetHealth");
        return group;
    }

    public static async ValueTask<Ok<bool>> GetHealth(IIntegrationClient integrationClient, CancellationToken cancellationToken)
    {
        var health = await integrationClient.GetHealth(cancellationToken);
        return TypedResults.Ok(health);        
    }
}

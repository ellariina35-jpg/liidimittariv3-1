using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace liidimittari.Services;

public static class EasyAuthenticationExtensions
{
    public static IServiceCollection AddEasyAuthentication(this IServiceCollection services)
    {
        services.AddTransient<IStartupFilter, EasyAuthenticationStartupFilter>();
        return services;
    }

    private sealed class EasyAuthenticationStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            return app =>
            {
                if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID")))
                {
                    var configuredTenantId = Environment.GetEnvironmentVariable("ENTRA_TENANT_ID");
                    if (!Guid.TryParse(configuredTenantId, out var expectedTenantId))
                    {
                        throw new InvalidOperationException(
                            "ENTRA_TENANT_ID must be configured as a valid tenant ID in Azure App Service.");
                    }

                    app.Use(async (context, nextMiddleware) =>
                    {
                        var name = context.Request.Headers["X-MS-CLIENT-PRINCIPAL-NAME"].FirstOrDefault();
                        var principal = context.Request.Headers["X-MS-CLIENT-PRINCIPAL"].FirstOrDefault();
                        if (string.IsNullOrWhiteSpace(name)
                            || string.IsNullOrWhiteSpace(principal)
                            || !HasExpectedTenant(principal, expectedTenantId))
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            return;
                        }

                        context.User = new ClaimsPrincipal(new ClaimsIdentity(
                            [new Claim(ClaimTypes.Name, name)], "EasyAuth"));

                        await nextMiddleware(context);
                    });
                }

                next(app);
            };
        }
    }

    private static bool HasExpectedTenant(string encodedPrincipal, Guid expectedTenantId)
    {
        try
        {
            using var principal = JsonDocument.Parse(Convert.FromBase64String(encodedPrincipal));
            if (principal.RootElement.ValueKind != JsonValueKind.Object
                || !principal.RootElement.TryGetProperty("claims", out var claims)
                || claims.ValueKind != JsonValueKind.Array)
            {
                return false;
            }

            var tenantClaims = claims.EnumerateArray()
                .Where(claim => claim.ValueKind == JsonValueKind.Object
                    && claim.TryGetProperty("typ", out var type)
                    && type.ValueKind == JsonValueKind.String
                    && (type.GetString() == "tid"
                        || type.GetString() == "http://schemas.microsoft.com/identity/claims/tenantid"))
                .ToArray();

            return tenantClaims.Length > 0
                && tenantClaims.All(claim => claim.TryGetProperty("val", out var value)
                    && value.ValueKind == JsonValueKind.String
                    && Guid.TryParse(value.GetString(), out var tenantId)
                    && tenantId == expectedTenantId);
        }
        catch (FormatException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}

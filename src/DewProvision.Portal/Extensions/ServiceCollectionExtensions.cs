using DewProvision.Portal.Data;
using DewProvision.Portal.Services;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;

namespace DewProvision.Portal.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPortalServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApp(configuration.GetSection("AzureAd"))
            .EnableTokenAcquisitionToCallDownstreamApi()
            .AddMicrosoftGraph(configuration.GetSection("Graph"))
            .AddInMemoryTokenCaches();

        services.AddScoped<IGraphUserService, GraphUserService>();
        services.AddScoped<IGraphGroupService, GraphGroupService>();
services.AddScoped<IGraphLicenseService, GraphLicenseService>();
        services.AddScoped<IGraphDeviceService, GraphDeviceService>();

        services.AddSingleton<OrganizationStore>();

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        services.AddControllersWithViews();

        return services;
    }
}



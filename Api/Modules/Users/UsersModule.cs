using Microsoft.AspNetCore.Identity;
using OpenIddict.Server.AspNetCore;
using Streamline.Api.Modules.Users.Data;
using Streamline.Api.Modules.Users.Endpoints;
using Streamline.Api.Modules.Users.Models;

namespace Streamline.Api.Modules.Users;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services)
    {
        services.AddDataProtection();

        services.AddIdentityCore<AppUser>(opts =>
            {
                opts.Password.RequireDigit = true;
                opts.Password.RequiredLength = 12;
                opts.Password.RequireUppercase = true;
                opts.Password.RequireNonAlphanumeric = false;
                opts.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders()
            .AddSignInManager();

        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddCookie(IdentityConstants.ApplicationScheme, opts =>
            {
                opts.LoginPath = "/Account/Login";
            })
            .AddCookie(IdentityConstants.ExternalScheme)
            .AddCookie(IdentityConstants.TwoFactorUserIdScheme);

        services.AddRazorPages();

        services.AddOpenIddict()
            .AddCore(opts =>
            {
                opts.UseEntityFrameworkCore()
                    .UseDbContext<AppDbContext>()
                    .ReplaceDefaultEntities<Guid>();
            })

            .AddServer(opts =>
            {
                // token endpoints, this is what our mobile/desktop clients will hit
                opts.SetTokenEndpointUris("/connect/token")
                    .SetAuthorizationEndpointUris("/connect/authorize")
                    .SetUserInfoEndpointUris("/connect/userinfo")
                    .SetEndSessionEndpointUris("/connect/logout");

                // flows we support:
                // - authorization code + pkce for native clients (ios, android, windows, linux)
                // - refresh token so users don't re-login every 15 minutes like animals
                opts.AllowAuthorizationCodeFlow()
                    .AllowRefreshTokenFlow();

                // pkce is not optional. if you disable this I will find you
                opts.RequireProofKeyForCodeExchange();

                // dev crypto
                // TODO: Swap this for real certs
                opts.AddDevelopmentEncryptionCertificate()
                    .AddDevelopmentSigningCertificate();

                opts.UseAspNetCore()
                    .EnableTokenEndpointPassthrough()
                    .EnableAuthorizationEndpointPassthrough()
                    .EnableEndSessionEndpointPassthrough()
                    .EnableUserInfoEndpointPassthrough();

            })

            // validation - how the API verifies incoming tokens on protected endpoints
            .AddValidation(opts =>
            {
                // tokens are issued and validated by us, not some external idp
                opts.UseLocalServer();
                opts.UseAspNetCore();
            });

        services.AddHostedService<OpenIddictClientSeeder>();

        return services;
    }

    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        RegisterEndpoint.Map(app);
        AuthorizeEndpoint.Map(app);

        app.MapMethods("/connect/logout", [HttpMethods.Get, HttpMethods.Post], () =>
            Results.SignOut(authenticationSchemes: [OpenIddictServerAspNetCoreDefaults.AuthenticationScheme]));

        return app;
    }
}
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using Streamline.Api.Modules.Users.Models;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Streamline.Api.Modules.Users.Endpoints;

public static class AuthorizeEndpoint
{
    public static IEndpointRouteBuilder Map(IEndpointRouteBuilder app)
    {
        app.MapMethods("/connect/authorize", [HttpMethods.Get, HttpMethods.Post], HandleAsync);
        return app;
    }

    private static async Task<IResult> HandleAsync(
        HttpContext context,
        SignInManager<AppUser> signInManager)
    {
        // Check if the user is already logged in via the Identity cookie
        var cookieResult = await context.AuthenticateAsync(IdentityConstants.ApplicationScheme);

        if (!cookieResult.Succeeded)
        {
            // Not logged in — redirect to the login page, preserving the full authorize request
            var parameters = (context.Request.HasFormContentType
                    ? context.Request.Form.AsEnumerable()
                    : context.Request.Query.AsEnumerable())
                .Select(kvp => KeyValuePair.Create(kvp.Key, (string?)kvp.Value.ToString()));

            return Results.Challenge(
                authenticationSchemes: [IdentityConstants.ApplicationScheme],
                properties: new AuthenticationProperties
                {
                    RedirectUri = context.Request.PathBase + context.Request.Path + QueryString.Create(parameters)
                });
        }

        var user = await signInManager.UserManager.GetUserAsync(cookieResult.Principal)
            ?? throw new InvalidOperationException("Authenticated user not found in database.");

        var request = context.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("OpenIddict server request not found.");

        // Build the claims principal from the authenticated user
        var principal = await signInManager.CreateUserPrincipalAsync(user);

        principal.SetScopes(request.GetScopes());

        foreach (var claim in principal.Claims)
        {
            claim.SetDestinations(claim.Type switch
            {
                Claims.Name or Claims.Email => [Destinations.AccessToken, Destinations.IdentityToken],
                _ => [Destinations.AccessToken]
            });
        }

        // Hand back to OpenIddict to issue the authorization code and redirect to the client
        return Results.SignIn(principal, authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }
}

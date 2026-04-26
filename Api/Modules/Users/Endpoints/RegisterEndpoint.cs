using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Streamline.Api.Modules.Users.Models;

namespace Streamline.Api.Modules.Users.Endpoints;

public static class RegisterEndpoint
{
    public sealed record Request(string Email, string Password, string DisplayName);
    public sealed record Response(Guid Id, string Email, string DisplayName);

    public static IEndpointRouteBuilder Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/users/register", HandleAsync)
            .AllowAnonymous();

        return app;
    }

    private static async Task<Results<Created<Response>, ValidationProblem>> HandleAsync(
        Request request,
        UserManager<AppUser> userManager)
    {
        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email,
            DisplayName = request.DisplayName,
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            return TypedResults.ValidationProblem(result.Errors.ToDictionary(
                e => e.Code,
                e => new[] { e.Description }));

        return TypedResults.Created($"/api/users/{user.Id}", new Response(user.Id, user.Email!, user.DisplayName));
    }
}

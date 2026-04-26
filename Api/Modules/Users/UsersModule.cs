using Microsoft.AspNetCore.Identity;
using Streamline.Api.Modules.Users.Data;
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
            .AddDefaultTokenProviders();

        return services;
    }

    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        return app;
    }
}
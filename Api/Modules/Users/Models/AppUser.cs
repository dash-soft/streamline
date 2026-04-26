using System;
using Microsoft.AspNetCore.Identity;

namespace Streamline.Api.Modules.Users.Models;

public sealed class AppUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public String? AvatarUrl { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public bool isCreator { get; set; } = false;
}
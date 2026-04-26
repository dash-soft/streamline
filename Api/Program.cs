using Microsoft.EntityFrameworkCore;
using Streamline.Api.Modules.Users;
using Streamline.Api.Modules.Users.Data;

var builder = WebApplication.CreateBuilder(args);

// ---- aspire: service discovery, otel, health checks --------
builder.AddServiceDefaults();

// ---- infrastructure ----------------------------------------
builder.AddNpgsqlDbContext<AppDbContext>("appdb");

// ---- modules -----------------------------------------------
builder.Services.AddUsersModule();

// ---- openapi -----------------------------------------------
builder.Services.AddOpenApi();

// ============================================================
var app = builder.Build();
// ============================================================

// ---- aspire: /health + /alive ------------------------------
app.MapDefaultEndpoints();

// ---- modules -----------------------------------------------
app.MapUsersEndpoints();

// ---- openapi (dev only, not your client's problem) ---------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// ---- dev: auto-migrate on startup --------------------------
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

// ---- https redirect (azure handles this in prod) -----------
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.Run();
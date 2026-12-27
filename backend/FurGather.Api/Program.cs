using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FurGather.Api.Data;
using FurGather.Api.Models;
using FurGather.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddAuthentication();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapIdentityApi<ApplicationUser>();
app.MapGet("/api/secure", () => "You're signed in!").RequireAuthorization();

app.MapGroup("/api/auth").MapIdentityApi<ApplicationUser>();

app.MapPost("/api/auth/logout", async(SignInManager<ApplicationUser> signInManager) => {
        await signInManager.SignOutAsync();
        return Results.NoContent();
        }).RequireAuthorization();

app.MapGet("/api/auth/profile", async(UserManager<ApplicationUser> userManager, HttpContext httpContext) => {
        var user = await userManager.GetUserAsync(httpContext.User);
        if (user == null)
        {
            return Results.NotFound();
        }
        return Results.Ok(new { user.UserName, user.Email });
    }).RequireAuthorization();

app.MapPut("/api/auth/profile", async(UserManager<ApplicationUser> userManager, HttpContext httpContext, UpdateProfile model) => {
        var user = await userManager.GetUserAsync(httpContext.User);
        if (user == null)
        {
            return Results.NotFound();
        }

        user.DisplayName = model.DisplayName;
        user.Email = model.Email;
        user.ProfilePictureUrl = model.ProfilePictureUrl;
        user.City = model.City;
        user.State = model.State;
        user.Country = model.Country;
        user.Role = model.Role;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }

        return Results.NoContent();
    }).RequireAuthorization();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

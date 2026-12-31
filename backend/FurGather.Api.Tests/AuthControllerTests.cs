using System.Security.Claims;
using System.Text.Json;
using FurGather.Api.Controllers;
using FurGather.Core.Data;
using FurGather.Api.Dtos;
using FurGather.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using IdentityOptionsFactory = Microsoft.Extensions.Options.Options;

namespace FurGather.Api.Tests;

public class AuthControllerTests
{
    private static readonly UpdateProfile Update = new()
    {
        DisplayName = "Rusty",
        ProfilePictureUrl = "https://example.com/rusty.webp",
        City = "Chicago",
        State = "IL",
        Country = "US",
    };

    private readonly FakeUserManager _users = new();
    private readonly FakeSignInManager _signIn;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _signIn = new FakeSignInManager(_users);
        _controller = new AuthController(_users, _signIn)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
    }

    [Fact]
    public async Task Logout_signs_the_user_out()
    {
        Assert.IsType<NoContentResult>(await _controller.Logout());
        Assert.True(_signIn.SignedOut);
    }

    [Fact]
    public async Task GetProfile_returns_only_the_username_and_email()
    {
        _users.CurrentUser = new ApplicationUser
        {
            UserName = "fox", Email = "fox@example.com", PasswordHash = "secret",
        };

        var ok = Assert.IsType<OkObjectResult>(await _controller.GetProfile());

        Assert.Equal("""{"UserName":"fox","Email":"fox@example.com"}""", JsonSerializer.Serialize(ok.Value));
    }

    [Fact]
    public async Task GetProfile_returns_not_found_when_the_user_no_longer_exists()
    {
        Assert.IsType<NotFoundResult>(await _controller.GetProfile());
    }

    [Fact]
    public async Task UpdateProfile_saves_the_submitted_fields()
    {
        var user = _users.CurrentUser = new ApplicationUser();

        Assert.IsType<NoContentResult>(await _controller.UpdateProfile(Update));

        Assert.Same(user, _users.UpdatedUser);
        Assert.Equal("Rusty", user.DisplayName);
        Assert.Equal("https://example.com/rusty.webp", user.ProfilePictureUrl);
        Assert.Equal("Chicago", user.City);
        Assert.Equal("IL", user.State);
        Assert.Equal("US", user.Country);
    }

    // Guards against users promoting themselves to Admin
    [Theory]
    [InlineData("Role")]
    [InlineData("Email")]
    public void UpdateProfile_does_not_accept_protected_fields(string property)
    {
        Assert.Null(typeof(UpdateProfile).GetProperty(property));
    }

    [Fact]
    public async Task UpdateProfile_returns_not_found_when_the_user_no_longer_exists()
    {
        Assert.IsType<NotFoundResult>(await _controller.UpdateProfile(Update));
        Assert.Null(_users.UpdatedUser);
    }

    [Fact]
    public async Task UpdateProfile_returns_the_errors_when_saving_fails()
    {
        var error = new IdentityError { Code = "Oops", Description = "Could not save" };
        _users.CurrentUser = new ApplicationUser();
        _users.UpdateResult = IdentityResult.Failed(error);

        var badRequest = Assert.IsType<BadRequestObjectResult>(await _controller.UpdateProfile(Update));

        Assert.Equal([error], Assert.IsAssignableFrom<IEnumerable<IdentityError>>(badRequest.Value));
    }

    private sealed class FakeUserManager() : UserManager<ApplicationUser>(
        new UserStore<ApplicationUser>(new AppDbContext(new DbContextOptions<AppDbContext>())),
        IdentityOptionsFactory.Create(new IdentityOptions()), new PasswordHasher<ApplicationUser>(), [], [],
        new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), null!,
        NullLogger<UserManager<ApplicationUser>>.Instance)
    {
        public ApplicationUser? CurrentUser { get; set; }
        public ApplicationUser? UpdatedUser { get; private set; }
        public IdentityResult UpdateResult { get; set; } = IdentityResult.Success;

        public override Task<ApplicationUser?> GetUserAsync(ClaimsPrincipal principal) => Task.FromResult(CurrentUser);

        public override Task<IdentityResult> UpdateAsync(ApplicationUser user)
        {
            UpdatedUser = user;
            return Task.FromResult(UpdateResult);
        }
    }

    private sealed class FakeSignInManager(UserManager<ApplicationUser> users) : SignInManager<ApplicationUser>(
        users, new HttpContextAccessor(),
        new UserClaimsPrincipalFactory<ApplicationUser>(users, IdentityOptionsFactory.Create(new IdentityOptions())),
        IdentityOptionsFactory.Create(new IdentityOptions()), NullLogger<SignInManager<ApplicationUser>>.Instance, null!, null!)
    {
        public bool SignedOut { get; private set; }

        public override Task SignOutAsync()
        {
            SignedOut = true;
            return Task.CompletedTask;
        }
    }
}

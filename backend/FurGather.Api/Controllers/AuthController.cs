using System.Net.Http.Headers;
using FurGather.Api.Dtos;
using FurGather.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace FurGather.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/auth")]
public class AuthController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager
    ): ControllerBase{

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(){
        await signInManager.SignOutAsync();
        return NoContent();
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile(){
        var user = await userManager.GetUserAsync(User);
        return user is null ? NotFound() : Ok(new { user.UserName, user.Email, user.DisplayName, user.ProfilePictureUrl, user.City, user.State, user.Country });
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(UpdateProfile model){
        var user = await userManager.GetUserAsync(User);
        if( user is null ) return NotFound();

        user.DisplayName = model.DisplayName;
        user.ProfilePictureUrl = model.ProfilePictureUrl;
        user.City = model.City;
        user.Country = model.Country;
        user.State = model.State;

        var result = await userManager.UpdateAsync(user);
        return result.Succeeded ? NoContent() : BadRequest(result.Errors);
    }

    [HttpGet("/api/secure")]
    public IActionResult Secure() => Content("You're signed in!");
}
        


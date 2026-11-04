using Api.Common;
using Api.DTOs.Auth;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService, IConfiguration config) : ControllerBase
{
    private string WebUrl => (config["Web:BaseUrl"] ?? "").TrimEnd('/');

    [HttpGet("google/login")]
    [AllowAnonymous]
    public IActionResult GoogleLogin()
    {
        AuthenticationProperties properties = new()
        {
            RedirectUri = Url.Action(nameof(GoogleCallback))
        };
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("google/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleCallback()
    {
        AuthenticateResult external = await HttpContext.AuthenticateAsync(AuthSchemes.External);
        if (!external.Succeeded || external.Principal is null)
        {
            return Redirect($"{WebUrl}/login?error={AuthErrors.Google}");
        }

        GoogleLoginResult result = await authService.SignInWithGoogleAsync(external.Principal);
        await HttpContext.SignOutAsync(AuthSchemes.External);

        if (result.Principal is null)
        {
            return Redirect($"{WebUrl}/login?error={result.ErrorCode}");
        }

        await HttpContext.SignInAsync(AuthSchemes.Session, result.Principal);

        string destination = result.IsNewUser ? $"{WebUrl}/login?nuevo=1" : $"{WebUrl}/login";
        return Redirect(destination);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        CurrentUserDto? user = await authService.GetCurrentUserAsync(User);
        return user is null ? Unauthorized() : Ok(user);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AuthSchemes.Session);
        return NoContent();
    }

    [HttpPut("me/phone")]
    [Authorize]
    public async Task<IActionResult> UpdatePhone(UpdatePhoneDto request)
    {
        bool updated = await authService.UpdatePhoneAsync(User, request.PhoneNumber);
        return updated ? NoContent() : BadRequest(new { message = "No se pudo guardar el teléfono." });
    }
}

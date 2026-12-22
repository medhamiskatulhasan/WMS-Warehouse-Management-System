using AbcWmsApi.DTOs;
using AbcWmsApi.Guard;
using AbcWmsApi.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AbcWmsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        SessionAuthorizer.SignIn(HttpContext, user.Id, user.Email, RoleNames.ReceivingOfficer);

        return Ok(new AuthResponse
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            Message = "Registered and session started."
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Unauthorized(new { message = "Invalid credentials." });

        var isValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!isValid)
            return Unauthorized(new { message = "Invalid credentials." });

        SessionAuthorizer.SignIn(HttpContext, user.Id, user.Email, RoleNames.Admin);

        return Ok(new AuthResponse
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            Message = "Session started."
        });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        SessionAuthorizer.SignOut(HttpContext);
        return Ok(new { message = "Logged out." });
    }
}
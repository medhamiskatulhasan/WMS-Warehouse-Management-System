using Microsoft.AspNetCore.Mvc;

namespace AbcWmsApi.Controllers;

using AbcWmsApi.Guard;
[ApiController]
[Route("api/admin")]
public class AdminUsersController : ControllerBase
{
    public record CreateUserRequest(string FullName, string Email, string Password, string Role);
    public record UpdateUserRequest(string FullName, string Email, bool IsActive);
    public record AssignRoleRequest(string Role);

    [HttpGet("overview")]
    public IActionResult GetOverview()
    {
        var guard = AuthorizeAdmin();
        if (guard is not null) return guard;

        return Ok(new
        {
            totalUsers = 0,
            activeUsers = 0,
            systemRoles = RoleNames.All.Length,
            roles = RoleNames.All
        });
    }

    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        var guard = AuthorizeAdmin();
        if (guard is not null) return guard;

        return Ok(Array.Empty<object>());
    }

    [HttpGet("users/{id}")]
    public IActionResult GetUserById(string id)
    {
        var guard = AuthorizeAdmin();
        if (guard is not null) return guard;

        return Ok(new { id });
    }

    [HttpPost("users")]
    public IActionResult CreateUser([FromBody] CreateUserRequest request)
    {
        var guard = AuthorizeAdmin();
        if (guard is not null) return guard;

        if (!RoleNames.IsValid(request.Role))
            return BadRequest(new { message = "Invalid role. Use one of the 4 predefined roles." });

        return StatusCode(StatusCodes.Status201Created, new
        {
            request.FullName,
            request.Email,
            role = NormalizeRole(request.Role),
            isActive = true
        });
    }

    [HttpPut("users/{id}")]
    public IActionResult UpdateUser(string id, [FromBody] UpdateUserRequest request)
    {
        var guard = AuthorizeAdmin();
        if (guard is not null) return guard;

        return Ok(new { id, request.FullName, request.Email, request.IsActive });
    }

    [HttpPut("users/{id}/role")]
    public IActionResult AssignRole(string id, [FromBody] AssignRoleRequest request)
    {
        var guard = AuthorizeAdmin();
        if (guard is not null) return guard;

        if (!RoleNames.IsValid(request.Role))
            return BadRequest(new { message = "Invalid role. Use one of the 4 predefined roles." });

        return Ok(new { id, role = NormalizeRole(request.Role) });
    }

    [HttpPost("users/{id}/deactivate")]
    public IActionResult DeactivateUser(string id)
    {
        var guard = AuthorizeAdmin();
        if (guard is not null) return guard;

        return Ok(new { id, isActive = false, message = "User deactivated." });
    }

    private IActionResult? AuthorizeAdmin()
    {
        if (!SessionAuthorizer.IsAuthenticated(HttpContext))
            return Unauthorized(new { message = "Session required." });

        if (!SessionAuthorizer.IsInRole(HttpContext, RoleNames.Admin))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Admin role required." });

        return null;
    }

    private static string NormalizeRole(string role) =>
        RoleNames.All.First(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));
}
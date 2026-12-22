using Microsoft.AspNetCore.Http;

namespace AbcWmsApi.Guard;

public static class SessionAuthorizer
{
    public const string UserIdKey = "Auth.UserId";
    public const string EmailKey = "Auth.Email";
    public const string RoleKey = "Auth.Role";

    public static void SignIn(HttpContext context, string userId, string email, string role)
    {
        context.Session.SetString(UserIdKey, userId);
        context.Session.SetString(EmailKey, email);
        context.Session.SetString(RoleKey, role);
    }

    public static void SignOut(HttpContext context)
    {
        context.Session.Clear();
    }

    public static bool IsAuthenticated(HttpContext context) =>
        !string.IsNullOrWhiteSpace(context.Session.GetString(UserIdKey));

    public static string? GetUserId(HttpContext context) =>
        context.Session.GetString(UserIdKey);

    public static string? GetRole(HttpContext context) =>
        context.Session.GetString(RoleKey);

    public static bool IsInRole(HttpContext context, params string[] allowedRoles)
    {
        if (!IsAuthenticated(context))
            return false;

        var role = GetRole(context);
        if (string.IsNullOrWhiteSpace(role))
            return false;

        return allowedRoles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));
    }
}
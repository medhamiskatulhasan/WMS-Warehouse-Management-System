namespace AbcWmsApi;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string WarehouseManager = "WarehouseManager";
    public const string ReceivingOfficer = "ReceivingOfficer";
    public const string DispatchOfficer = "DispatchOfficer";

    public static readonly string[] All =
    [
        Admin,
        WarehouseManager,
        ReceivingOfficer,
        DispatchOfficer
    ];

    public static bool IsValid(string? role) =>
        !string.IsNullOrWhiteSpace(role) &&
        All.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));
}
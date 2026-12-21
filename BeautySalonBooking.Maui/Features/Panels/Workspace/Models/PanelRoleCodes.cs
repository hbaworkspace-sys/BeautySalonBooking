namespace BeautySalonBooking.Maui.Features.Panels.Models;

public static class PanelRoleCodes
{
    public const string Customer = "Customer";

    public const string OrganizationManager = "OrganizationManager";

    public const string ServiceProvider = "ServiceProvider";

    public const string Receptionist = "Receptionist";

    public static bool IsCustomer(string? roleCode)
    {
        return string.Equals(
            roleCode,
            Customer,
            StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsWorkspaceSupported(string? roleCode)
    {
        return string.Equals(
                   roleCode,
                   OrganizationManager,
                   StringComparison.OrdinalIgnoreCase)
               ||
               string.Equals(
                   roleCode,
                   ServiceProvider,
                   StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsOrganizationManager(string? roleCode)
    {
        return string.Equals(
            roleCode,
            OrganizationManager,
            StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsServiceProvider(string? roleCode)
    {
        return string.Equals(
            roleCode,
            ServiceProvider,
            StringComparison.OrdinalIgnoreCase);
    }
}
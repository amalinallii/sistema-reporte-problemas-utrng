namespace Api.Data;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Technician = "Technician";
    public const string Reporter = "Reporter";

    public static readonly string[] All = { Admin, Technician, Reporter };
}

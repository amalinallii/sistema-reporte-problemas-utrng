namespace MyApp.Models.Auth;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Technician = "Technician";
    public const string Reporter = "Reporter";

    public static string HomeFor(string role)
    {
        return role switch
        {
            Admin => "admin",
            Technician => "tecnico",
            Reporter => "reportar",
            _ => ""
        };
    }
}

namespace MyApp.Models.Auth;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Maintainer = "Maintainer";
    public const string User = "User";

    public static string HomeFor(string role)
    {
        return role switch
        {
            Admin => "admin",
            Maintainer => "mantenimiento",
            User => "reportar",
            _ => ""
        };
    }
}

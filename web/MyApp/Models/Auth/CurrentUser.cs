namespace MyApp.Models.Auth;

public record CurrentUser(string Name, string Email, string Role, string? PhoneNumber, DateTime CreatedAt);

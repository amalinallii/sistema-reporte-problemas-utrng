namespace Api.DTOs.Auth;

public record CurrentUserDto(string Name, string Email, string Role, string? PhoneNumber, DateTime CreatedAt);

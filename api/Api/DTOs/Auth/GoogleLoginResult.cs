using System.Security.Claims;

namespace Api.DTOs.Auth;

public record GoogleLoginResult(ClaimsPrincipal? Principal, string? ErrorCode, bool IsNewUser = false);

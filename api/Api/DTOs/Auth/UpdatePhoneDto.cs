using System.ComponentModel.DataAnnotations;

namespace Api.DTOs.Auth;

public class UpdatePhoneDto
{
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Escribe un número de teléfono válido.")]
    public string? PhoneNumber { get; set; }
}

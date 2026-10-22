namespace MyApp.Models;

/// <summary>
/// Espejo de <c>Domain.Enums.AreaTypeEnum</c>. Los valores numéricos deben
/// coincidir con los del dominio, porque viajan como enteros en el JSON.
/// </summary>
public enum AreaType
{
    Edificio = 1,
    Cancha = 2,
    Taller = 3,
    Biblioteca = 4,
    Auditorio = 5,
    Cafeteria = 6,
    Estacionamiento = 7,
    AreaComun = 8
}

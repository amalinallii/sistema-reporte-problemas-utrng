using Domain.Entities;
using Domain.Enums;

namespace Api.Data;

public static class DomainSeedData
{
    private static readonly DateTime SeedDate = new(2026, 10, 17, 0, 0, 0, DateTimeKind.Utc);

    private static Guid SeedId(int group, int number) => new($"{group}0000000-0000-0000-0000-{number:D12}");

    private static readonly Guid Electricidad = SeedId(1, 1);
    private static readonly Guid Plomeria = SeedId(1, 2);
    private static readonly Guid AireAcondicionado = SeedId(1, 3);
    private static readonly Guid Herreria = SeedId(1, 4);
    private static readonly Guid Jardineria = SeedId(1, 5);
    private static readonly Guid Limpieza = SeedId(1, 6);
    private static readonly Guid Computo = SeedId(1, 7);

    public static Specialty[] Specialties { get; } =
    [
        CreateSpecialty(Electricidad, "Electricidad", "Instalaciones eléctricas, luminarias y contactos."),
        CreateSpecialty(Plomeria, "Plomería", "Fugas, sanitarios, tuberías y suministro de agua."),
        CreateSpecialty(AireAcondicionado, "Aire acondicionado", "Equipos de climatización y ventilación."),
        CreateSpecialty(Herreria, "Herrería", "Puertas y cerraduras."),
        CreateSpecialty(Jardineria, "Jardinería", "Áreas verdes, poda y árboles."),
        CreateSpecialty(Limpieza, "Limpieza", "Limpieza general y manejo de residuos."),
        CreateSpecialty(Computo, "Cómputo y redes", "Equipos de cómputo, red e internet, proyectores."),
    ];

    public static ProblemType[] ProblemTypes { get; } =
    [
        CreateProblemType(1, Electricidad, "Falla de luminaria", PriorityEnum.Normal),
        CreateProblemType(2, Electricidad, "Contacto o apagador dañado", PriorityEnum.Medium),
        CreateProblemType(3, Electricidad, "Corto circuito o falta de energía", PriorityEnum.Urgent),

        CreateProblemType(4, Plomeria, "Fuga de agua", PriorityEnum.Urgent),
        CreateProblemType(5, Plomeria, "Sanitario o lavabo tapado", PriorityEnum.Medium),
        CreateProblemType(6, Plomeria, "Llave o regadera dañada", PriorityEnum.Normal),

        CreateProblemType(7, AireAcondicionado, "Equipo no enfría", PriorityEnum.Medium),
        CreateProblemType(8, AireAcondicionado, "Equipo con ruido o goteo", PriorityEnum.Normal),

        CreateProblemType(9, Herreria, "Puerta dañada", PriorityEnum.Medium),
        CreateProblemType(10, Herreria, "Cerradura dañada", PriorityEnum.Medium),

        CreateProblemType(11, Jardineria, "Poda de árboles o pasto", PriorityEnum.Normal),
        CreateProblemType(12, Jardineria, "Rama o árbol caído", PriorityEnum.Urgent),

        CreateProblemType(13, Limpieza, "Derrame o suciedad", PriorityEnum.Medium),
        CreateProblemType(14, Limpieza, "Basura acumulada", PriorityEnum.Normal),

        CreateProblemType(15, Computo, "Sin internet o red", PriorityEnum.Medium),
        CreateProblemType(16, Computo, "Equipo de cómputo dañado", PriorityEnum.Normal),
        CreateProblemType(17, Computo, "Proyector o pantalla no funciona", PriorityEnum.Medium),
    ];

    public static Location[] Locations { get; } =
    [
        CreateLocation(1, AreaTypeEnum.Edificio, "Edificio A"),
        CreateLocation(2, AreaTypeEnum.Edificio, "Edificio B"),
        CreateLocation(3, AreaTypeEnum.Edificio, "Edificio C"),
        CreateLocation(4, AreaTypeEnum.Edificio, "Edificio J"),
        CreateLocation(5, AreaTypeEnum.Cancha, "Canchas deportivas"),
        CreateLocation(6, AreaTypeEnum.Taller, "Talleres pesados"),
        CreateLocation(7, AreaTypeEnum.Biblioteca, "Biblioteca"),
        CreateLocation(8, AreaTypeEnum.Auditorio, "Auditorio"),
        CreateLocation(9, AreaTypeEnum.Cafeteria, "Cafetería"),
        CreateLocation(10, AreaTypeEnum.Estacionamiento, "Estacionamiento"),
        CreateLocation(11, AreaTypeEnum.AreaComun, "Áreas comunes"),
    ];

    private static Specialty CreateSpecialty(Guid id, string name, string description) => new()
    {
        Id = id,
        Name = name,
        Description = description,
        Active = true
    };

    private static ProblemType CreateProblemType(int number, Guid specialtyId, string name, PriorityEnum defaultPriority) => new()
    {
        Id = SeedId(2, number),
        Name = name,
        SpecialtyId = specialtyId,
        DefaultPriority = defaultPriority,
        Active = true
    };

    private static Location CreateLocation(int number, AreaTypeEnum areaType, string description) => new()
    {
        Id = SeedId(3, number),
        AreaType = areaType,
        Description = description,
        CreatedAt = SeedDate
    };
}

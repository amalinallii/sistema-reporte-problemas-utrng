namespace MyApp.Models;

/// <summary>
/// Posición del navegador. <paramref name="Accuracy"/> es la METRIC en metros.
/// </summary>
public sealed record GeoPosition(double Latitude, double Longitude, double? Accuracy);

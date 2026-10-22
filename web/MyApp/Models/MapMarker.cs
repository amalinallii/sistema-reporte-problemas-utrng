namespace MyApp.Models;

/// <summary>Punto que se dibuja sobre el mapa.</summary>
public sealed record MapMarker(double Latitude, double Longitude, string? Title = null);

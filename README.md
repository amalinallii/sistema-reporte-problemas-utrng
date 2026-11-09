# Ejecutar proyecto

Base de datos (SQL Server en Docker):

```shell
docker compose up -d
```

Levanta SQL Server en `localhost:1433` (usuario `sa`, contraseña `SolucionRP_2024`). La cadena de conexión se toma de `api/Api/appsettings.Development.json`, que no se versiona: cópialo de `api/Api/appsettings.example.json` y ajusta los valores si hace falta.

Web (Blazor WASM PWA):

```shell
dotnet run --project web/MyApp/MyApp.csproj
```

API (web API):

```shell
dotnet run --project api/Api/Api.csproj
```
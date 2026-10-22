using System.Text;
using Api.Common.Errors;
using Api.Data;
using Api.Mappings;
using Api.Middleware;
using Api.Repositories.Contracts;
using Api.Repositories.Implementations;
using Api.Services.Contracts;
using Api.Services.Implementations;
using Api.Storage;
using Api.Storage.Contracts;
using Api.Storage.Implementations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

const string webCorsPolicy = "web";

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Unifica los errores de validacion de [ApiController] con el mismo contrato
// que usa ExceptionHandlingMiddleware: { statusCode, message, traceId, errors }.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? ErrorMessages.BadRequest
                        : error.ErrorMessage)
                    .ToArray(),
                StringComparer.OrdinalIgnoreCase);

        var message = errors.Values
            .SelectMany(values => values)
            .FirstOrDefault()
            ?? ErrorMessages.BadRequest;

        return new BadRequestObjectResult(new ErrorResponse
        {
            StatusCode = StatusCodes.Status400BadRequest,
            Message = message,
            TraceId = context.HttpContext.TraceIdentifier,
            Errors = errors
        });
    };
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SolucionRP")));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    options.Lockout.MaxFailedAccessAttempts = 5;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// JWT
var jwt = builder.Configuration.GetSection("Jwt");
var jwtKey = jwt["Key"]
    ?? throw new InvalidOperationException("Falta Jwt:Key en appsettings.json.");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddSingleton<LocationMapper>();
builder.Services.AddSingleton<MediaMapper>();
builder.Services.AddScoped<IProblemTypeRepository, ProblemTypeRepository>();
builder.Services.AddScoped<IProblemTypeService, ProblemTypeService>();
builder.Services.AddSingleton<ProblemTypeMapper>();

builder.Services.Configure<MediaStorageOptions>(
    builder.Configuration.GetSection(MediaStorageOptions.SectionName));
builder.Services.AddSingleton<IMediaStorage, LocalMediaStorage>();

builder.Services.AddCors(options =>
    options.AddPolicy(webCorsPolicy, policy => policy
        .WithOrigins(
            "http://localhost:5143",
            "https://localhost:7154")
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();

    await IdentitySeeder.SeedRolesAsync(scope.ServiceProvider);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

var mediaOptions = builder.Configuration
    .GetSection(MediaStorageOptions.SectionName)
    .Get<MediaStorageOptions>() ?? new MediaStorageOptions();
var mediaRoot = mediaOptions.ResolveRootPath(app.Environment.ContentRootPath);
Directory.CreateDirectory(mediaRoot);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(mediaRoot),
    RequestPath = mediaOptions.RequestPath
});

app.UseCors(webCorsPolicy);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

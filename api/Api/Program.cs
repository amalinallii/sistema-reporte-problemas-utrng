using System.Security.Claims;
using Api.Common;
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
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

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

// Autenticacion: sesion con cookie HttpOnly emitida por la API + acceso con Google.
var googleClientId = builder.Configuration["Authentication:Google:ClientId"]
    ?? throw new InvalidOperationException("Falta Authentication:Google:ClientId en appsettings.json.");
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]
    ?? throw new InvalidOperationException("Falta Authentication:Google:ClientSecret en appsettings.json.");
var webUrl = (builder.Configuration["Web:BaseUrl"]
    ?? throw new InvalidOperationException("Falta Web:BaseUrl en appsettings.json.")).TrimEnd('/');

// En desarrollo la web y la API corren sobre HTTP; en produccion la cookie
// solo debe viajar por HTTPS.
var cookieSecurePolicy = builder.Environment.IsDevelopment()
    ? CookieSecurePolicy.SameAsRequest
    : CookieSecurePolicy.Always;

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = AuthSchemes.Session;
        options.DefaultAuthenticateScheme = AuthSchemes.Session;
        options.DefaultChallengeScheme = AuthSchemes.Session;
        options.DefaultForbidScheme = AuthSchemes.Session;
        options.DefaultSignInScheme = AuthSchemes.Session;
    })
    .AddCookie(AuthSchemes.Session, options =>
    {
        options.Cookie.Name = "utrng.session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = cookieSecurePolicy;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };

        
        options.Events.OnValidatePrincipal = async context =>
        {
            var userId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userManager = context.HttpContext.RequestServices
                .GetRequiredService<UserManager<ApplicationUser>>();
            var user = userId is null ? null : await userManager.FindByIdAsync(userId);

            if (user is null || !user.Active)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(AuthSchemes.Session);
            }
        };
    })
    .AddCookie(AuthSchemes.External, options =>
    {
        options.Cookie.Name = "utrng.external";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = cookieSecurePolicy;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
    })
        .AddGoogle(options =>
        {
            options.SignInScheme = AuthSchemes.External;
            options.ClientId = googleClientId;
            options.ClientSecret = googleClientSecret;
            options.CallbackPath = "/signin-google";

     
            options.CorrelationCookie.SameSite = SameSiteMode.Lax;
            options.CorrelationCookie.SecurePolicy = cookieSecurePolicy;

            options.Events.OnRemoteFailure = context =>
            {
                ILogger logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("GoogleAuth");
                logger.LogWarning(context.Failure, "Fallo el acceso con Google.");

                context.Response.Redirect($"{webUrl}/login?error=google");
                context.HandleResponse();
                return Task.CompletedTask;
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

builder.Services.AddScoped<ISpecialtyRepository, SpecialtyRepository>();
builder.Services.AddScoped<ISpecialtyService, SpecialtyService>();
builder.Services.AddSingleton<SpecialtyMapper>();

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddSingleton<NotificationMapper>();

builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddSingleton<ReportMapper>();

builder.Services.AddScoped<IReportPhotoRepository, ReportPhotoRepository>();
builder.Services.AddScoped<IReportPhotoService, ReportPhotoService>();
builder.Services.AddSingleton<ReportPhotoMapper>();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.Configure<MediaStorageOptions>(
    builder.Configuration.GetSection(MediaStorageOptions.SectionName));
builder.Services.AddScoped<IMediaRepository, MediaRepository>();
builder.Services.AddSingleton<IMediaStorage, LocalMediaStorage>();


builder.Services.AddCors(options =>
    options.AddPolicy(webCorsPolicy, policy => policy
        .WithOrigins("http://localhost:5143", webUrl)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));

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

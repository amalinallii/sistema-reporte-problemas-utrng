using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyApp;
using MyApp.Contracts.Services;
using MyApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton(MapsOptions.FromConfiguration(builder.Configuration));
var apiOptions = ApiOptions.FromConfiguration(builder.Configuration);
builder.Services.AddScoped(sp => new HttpClient(new CookieCredentialsHandler { InnerHandler = new HttpClientHandler() })
{
    BaseAddress = new Uri(apiOptions.BaseUrl)
});
builder.Services.AddScoped<LocationApiService>();
builder.Services.AddScoped<ProblemTypeApiService>();
builder.Services.AddScoped<SpecialtyApiService>();
builder.Services.AddScoped<NotificationApiService>();
builder.Services.AddScoped<ReportPhotoApiService>();
builder.Services.AddScoped<MediaApiService>();
builder.Services.AddScoped<ReportApiService>();
builder.Services.AddScoped<ReportSubmissionService>();
builder.Services.AddScoped<ValidationService>();
builder.Services.AddScoped<GoogleMapsService>();
builder.Services.AddScoped<GeolocationService>();
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<ThemeService>();

builder.Services.AddScoped<IAuthClientService, AuthClientService>();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<ApiAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<ApiAuthStateProvider>());

await builder.Build().RunAsync();

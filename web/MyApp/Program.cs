using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyApp;
using MyApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton(MapsOptions.FromConfiguration(builder.Configuration));
var apiOptions = ApiOptions.FromConfiguration(builder.Configuration);
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiOptions.BaseUrl) });
builder.Services.AddScoped<LocationApiService>();
builder.Services.AddScoped<ProblemTypeApiService>();
builder.Services.AddScoped<ValidationService>();
builder.Services.AddScoped<GoogleMapsService>();
builder.Services.AddScoped<GeolocationService>();
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<ThemeService>();

await builder.Build().RunAsync();

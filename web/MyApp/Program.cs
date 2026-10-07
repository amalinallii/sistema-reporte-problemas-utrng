using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyApp;
using MyApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddSingleton(MapsOptions.FromConfiguration(builder.Configuration));
builder.Services.AddScoped<GoogleMapsService>();
builder.Services.AddScoped<GeolocationService>();
builder.Services.AddScoped<CameraService>();

await builder.Build().RunAsync();

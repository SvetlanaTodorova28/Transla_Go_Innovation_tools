using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TranslaGoPWA;
using TranslaGoPWA.Services;
using TranslaGoPWA.Services.Interfaces;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://api-translago.ngrok.io") 
});

builder.Services.AddScoped<ITranslationService, TranslationService>();
builder.Services.AddOptions();

builder.Services.AddAuthorizationCore();

await builder.Build().RunAsync();

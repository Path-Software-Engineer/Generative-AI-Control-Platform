using GenerativeAI.Control.Web;
using GenerativeAI.Control.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services
    .AddTransient<CloudFrontPayloadHashHandler>();
var configuredApiBaseUrl = builder.Configuration["ApiBaseUrl"];
var apiBaseUrl = string.IsNullOrWhiteSpace(configuredApiBaseUrl)
    ? builder.HostEnvironment.BaseAddress
    : new Uri(new Uri(builder.HostEnvironment.BaseAddress), configuredApiBaseUrl).ToString();
builder.Services
    .AddHttpClient<IControlApiClient, ControlApiClient>(client =>
        client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<CloudFrontPayloadHashHandler>();

await builder.Build().RunAsync();

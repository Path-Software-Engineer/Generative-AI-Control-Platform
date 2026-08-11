using GenerativeAI.Control.Web;
using GenerativeAI.Control.Web.Services;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options => options.IncludeScopes = true);

var dataProtectionDirectory = Path.Combine(Path.GetTempPath(), "generative-ai-control", "data-protection");
Directory.CreateDirectory(dataProtectionDirectory);
builder.Services
    .AddDataProtection()
    .SetApplicationName("GenerativeAI.Control.Web")
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionDirectory));
builder.Services.AddRazorComponents();
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://127.0.0.1:5080";
builder.Services.AddHttpClient<IControlApiClient, ControlApiClient>(client => client.BaseAddress = new Uri(apiBaseUrl));

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/health/live", () => Results.Ok(new { status = "live", service = "generative-control-web" }));
app.MapRazorComponents<App>();
app.Run();

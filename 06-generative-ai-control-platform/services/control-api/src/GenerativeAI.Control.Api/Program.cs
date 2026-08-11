using GenerativeAI.Control.Application.Catalog;
using GenerativeAI.Control.Application.GanProgress;
using GenerativeAI.Control.Infrastructure;
using GenerativeAI.Control.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options => options.IncludeScopes = true);

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        context.ProblemDetails.Extensions["schemaVersion"] = "1.0";
    };
});
builder.Services.AddOpenApi();
builder.Services.AddControlInfrastructure(builder.Configuration);
builder.Services.AddCors(options =>
{
    options.AddPolicy("web", policy =>
    {
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
    });
});
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler(exceptionApp =>
{
    exceptionApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        ApiLog.UnhandledRequest(app.Logger, context.Request.Path.Value ?? "/", feature?.Error);
        await Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "The platform could not complete the request.",
            type: "https://generative-control.local/problems/unexpected",
            extensions: new Dictionary<string, object?>
            {
                ["traceId"] = context.TraceIdentifier,
                ["schemaVersion"] = "1.0"
            }).ExecuteAsync(context);
    });
});
app.UseCors("web");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ControlDbContext>();
    if (app.Environment.IsEnvironment("Testing"))
    {
        await dbContext.Database.EnsureCreatedAsync();
    }
    else
    {
        await dbContext.Database.MigrateAsync();
    }
    await CatalogSeeder.SeedAsync(dbContext);
    await GanProgressSeeder.SeedAsync(dbContext);
}

app.MapGet("/health/live", () => Results.Ok(new { status = "live", service = "generative-control-api" }))
    .ExcludeFromDescription();
app.MapGet("/health/ready", async (ControlDbContext dbContext, CancellationToken cancellationToken) =>
    await dbContext.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "ready", dependency = "postgresql" })
        : Results.Json(
            new { status = "unavailable", dependency = "postgresql" },
            statusCode: StatusCodes.Status503ServiceUnavailable))
    .ExcludeFromDescription();

var catalog = app.MapGroup("/api/v1").WithTags("Generative model catalog");

catalog.MapGet("/catalog-summary", async (ModelCatalogQueryService service, CancellationToken cancellationToken) =>
        Results.Ok(await service.GetSummaryAsync(cancellationToken)))
    .WithName("GetCatalogSummary")
    .Produces<CatalogSummaryResource>();

catalog.MapGet("/model-families", async (ModelCatalogQueryService service, CancellationToken cancellationToken) =>
        Results.Ok(await service.ListFamiliesAsync(cancellationToken)))
    .WithName("ListModelFamilies")
    .Produces<IReadOnlyList<ModelFamilyResource>>();

catalog.MapGet("/model-notes", async (
        string? family,
        string? query,
        ModelCatalogQueryService service,
        CancellationToken cancellationToken) =>
    {
        var normalizedFamily = family?.Trim().ToLowerInvariant();
        if (normalizedFamily is not null && normalizedFamily is not ("vae" or "gan" or "diffusion"))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["family"] = ["Family must be vae, gan or diffusion."]
            });
        }
        if (query?.Trim().Length > 120)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["query"] = ["Search query cannot exceed 120 characters."]
            });
        }
        return Results.Ok(await service.ListNotesAsync(normalizedFamily, query, cancellationToken));
    })
    .WithName("ListModelNotes")
    .Produces<IReadOnlyList<ModelNoteResource>>();

catalog.MapGet("/model-notes/{slug}", async (
        string slug,
        ModelCatalogQueryService service,
        CancellationToken cancellationToken) =>
    {
        var note = await service.FindNoteAsync(slug, cancellationToken);
        return note is null
            ? Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Published model note not found.",
                type: "https://generative-control.local/problems/model-note-not-found",
                extensions: new Dictionary<string, object?> { ["slug"] = slug, ["schemaVersion"] = "1.0" })
            : Results.Ok(note);
    })
    .WithName("GetModelNote")
    .Produces<ModelNoteResource>()
    .Produces<ProblemDetails>(StatusCodes.Status404NotFound);

catalog.MapGet("/safety-notes", async (ModelCatalogQueryService service, CancellationToken cancellationToken) =>
        Results.Ok(await service.ListSafetyNotesAsync(cancellationToken)))
    .WithName("ListSafetyNotes")
    .Produces<IReadOnlyList<SafetyNoteResource>>();

var ganProgress = app.MapGroup("/api/v1/gan-progress").WithTags("GAN progress evidence");

ganProgress.MapGet("/summary", async (GanProgressQueryService service, CancellationToken cancellationToken) =>
        Results.Ok(await service.GetSummaryAsync(cancellationToken)))
    .WithName("GetGanProgressSummary")
    .Produces<GanProgressSummaryResource>();

ganProgress.MapGet("/concepts", async (GanProgressQueryService service, CancellationToken cancellationToken) =>
        Results.Ok(await service.ListConceptCardsAsync(cancellationToken)))
    .WithName("ListGanConceptCards")
    .Produces<IReadOnlyList<GanConceptCardResource>>();

ganProgress.MapGet("/runs", async (GanProgressQueryService service, CancellationToken cancellationToken) =>
        Results.Ok(await service.ListRunsAsync(cancellationToken)))
    .WithName("ListGanTrainingRuns")
    .Produces<IReadOnlyList<GanTrainingRunSummaryResource>>();

ganProgress.MapGet("/runs/{slug}", async (
        string slug,
        GanProgressQueryService service,
        CancellationToken cancellationToken) =>
    {
        if (string.IsNullOrWhiteSpace(slug) || slug.Length > 120)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["slug"] = ["Run slug must contain between 1 and 120 characters."]
            });
        }

        var run = await service.FindRunAsync(slug, cancellationToken);
        return run is null
            ? Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Registered GAN progress run not found.",
                type: "https://generative-control.local/problems/gan-run-not-found",
                extensions: new Dictionary<string, object?> { ["slug"] = slug, ["schemaVersion"] = "1.0" })
            : Results.Ok(run);
    })
    .WithName("GetGanTrainingRun")
    .Produces<GanTrainingRunResource>()
    .Produces<ProblemDetails>(StatusCodes.Status404NotFound);

app.Run();

public partial class Program;

internal static partial class ApiLog
{
    [LoggerMessage(EventId = 1001, Level = LogLevel.Error, Message = "Unhandled request failure for {Path}")]
    public static partial void UnhandledRequest(ILogger logger, string path, Exception? exception);
}

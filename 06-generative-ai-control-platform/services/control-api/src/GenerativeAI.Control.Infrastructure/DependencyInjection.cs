using GenerativeAI.Control.Application.Catalog;
using GenerativeAI.Control.Application.Conditioning;
using GenerativeAI.Control.Application.GanProgress;
using GenerativeAI.Control.Infrastructure.Conditioning;
using GenerativeAI.Control.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GenerativeAI.Control.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddControlInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ControlDatabase")
            ?? throw new InvalidOperationException("ConnectionStrings:ControlDatabase must be configured.");

        services.AddDbContext<ControlDbContext>(options =>
            options.UseNpgsql(connectionString, postgres =>
                postgres.MigrationsAssembly(typeof(ControlDbContext).Assembly.FullName)));
        services.AddScoped<IModelCatalogRepository, PostgresModelCatalogRepository>();
        services.AddScoped<ModelCatalogQueryService>();
        services.AddScoped<IGanProgressRepository, PostgresGanProgressRepository>();
        services.AddScoped<GanProgressQueryService>();
        services.AddScoped<IConditionedGenerationRepository, PostgresConditionedGenerationRepository>();
        services.AddScoped<IControlledReplaySelector, RegisteredEvidenceReplaySelector>();
        services.AddScoped<ConditionedGenerationQueryService>();
        services.AddScoped<ConditionedGenerationCommandService>();
        return services;
    }
}

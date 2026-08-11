using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GenerativeAI.Control.Infrastructure.Persistence;

public sealed class ControlDbContextFactory : IDesignTimeDbContextFactory<ControlDbContext>
{
    public ControlDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__ControlDatabase")
            ?? "Host=127.0.0.1;Port=5438;Database=generative_control;Username=generative_control;Password=local_sprint1_only";
        var options = new DbContextOptionsBuilder<ControlDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new ControlDbContext(options);
    }
}

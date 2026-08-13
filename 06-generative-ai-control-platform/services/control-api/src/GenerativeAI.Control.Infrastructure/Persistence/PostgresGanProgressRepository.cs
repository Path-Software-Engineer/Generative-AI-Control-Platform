using GenerativeAI.Control.Application.GanProgress;
using GenerativeAI.Control.Domain.GanProgress;
using Microsoft.EntityFrameworkCore;

namespace GenerativeAI.Control.Infrastructure.Persistence;

public sealed class PostgresGanProgressRepository(ControlDbContext dbContext) : IGanProgressRepository
{
    public async Task<IReadOnlyList<GanConceptCard>> ListConceptCardsAsync(CancellationToken cancellationToken) =>
        await dbContext.GanConceptCards
            .AsNoTracking()
            .OrderBy(card => card.DisplayOrder)
            .ToArrayAsync(cancellationToken);

    public async Task<IReadOnlyList<GanTrainingRun>> ListRunsAsync(CancellationToken cancellationToken) =>
        await RunQuery()
            .OrderByDescending(run => run.RegisteredAt)
            .ToArrayAsync(cancellationToken);

    public Task<GanTrainingRun?> FindRunAsync(string slug, CancellationToken cancellationToken) =>
        RunQuery().SingleOrDefaultAsync(run => run.Slug == slug, cancellationToken);

    private IQueryable<GanTrainingRun> RunQuery() =>
        dbContext.GanTrainingRuns
            .AsNoTracking()
            .AsSplitQuery()
            .Include(run => run.LossObservations)
            .Include(run => run.Snapshots)
            .Include(run => run.FailureModes);
}

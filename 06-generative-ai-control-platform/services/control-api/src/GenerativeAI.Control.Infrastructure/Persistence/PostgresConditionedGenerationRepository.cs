using GenerativeAI.Control.Application.Conditioning;
using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.Conditioning;
using Microsoft.EntityFrameworkCore;

namespace GenerativeAI.Control.Infrastructure.Persistence;

public sealed class PostgresConditionedGenerationRepository(ControlDbContext dbContext)
    : IConditionedGenerationRepository
{
    public async Task<IReadOnlyList<AdapterRegistration>> ListAdaptersAsync(CancellationToken cancellationToken) =>
        await dbContext.AdapterRegistrations.AsNoTracking().Where(adapter => adapter.IsEnabled).OrderBy(adapter => adapter.Name).ToArrayAsync(cancellationToken);

    public async Task<IReadOnlyList<ConditionAsset>> ListConditionAssetsAsync(CancellationToken cancellationToken) =>
        await dbContext.ConditionAssets.AsNoTracking().OrderBy(asset => asset.Label).ToArrayAsync(cancellationToken);

    public async Task<IReadOnlyList<GenerationJob>> ListJobsAsync(CancellationToken cancellationToken) =>
        await JobQuery().OrderByDescending(job => job.CreatedAt).Take(50).ToArrayAsync(cancellationToken);

    public Task<GenerationJob?> FindJobAsync(Guid id, CancellationToken cancellationToken) =>
        JobQuery().SingleOrDefaultAsync(job => job.Id == id, cancellationToken);

    public Task<GenerationJob?> FindJobByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken) =>
        JobQuery().SingleOrDefaultAsync(job => job.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task AddJobAsync(GenerationJob job, AuditEntry auditEntry, CancellationToken cancellationToken)
    {
        dbContext.Entry(job.AdapterRegistration).State = EntityState.Unchanged;
        dbContext.Entry(job.ConditionAsset).State = EntityState.Unchanged;
        dbContext.GenerationJobs.Add(job);
        dbContext.AuditEntries.Add(auditEntry);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<GenerationJob> JobQuery() => dbContext.GenerationJobs
        .AsNoTracking()
        .AsSplitQuery()
        .Include(job => job.AdapterRegistration)
        .Include(job => job.ConditionAsset)
        .Include(job => job.Outputs)
        .Include(job => job.SafetyEvaluations);
}

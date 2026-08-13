using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.Conditioning;

namespace GenerativeAI.Control.Application.Conditioning;

public interface IConditionedGenerationRepository
{
    Task<IReadOnlyList<AdapterRegistration>> ListAdaptersAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ConditionAsset>> ListConditionAssetsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<GenerationJob>> ListJobsAsync(CancellationToken cancellationToken);
    Task<GenerationJob?> FindJobAsync(Guid id, CancellationToken cancellationToken);
    Task<GenerationJob?> FindJobByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken);
    Task AddJobAsync(GenerationJob job, AuditEntry auditEntry, CancellationToken cancellationToken);
}

public interface IControlledReplaySelector
{
    ControlledReplaySelection SelectRegisteredOutput(ConditionAsset asset, long seed);
}

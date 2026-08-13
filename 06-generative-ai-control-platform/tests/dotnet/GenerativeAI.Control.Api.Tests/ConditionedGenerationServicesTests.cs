using GenerativeAI.Control.Application.Conditioning;
using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.Conditioning;

namespace GenerativeAI.Control.Api.Tests;

public sealed class ConditionedGenerationServicesTests
{
    [Fact]
    public async Task CreatePersistsAControlledReplayAndReusesTheIdempotencyKey()
    {
        var repository = new InMemoryRepository();
        var service = new ConditionedGenerationCommandService(repository, new FixedSelector());
        var command = new CreateGenerationJobCommand(
            repository.Adapter.Slug, repository.Asset.Slug, "A governed reference", string.Empty, 17, 24, 5.5m);

        var created = await service.CreateAsync(command, "stable-key-001", "correlation-001", CancellationToken.None);
        var replayed = await service.CreateAsync(command, "stable-key-001", "correlation-002", CancellationToken.None);

        Assert.False(created.ReplayedExistingRequest);
        Assert.True(replayed.ReplayedExistingRequest);
        Assert.Equal(created.Job.Id, replayed.Job.Id);
        Assert.Equal("Succeeded", created.Job.Status);
        Assert.True(Assert.Single(created.Job.Outputs).IsReferenceOnly);
        Assert.Equal("ReviewRequired", Assert.Single(created.Job.SafetyEvaluations).Outcome);
        Assert.Single(repository.Audits);
    }

    [Fact]
    public async Task ComparisonReportsControlDifferencesWithoutModelClaims()
    {
        var repository = new InMemoryRepository();
        var service = new ConditionedGenerationCommandService(repository, new FixedSelector());
        var first = await service.CreateAsync(
            new(repository.Adapter.Slug, repository.Asset.Slug, "First prompt", string.Empty, 1, 20, 4),
            "stable-key-101", "correlation-101", CancellationToken.None);
        var second = await service.CreateAsync(
            new(repository.Adapter.Slug, repository.Asset.Slug, "Second prompt", string.Empty, 2, 30, 7),
            "stable-key-102", "correlation-102", CancellationToken.None);

        var comparison = await service.CompareAsync(
            new(first.Job.Id, second.Job.Id), CancellationToken.None);

        Assert.True(comparison.Comparable);
        Assert.Contains(comparison.Differences, item => item.Field == "Prompt");
        Assert.Contains("do not establish", comparison.InterpretationBoundary, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class FixedSelector : IControlledReplaySelector
    {
        public ControlledReplaySelection SelectRegisteredOutput(ConditionAsset asset, long seed) => new(
            "/evidence/conditioned/output-edge-arch.svg", new string('b', 64),
            "Registered output", "Repository-authored reference; no model inference.");
    }

    private sealed class InMemoryRepository : IConditionedGenerationRepository
    {
        private readonly List<GenerationJob> _jobs = [];
        public List<AuditEntry> Audits { get; } = [];
        public AdapterRegistration Adapter { get; } = new(
            Guid.NewGuid(), "controlled-evidence-replay-v1", "Controlled evidence replay",
            "reference-fixture/1.0", "policy/1.0", "manifest.json", "No inference occurred.", true);
        public ConditionAsset Asset { get; } = new(
            Guid.NewGuid(), "edge-arch", "Edge arch", ConditionKind.EdgeMap,
            "/evidence/conditioned/condition-edge-arch.svg", new string('a', 64),
            "Repository fixture", "1.0", 960, 540);

        public Task<IReadOnlyList<AdapterRegistration>> ListAdaptersAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<AdapterRegistration>>([Adapter]);

        public Task<IReadOnlyList<ConditionAsset>> ListConditionAssetsAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<ConditionAsset>>([Asset]);

        public Task<IReadOnlyList<GenerationJob>> ListJobsAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<GenerationJob>>(_jobs);

        public Task<GenerationJob?> FindJobAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(_jobs.SingleOrDefault(job => job.Id == id));

        public Task<GenerationJob?> FindJobByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken) =>
            Task.FromResult(_jobs.SingleOrDefault(job => job.IdempotencyKey == idempotencyKey));

        public Task AddJobAsync(GenerationJob job, AuditEntry auditEntry, CancellationToken cancellationToken)
        {
            _jobs.Add(job);
            Audits.Add(auditEntry);
            return Task.CompletedTask;
        }
    }
}

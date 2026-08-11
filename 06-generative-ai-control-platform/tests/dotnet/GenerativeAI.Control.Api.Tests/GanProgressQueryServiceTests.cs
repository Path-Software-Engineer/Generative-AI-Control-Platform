using GenerativeAI.Control.Application.GanProgress;
using GenerativeAI.Control.Domain.GanProgress;

namespace GenerativeAI.Control.Api.Tests;

public sealed class GanProgressQueryServiceTests
{
    [Fact]
    public async Task SummaryCountsRegisteredEvidenceWithoutRuntimeClaims()
    {
        var service = new GanProgressQueryService(new ControlledGanProgressRepository());

        var summary = await service.GetSummaryAsync(CancellationToken.None);

        Assert.Equal(1, summary.RegisteredRunCount);
        Assert.Equal(3, summary.ConceptCardCount);
        Assert.Equal(2, summary.LossObservationCount);
        Assert.Equal(1, summary.SnapshotCount);
        Assert.Equal(1, summary.FailureModeCount);
        Assert.Equal("ControlledReferenceFixture", summary.EvidenceKind);
    }

    [Fact]
    public async Task DetailedRunPreservesEvidenceBoundaryAndChronology()
    {
        var service = new GanProgressQueryService(new ControlledGanProgressRepository());

        var run = await service.FindRunAsync("reference-run", CancellationToken.None);

        Assert.NotNull(run);
        Assert.Contains("not a model run", run.EvidenceBoundary, StringComparison.OrdinalIgnoreCase);
        Assert.Equal([1, 10], run.LossObservations.Select(point => point.Epoch));
        Assert.True(Assert.Single(run.Snapshots).IsReferenceOnly);
    }

    private sealed class ControlledGanProgressRepository : IGanProgressRepository
    {
        private readonly IReadOnlyList<GanConceptCard> _concepts =
        [
            Concept(1, "generator"),
            Concept(2, "discriminator"),
            Concept(3, "adversarial-loop")
        ];
        private readonly GanTrainingRun _run;

        public ControlledGanProgressRepository()
        {
            _run = new GanTrainingRun(
                Guid.NewGuid(), "reference-run", "Reference run", "Fixture", "Architecture", 64, 10,
                GanRunStatus.Reviewed, GanEvidenceKind.ControlledReferenceFixture,
                "docs/evidence.md", "This is not a model run.", "1.0", DateTimeOffset.UtcNow);

            _run.RegisterLossObservation(new GanLossObservation(Guid.NewGuid(), _run.Id, 10, 0.8m, 0.7m, "Later"));
            _run.RegisterLossObservation(new GanLossObservation(Guid.NewGuid(), _run.Id, 1, 1.4m, 0.5m, "Earlier"));
            _run.RegisterSnapshot(new GanEpochSnapshot(Guid.NewGuid(), _run.Id, 10, "/evidence/gan/sample.svg", new string('a', 64), "Caption", "Diversity", true));
            _run.RegisterFailureMode(new GanFailureMode(Guid.NewGuid(), _run.Id, "collapse", "Collapse", "Signal", "Evidence", "Review", GanFailureSeverity.High, true));
        }

        public Task<IReadOnlyList<GanConceptCard>> ListConceptCardsAsync(CancellationToken cancellationToken) => Task.FromResult(_concepts);
        public Task<IReadOnlyList<GanTrainingRun>> ListRunsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<GanTrainingRun>>([_run]);
        public Task<GanTrainingRun?> FindRunAsync(string slug, CancellationToken cancellationToken) => Task.FromResult<GanTrainingRun?>(slug == _run.Slug ? _run : null);

        private static GanConceptCard Concept(int order, string slug) => new(
            Guid.NewGuid(), slug, "Role", slug, "Description", "Responsibility", "Boundary", order, "1.0");

    }
}

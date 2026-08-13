using GenerativeAI.Control.Domain.GanProgress;

namespace GenerativeAI.Control.Application.GanProgress;

public sealed class GanProgressQueryService(IGanProgressRepository repository)
{
    public async Task<IReadOnlyList<GanConceptCardResource>> ListConceptCardsAsync(CancellationToken cancellationToken)
    {
        var concepts = await repository.ListConceptCardsAsync(cancellationToken);
        return concepts.Select(MapConcept).ToArray();
    }

    public async Task<IReadOnlyList<GanTrainingRunSummaryResource>> ListRunsAsync(CancellationToken cancellationToken)
    {
        var runs = await repository.ListRunsAsync(cancellationToken);
        return runs.Select(MapRunSummary).ToArray();
    }

    public async Task<GanTrainingRunResource?> FindRunAsync(string slug, CancellationToken cancellationToken)
    {
        var run = await repository.FindRunAsync(slug.Trim().ToLowerInvariant(), cancellationToken);
        return run is null ? null : MapRun(run);
    }

    public async Task<GanProgressSummaryResource> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var concepts = await repository.ListConceptCardsAsync(cancellationToken);
        var runs = await repository.ListRunsAsync(cancellationToken);
        var latest = runs.OrderByDescending(run => run.RegisteredAt).FirstOrDefault();
        return new GanProgressSummaryResource(
            runs.Count,
            concepts.Count,
            runs.Sum(run => run.LossObservations.Count),
            runs.Sum(run => run.Snapshots.Count),
            runs.Sum(run => run.FailureModes.Count),
            latest?.Slug ?? string.Empty,
            latest?.EvidenceKind.ToString() ?? string.Empty,
            "1.0");
    }

    private static GanConceptCardResource MapConcept(GanConceptCard concept) => new(
        concept.Id,
        concept.Slug,
        concept.Role,
        concept.Title,
        concept.Description,
        concept.TrainingResponsibility,
        concept.InterpretationBoundary,
        concept.DisplayOrder,
        concept.Version);

    private static GanTrainingRunSummaryResource MapRunSummary(GanTrainingRun run) => new(
        run.Id,
        run.Slug,
        run.Name,
        run.Dataset,
        run.Architecture,
        run.LatentDimensions,
        run.TotalEpochs,
        run.Status.ToString(),
        run.EvidenceKind.ToString(),
        run.Version,
        run.RegisteredAt,
        run.LossObservations.Count,
        run.Snapshots.Count,
        run.FailureModes.Count);

    private static GanTrainingRunResource MapRun(GanTrainingRun run) => new(
        run.Id,
        run.Slug,
        run.Name,
        run.Dataset,
        run.Architecture,
        run.LatentDimensions,
        run.TotalEpochs,
        run.Status.ToString(),
        run.EvidenceKind.ToString(),
        run.SourceReference,
        run.EvidenceBoundary,
        run.Version,
        run.RegisteredAt,
        run.LossObservations.OrderBy(point => point.Epoch)
            .Select(point => new GanLossObservationResource(point.Epoch, point.GeneratorLoss, point.DiscriminatorLoss, point.Interpretation)).ToArray(),
        run.Snapshots.OrderBy(snapshot => snapshot.Epoch)
            .Select(snapshot => new GanEpochSnapshotResource(snapshot.Epoch, snapshot.SampleUri, snapshot.Sha256, snapshot.Caption, snapshot.DiversityNote, snapshot.IsReferenceOnly)).ToArray(),
        run.FailureModes.OrderByDescending(mode => mode.Severity).ThenBy(mode => mode.Title)
            .Select(mode => new GanFailureModeResource(mode.Slug, mode.Title, mode.Signal, mode.Evidence, mode.Response, mode.Severity.ToString(), mode.IllustratedInFixture)).ToArray());
}

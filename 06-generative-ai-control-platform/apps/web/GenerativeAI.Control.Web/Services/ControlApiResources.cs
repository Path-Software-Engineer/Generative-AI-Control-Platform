namespace GenerativeAI.Control.Web.Services;

public sealed record ModelFamilyResource(
    Guid Id,
    string Slug,
    string Name,
    string Summary,
    string CoreMechanism,
    string Accent,
    int DisplayOrder,
    string Version,
    DateTimeOffset PublishedAt,
    int NoteCount);

public sealed record ModelNoteStageResource(int Position, string Label, string Description);
public sealed record ArtifactReferenceResource(string Label, string Uri, string Sha256, string Provenance);

public sealed record ModelNoteResource(
    Guid Id,
    string FamilySlug,
    string Slug,
    string Title,
    string Summary,
    string InterpretationBoundary,
    string Version,
    int DisplayOrder,
    DateTimeOffset PublishedAt,
    IReadOnlyList<ModelNoteStageResource> Stages,
    IReadOnlyList<ArtifactReferenceResource> Artifacts);

public sealed record SafetyNoteResource(
    Guid Id,
    string Slug,
    string Title,
    string Risk,
    string Control,
    string Limitation,
    string Severity,
    string Version);

public sealed record CatalogSummaryResource(int FamilyCount, int PublishedNoteCount, int SafetyNoteCount, string SchemaVersion);

public sealed record GanConceptCardResource(
    Guid Id,
    string Slug,
    string Role,
    string Title,
    string Description,
    string TrainingResponsibility,
    string InterpretationBoundary,
    int DisplayOrder,
    string Version);

public sealed record GanLossObservationResource(int Epoch, decimal GeneratorLoss, decimal DiscriminatorLoss, string Interpretation);

public sealed record GanEpochSnapshotResource(
    int Epoch,
    string SampleUri,
    string Sha256,
    string Caption,
    string DiversityNote,
    bool IsReferenceOnly);

public sealed record GanFailureModeResource(
    string Slug,
    string Title,
    string Signal,
    string Evidence,
    string Response,
    string Severity,
    bool IllustratedInFixture);

public sealed record GanTrainingRunSummaryResource(
    Guid Id,
    string Slug,
    string Name,
    string Dataset,
    string Architecture,
    int LatentDimensions,
    int TotalEpochs,
    string Status,
    string EvidenceKind,
    string Version,
    DateTimeOffset RegisteredAt,
    int LossObservationCount,
    int SnapshotCount,
    int FailureModeCount);

public sealed record GanTrainingRunResource(
    Guid Id,
    string Slug,
    string Name,
    string Dataset,
    string Architecture,
    int LatentDimensions,
    int TotalEpochs,
    string Status,
    string EvidenceKind,
    string SourceReference,
    string EvidenceBoundary,
    string Version,
    DateTimeOffset RegisteredAt,
    IReadOnlyList<GanLossObservationResource> LossObservations,
    IReadOnlyList<GanEpochSnapshotResource> Snapshots,
    IReadOnlyList<GanFailureModeResource> FailureModes);

public sealed record GanProgressSummaryResource(
    int RegisteredRunCount,
    int ConceptCardCount,
    int LossObservationCount,
    int SnapshotCount,
    int FailureModeCount,
    string LatestRunSlug,
    string EvidenceKind,
    string SchemaVersion);

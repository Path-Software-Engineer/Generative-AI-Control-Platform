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

public sealed record AdapterRegistrationResource(
    Guid Id,
    string Slug,
    string Name,
    string ExecutionMode,
    string ModelVersion,
    string PolicyVersion,
    string SourceReference,
    string EvidenceBoundary);

public sealed record ConditionAssetResource(
    Guid Id,
    string Slug,
    string Label,
    string Kind,
    string Uri,
    string Sha256,
    string Provenance,
    string Version,
    int Width,
    int Height);

public sealed record GenerationControlResource(
    string Prompt,
    string NegativePrompt,
    long Seed,
    int Steps,
    decimal GuidanceScale);

public sealed record GenerationOutputResource(
    Guid Id,
    int Position,
    string Uri,
    string Sha256,
    string Caption,
    string Provenance,
    string EvidenceKind,
    bool IsReferenceOnly);

public sealed record SafetyEvaluationResource(
    Guid Id,
    string Outcome,
    string CriteriaVersion,
    string Finding,
    string Limitation,
    DateTimeOffset EvaluatedAt);

public sealed record GenerationJobResource(
    Guid Id,
    string Status,
    int Attempt,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt,
    string CorrelationId,
    string EvidenceBoundary,
    string Version,
    AdapterRegistrationResource Adapter,
    ConditionAssetResource ConditionAsset,
    GenerationControlResource Control,
    IReadOnlyList<GenerationOutputResource> Outputs,
    IReadOnlyList<SafetyEvaluationResource> SafetyEvaluations);

public sealed record ConditionedGenerationSummaryResource(
    int EnabledAdapterCount,
    int ConditionAssetCount,
    int RegisteredJobCount,
    int OutputCount,
    int SafetyEvaluationCount,
    string ExecutionMode,
    string SchemaVersion);

public sealed record GenerationControlLimitsResource(
    int PromptMaxLength,
    int NegativePromptMaxLength,
    long SeedMinimum,
    long SeedMaximum,
    int StepsMinimum,
    int StepsMaximum,
    decimal GuidanceMinimum,
    decimal GuidanceMaximum);

public sealed record ConditionedGenerationCatalogResource(
    IReadOnlyList<AdapterRegistrationResource> Adapters,
    IReadOnlyList<ConditionAssetResource> ConditionAssets,
    GenerationControlResource Defaults,
    GenerationControlLimitsResource Limits,
    string EvidenceBoundary,
    string SchemaVersion);

public sealed record CreateGenerationJobRequest(
    string AdapterSlug,
    string ConditionAssetSlug,
    string Prompt,
    string NegativePrompt,
    long Seed,
    int Steps,
    decimal GuidanceScale);

public sealed record CreateOutputComparisonRequest(Guid LeftJobId, Guid RightJobId);
public sealed record ControlDifferenceResource(string Field, string LeftValue, string RightValue);

public sealed record OutputComparisonResource(
    Guid LeftJobId,
    Guid RightJobId,
    bool Comparable,
    IReadOnlyList<ControlDifferenceResource> Differences,
    GenerationOutputResource LeftOutput,
    GenerationOutputResource RightOutput,
    string InterpretationBoundary,
    string SchemaVersion);

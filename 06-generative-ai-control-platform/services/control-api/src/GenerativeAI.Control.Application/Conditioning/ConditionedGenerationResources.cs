namespace GenerativeAI.Control.Application.Conditioning;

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

public sealed record ConditionedGenerationCatalogResource(
    IReadOnlyList<AdapterRegistrationResource> Adapters,
    IReadOnlyList<ConditionAssetResource> ConditionAssets,
    GenerationControlResource Defaults,
    GenerationControlLimitsResource Limits,
    string EvidenceBoundary,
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

public sealed record CreateGenerationJobCommand(
    string AdapterSlug,
    string ConditionAssetSlug,
    string Prompt,
    string NegativePrompt,
    long Seed,
    int Steps,
    decimal GuidanceScale);

public sealed record CreateGenerationJobResult(GenerationJobResource Job, bool ReplayedExistingRequest);

public sealed record CreateOutputComparisonCommand(Guid LeftJobId, Guid RightJobId);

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

public sealed record ControlledReplaySelection(
    string Uri,
    string Sha256,
    string Caption,
    string Provenance);

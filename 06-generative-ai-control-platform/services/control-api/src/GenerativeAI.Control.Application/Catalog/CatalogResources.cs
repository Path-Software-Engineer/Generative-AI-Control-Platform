namespace GenerativeAI.Control.Application.Catalog;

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

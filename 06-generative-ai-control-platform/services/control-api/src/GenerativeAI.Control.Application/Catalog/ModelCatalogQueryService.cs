using GenerativeAI.Control.Domain.Catalog;

namespace GenerativeAI.Control.Application.Catalog;

public sealed class ModelCatalogQueryService(IModelCatalogRepository repository)
{
    public async Task<IReadOnlyList<ModelFamilyResource>> ListFamiliesAsync(CancellationToken cancellationToken)
    {
        var families = await repository.ListFamiliesAsync(cancellationToken);
        return families.Select(family => new ModelFamilyResource(
            family.Id,
            family.Slug,
            family.Name,
            family.Summary,
            family.CoreMechanism,
            family.Accent,
            family.DisplayOrder,
            family.Version,
            family.PublishedAt,
            family.Notes.Count(note => note.Status == EditorialStatus.Published))).ToArray();
    }

    public async Task<IReadOnlyList<ModelNoteResource>> ListNotesAsync(string? familySlug, string? query, CancellationToken cancellationToken)
    {
        var notes = await repository.ListPublishedNotesAsync(Normalize(familySlug), Normalize(query), cancellationToken);
        return notes.Select(MapNote).ToArray();
    }

    public async Task<ModelNoteResource?> FindNoteAsync(string slug, CancellationToken cancellationToken)
    {
        var note = await repository.FindPublishedNoteAsync(slug.Trim().ToLowerInvariant(), cancellationToken);
        return note is null ? null : MapNote(note);
    }

    public async Task<IReadOnlyList<SafetyNoteResource>> ListSafetyNotesAsync(CancellationToken cancellationToken)
    {
        var notes = await repository.ListSafetyNotesAsync(cancellationToken);
        return notes.Select(note => new SafetyNoteResource(
            note.Id,
            note.Slug,
            note.Title,
            note.Risk,
            note.Control,
            note.Limitation,
            note.Severity.ToString(),
            note.Version)).ToArray();
    }

    public async Task<CatalogSummaryResource> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var families = await repository.ListFamiliesAsync(cancellationToken);
        var notes = await repository.ListPublishedNotesAsync(null, null, cancellationToken);
        var safety = await repository.ListSafetyNotesAsync(cancellationToken);
        return new CatalogSummaryResource(families.Count, notes.Count, safety.Count, "1.0");
    }

    private static ModelNoteResource MapNote(ModelNote note) => new(
        note.Id,
        note.Family?.Slug ?? string.Empty,
        note.Slug,
        note.Title,
        note.Summary,
        note.InterpretationBoundary,
        note.Version,
        note.DisplayOrder,
        note.PublishedAt,
        note.Stages.OrderBy(stage => stage.Position)
            .Select(stage => new ModelNoteStageResource(stage.Position, stage.Label, stage.Description)).ToArray(),
        note.Artifacts.Select(artifact => new ArtifactReferenceResource(
            artifact.Label,
            artifact.Uri,
            artifact.Sha256,
            artifact.Provenance)).ToArray());

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();
}

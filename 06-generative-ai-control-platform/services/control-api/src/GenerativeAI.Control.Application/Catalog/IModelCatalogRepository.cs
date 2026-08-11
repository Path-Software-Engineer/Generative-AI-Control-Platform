using GenerativeAI.Control.Domain.Catalog;
using GenerativeAI.Control.Domain.Safety;

namespace GenerativeAI.Control.Application.Catalog;

public interface IModelCatalogRepository
{
    Task<IReadOnlyList<ModelFamily>> ListFamiliesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ModelNote>> ListPublishedNotesAsync(string? familySlug, string? query, CancellationToken cancellationToken);
    Task<ModelNote?> FindPublishedNoteAsync(string slug, CancellationToken cancellationToken);
    Task<IReadOnlyList<SafetyNote>> ListSafetyNotesAsync(CancellationToken cancellationToken);
}

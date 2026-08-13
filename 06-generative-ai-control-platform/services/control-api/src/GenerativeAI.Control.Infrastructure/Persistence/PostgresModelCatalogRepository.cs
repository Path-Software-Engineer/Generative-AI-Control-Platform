using GenerativeAI.Control.Application.Catalog;
using GenerativeAI.Control.Domain.Catalog;
using GenerativeAI.Control.Domain.Safety;
using Microsoft.EntityFrameworkCore;

namespace GenerativeAI.Control.Infrastructure.Persistence;

public sealed class PostgresModelCatalogRepository(ControlDbContext dbContext) : IModelCatalogRepository
{
    public async Task<IReadOnlyList<ModelFamily>> ListFamiliesAsync(CancellationToken cancellationToken) =>
        await dbContext.ModelFamilies
            .AsNoTracking()
            .Include(family => family.Notes)
            .OrderBy(family => family.DisplayOrder)
            .ToArrayAsync(cancellationToken);

    public async Task<IReadOnlyList<ModelNote>> ListPublishedNotesAsync(
        string? familySlug,
        string? query,
        CancellationToken cancellationToken)
    {
        var notes = dbContext.ModelNotes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(note => note.Family)
            .Include(note => note.Stages)
            .Include(note => note.Artifacts)
            .Where(note => note.Status == EditorialStatus.Published);

        if (familySlug is not null)
        {
            notes = notes.Where(note => note.Family != null && note.Family.Slug == familySlug);
        }

        if (query is not null)
        {
            var escapedQuery = query
                .Replace("\\", "\\\\", StringComparison.Ordinal)
                .Replace("%", "\\%", StringComparison.Ordinal)
                .Replace("_", "\\_", StringComparison.Ordinal);
            var pattern = $"%{escapedQuery}%";
            notes = notes.Where(note =>
                EF.Functions.ILike(note.Title, pattern, "\\") ||
                EF.Functions.ILike(note.Summary, pattern, "\\") ||
                (note.Family != null && EF.Functions.ILike(note.Family.Name, pattern, "\\")));
        }

        return await notes.OrderBy(note => note.DisplayOrder).ToArrayAsync(cancellationToken);
    }

    public Task<ModelNote?> FindPublishedNoteAsync(string slug, CancellationToken cancellationToken) =>
        dbContext.ModelNotes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(note => note.Family)
            .Include(note => note.Stages)
            .Include(note => note.Artifacts)
            .SingleOrDefaultAsync(note => note.Slug == slug && note.Status == EditorialStatus.Published, cancellationToken);

    public async Task<IReadOnlyList<SafetyNote>> ListSafetyNotesAsync(CancellationToken cancellationToken) =>
        await dbContext.SafetyNotes.AsNoTracking().OrderByDescending(note => note.Severity).ThenBy(note => note.Title).ToArrayAsync(cancellationToken);
}

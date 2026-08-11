using GenerativeAI.Control.Application.Catalog;
using GenerativeAI.Control.Domain.Catalog;
using GenerativeAI.Control.Domain.Safety;

namespace GenerativeAI.Control.Api.Tests;

public sealed class ModelCatalogQueryServiceTests
{
    [Fact]
    public async Task QueryServiceOnlyMapsPublishedRepositoryEvidence()
    {
        var service = new ModelCatalogQueryService(new ControlledCatalogRepository());

        var notes = await service.ListNotesAsync("vae", "latent", CancellationToken.None);

        var note = Assert.Single(notes);
        Assert.Equal("vae", note.FamilySlug);
        Assert.Equal("vae-latent", note.Slug);
        Assert.Equal(64, Assert.Single(note.Artifacts).Sha256.Length);
    }

    [Fact]
    public async Task SummaryReportsRepositoryCountsAndSchemaVersion()
    {
        var service = new ModelCatalogQueryService(new ControlledCatalogRepository());

        var summary = await service.GetSummaryAsync(CancellationToken.None);

        Assert.Equal(1, summary.FamilyCount);
        Assert.Equal(1, summary.PublishedNoteCount);
        Assert.Equal(1, summary.SafetyNoteCount);
        Assert.Equal("1.0", summary.SchemaVersion);
    }

    private sealed class ControlledCatalogRepository : IModelCatalogRepository
    {
        private readonly ModelFamily _family;
        private readonly ModelNote _note;

        public ControlledCatalogRepository()
        {
            _family = new ModelFamily(Guid.NewGuid(), "vae", "VAE", "Summary", "Mechanism", "#fff", 1, "1.0", DateTimeOffset.UtcNow);
            _note = new ModelNote(Guid.NewGuid(), _family.Id, "vae-latent", "Latent note", "Latent summary", "Boundary", "1.0", 1, EditorialStatus.Published, DateTimeOffset.UtcNow);
            typeof(ModelNote).GetProperty(nameof(ModelNote.Family))!.SetValue(_note, _family);
            var artifacts = (List<ArtifactReference>)typeof(ModelNote)
                .GetField("_artifacts", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .GetValue(_note)!;
            artifacts.Add(new ArtifactReference(Guid.NewGuid(), _note.Id, "manifest", "artifact.json", new string('a', 64), "controlled"));
        }

        public Task<IReadOnlyList<ModelFamily>> ListFamiliesAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ModelFamily>>([_family]);
        public Task<IReadOnlyList<ModelNote>> ListPublishedNotesAsync(string? familySlug, string? query, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ModelNote>>([_note]);
        public Task<ModelNote?> FindPublishedNoteAsync(string slug, CancellationToken cancellationToken) => Task.FromResult<ModelNote?>(_note);
        public Task<IReadOnlyList<SafetyNote>> ListSafetyNotesAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<SafetyNote>>([
            new SafetyNote(Guid.NewGuid(), "risk", "Risk", "Risk statement", "Control", "Boundary", SafetySeverity.Caution, "1.0")
        ]);
    }
}

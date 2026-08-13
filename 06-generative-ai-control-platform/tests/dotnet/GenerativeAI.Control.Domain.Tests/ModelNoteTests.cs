using GenerativeAI.Control.Domain.Catalog;

namespace GenerativeAI.Control.Domain.Tests;

public sealed class ModelNoteTests
{
    [Fact]
    public void PublishedNoteRequiresPublicationTimestamp()
    {
        var exception = Assert.Throws<ArgumentException>(() => new ModelNote(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "vae-note",
            "VAE note",
            "Summary",
            "Boundary",
            "1.0",
            1,
            EditorialStatus.Published,
            default));

        Assert.Contains("publication timestamp", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ArtifactReferenceRequiresSha256()
    {
        Assert.Throws<ArgumentException>(() => new ArtifactReference(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "manifest",
            "artifacts/manifest.json",
            "not-a-hash",
            "controlled source"));
    }

    [Fact]
    public void FamilyNormalizesItsSlug()
    {
        var family = new ModelFamily(
            Guid.NewGuid(),
            "  VAE ",
            "Variational Autoencoder",
            "Summary",
            "Mechanism",
            "#fff",
            1,
            "1.0",
            DateTimeOffset.UtcNow);

        Assert.Equal("vae", family.Slug);
    }
}

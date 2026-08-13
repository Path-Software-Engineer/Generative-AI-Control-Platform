namespace GenerativeAI.Control.Domain.Catalog;

public sealed class ArtifactReference
{
    private ArtifactReference() { }

    public ArtifactReference(Guid id, Guid modelNoteId, string label, string uri, string sha256, string provenance)
    {
        if (id == Guid.Empty || modelNoteId == Guid.Empty) throw new ArgumentException("Artifact identifiers are required.");
        if (!System.Uri.TryCreate(uri, UriKind.RelativeOrAbsolute, out _)) throw new ArgumentException("The artifact URI is invalid.", nameof(uri));
        if (sha256.Length != 64 || !sha256.All(char.IsAsciiHexDigit)) throw new ArgumentException("The artifact hash must be SHA-256.", nameof(sha256));

        Id = id;
        ModelNoteId = modelNoteId;
        Label = label.Trim();
        Uri = uri.Trim();
        Sha256 = sha256.ToLowerInvariant();
        Provenance = provenance.Trim();
    }

    public Guid Id { get; private set; }
    public Guid ModelNoteId { get; private set; }
    public ModelNote? ModelNote { get; private set; }
    public string Label { get; private set; } = string.Empty;
    public string Uri { get; private set; } = string.Empty;
    public string Sha256 { get; private set; } = string.Empty;
    public string Provenance { get; private set; } = string.Empty;
}

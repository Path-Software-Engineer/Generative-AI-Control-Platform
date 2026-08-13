using System.Text.RegularExpressions;

namespace GenerativeAI.Control.Domain.Conditioning;

public enum OutputEvidenceKind
{
    ControlledReferenceFixture = 0,
    ImportedModelOutput = 1
}

public sealed partial class GenerationOutput
{
    private GenerationOutput() { }

    public GenerationOutput(
        Guid id,
        Guid generationJobId,
        int position,
        string uri,
        string sha256,
        string caption,
        string provenance,
        OutputEvidenceKind evidenceKind,
        bool isReferenceOnly)
    {
        if (id == Guid.Empty || generationJobId == Guid.Empty) throw new ArgumentException("Output and job identifiers are required.");
        ArgumentOutOfRangeException.ThrowIfLessThan(position, 1);
        if (!OutputUri().IsMatch(uri)) throw new ArgumentException("Outputs must use the local conditioned SVG allowlist.", nameof(uri));
        if (!Sha256Pattern().IsMatch(sha256)) throw new ArgumentException("Outputs require a lowercase SHA-256 digest.", nameof(sha256));
        if (string.IsNullOrWhiteSpace(caption) || string.IsNullOrWhiteSpace(provenance)) throw new ArgumentException("Output caption and provenance are required.");
        if (!Enum.IsDefined(evidenceKind)) throw new ArgumentOutOfRangeException(nameof(evidenceKind));

        Id = id;
        GenerationJobId = generationJobId;
        Position = position;
        Uri = uri;
        Sha256 = sha256;
        Caption = caption.Trim();
        Provenance = provenance.Trim();
        EvidenceKind = evidenceKind;
        IsReferenceOnly = isReferenceOnly;
    }

    public Guid Id { get; private set; }
    public Guid GenerationJobId { get; private set; }
    public int Position { get; private set; }
    public string Uri { get; private set; } = string.Empty;
    public string Sha256 { get; private set; } = string.Empty;
    public string Caption { get; private set; } = string.Empty;
    public string Provenance { get; private set; } = string.Empty;
    public OutputEvidenceKind EvidenceKind { get; private set; }
    public bool IsReferenceOnly { get; private set; }
    public GenerationJob GenerationJob { get; private set; } = null!;

    [GeneratedRegex("^/evidence/conditioned/output-[a-z0-9-]+\\.svg$", RegexOptions.CultureInvariant)]
    private static partial Regex OutputUri();

    [GeneratedRegex("^[a-f0-9]{64}$", RegexOptions.CultureInvariant)]
    private static partial Regex Sha256Pattern();
}

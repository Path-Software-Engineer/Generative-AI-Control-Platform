using System.Text.RegularExpressions;

namespace GenerativeAI.Control.Domain.Conditioning;

public enum ConditionKind
{
    EdgeMap = 0,
    DepthMap = 1,
    PoseMap = 2
}

public sealed partial class ConditionAsset
{
    private ConditionAsset() { }

    public ConditionAsset(
        Guid id,
        string slug,
        string label,
        ConditionKind kind,
        string uri,
        string sha256,
        string provenance,
        string version,
        int width,
        int height)
    {
        if (id == Guid.Empty) throw new ArgumentException("A condition asset requires an identifier.", nameof(id));
        if (string.IsNullOrWhiteSpace(slug) || string.IsNullOrWhiteSpace(label)) throw new ArgumentException("Condition asset slug and label are required.");
        if (!Enum.IsDefined(kind)) throw new ArgumentOutOfRangeException(nameof(kind));
        if (!ConditionAssetUri().IsMatch(uri)) throw new ArgumentException("Condition assets must use the local SVG evidence allowlist.", nameof(uri));
        if (!Sha256Pattern().IsMatch(sha256)) throw new ArgumentException("Condition assets require a lowercase SHA-256 digest.", nameof(sha256));
        if (string.IsNullOrWhiteSpace(provenance) || string.IsNullOrWhiteSpace(version)) throw new ArgumentException("Condition asset provenance and version are required.");
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);

        Id = id;
        Slug = slug.Trim().ToLowerInvariant();
        Label = label.Trim();
        Kind = kind;
        Uri = uri;
        Sha256 = sha256;
        Provenance = provenance.Trim();
        Version = version.Trim();
        Width = width;
        Height = height;
    }

    public Guid Id { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Label { get; private set; } = string.Empty;
    public ConditionKind Kind { get; private set; }
    public string Uri { get; private set; } = string.Empty;
    public string Sha256 { get; private set; } = string.Empty;
    public string Provenance { get; private set; } = string.Empty;
    public string Version { get; private set; } = string.Empty;
    public int Width { get; private set; }
    public int Height { get; private set; }

    [GeneratedRegex("^/evidence/conditioned/condition-[a-z0-9-]+\\.svg$", RegexOptions.CultureInvariant)]
    private static partial Regex ConditionAssetUri();

    [GeneratedRegex("^[a-f0-9]{64}$", RegexOptions.CultureInvariant)]
    private static partial Regex Sha256Pattern();
}

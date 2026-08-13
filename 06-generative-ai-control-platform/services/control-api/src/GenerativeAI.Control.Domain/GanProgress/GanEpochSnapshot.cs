using System.Text.RegularExpressions;

namespace GenerativeAI.Control.Domain.GanProgress;

public sealed partial class GanEpochSnapshot
{
    private GanEpochSnapshot() { }

    public GanEpochSnapshot(
        Guid id,
        Guid trainingRunId,
        int epoch,
        string sampleUri,
        string sha256,
        string caption,
        string diversityNote,
        bool isReferenceOnly)
    {
        if (id == Guid.Empty || trainingRunId == Guid.Empty) throw new ArgumentException("Snapshot identifiers are required.");
        ArgumentOutOfRangeException.ThrowIfLessThan(epoch, 1);
        if (string.IsNullOrWhiteSpace(sampleUri) || string.IsNullOrWhiteSpace(caption) || string.IsNullOrWhiteSpace(diversityNote))
        {
            throw new ArgumentException("Snapshot URI, caption and diversity note are required.");
        }
        var normalizedSampleUri = sampleUri.Trim();
        if (!LocalSnapshotUriPattern().IsMatch(normalizedSampleUri))
        {
            throw new ArgumentException("Snapshot URI must be a local SVG under /evidence/gan/.", nameof(sampleUri));
        }
        if (!Sha256Pattern().IsMatch(sha256)) throw new ArgumentException("Snapshot SHA-256 must contain 64 lowercase hexadecimal characters.", nameof(sha256));

        Id = id;
        TrainingRunId = trainingRunId;
        Epoch = epoch;
        SampleUri = normalizedSampleUri;
        Sha256 = sha256;
        Caption = caption.Trim();
        DiversityNote = diversityNote.Trim();
        IsReferenceOnly = isReferenceOnly;
    }

    public Guid Id { get; private set; }
    public Guid TrainingRunId { get; private set; }
    public GanTrainingRun? TrainingRun { get; private set; }
    public int Epoch { get; private set; }
    public string SampleUri { get; private set; } = string.Empty;
    public string Sha256 { get; private set; } = string.Empty;
    public string Caption { get; private set; } = string.Empty;
    public string DiversityNote { get; private set; } = string.Empty;
    public bool IsReferenceOnly { get; private set; }

    [GeneratedRegex("^[a-f0-9]{64}$", RegexOptions.CultureInvariant)]
    private static partial Regex Sha256Pattern();

    [GeneratedRegex("^/evidence/gan/[a-z0-9][a-z0-9-]*\\.svg$", RegexOptions.CultureInvariant)]
    private static partial Regex LocalSnapshotUriPattern();
}

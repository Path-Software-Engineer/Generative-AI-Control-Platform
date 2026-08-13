using GenerativeAI.Control.Application.Conditioning;
using GenerativeAI.Control.Domain.Conditioning;

namespace GenerativeAI.Control.Infrastructure.Conditioning;

public sealed class RegisteredEvidenceReplaySelector : IControlledReplaySelector
{
    private static readonly Dictionary<string, ControlledReplaySelection> Selections =
        new Dictionary<string, ControlledReplaySelection>(StringComparer.Ordinal)
        {
            ["edge-arch"] = new(
                "/evidence/conditioned/output-edge-arch.svg",
                "5717ea6275fd1dc6610089a371272694c73efe5cdfa6562c15874515c2d01487",
                "Immutable architectural reference paired with the registered edge-map condition.",
                "Repository-authored Sprint 3 evidence; selected by allowlisted asset, never produced by model inference."),
            ["depth-terrace"] = new(
                "/evidence/conditioned/output-depth-terrace.svg",
                "7eea6fc7b47604adeca450061b60e4da4a5c366272af8d5d843ca54169f3b2b1",
                "Immutable landscape reference paired with the registered depth-map condition.",
                "Repository-authored Sprint 3 evidence; selected by allowlisted asset, never produced by model inference."),
            ["pose-orbit"] = new(
                "/evidence/conditioned/output-pose-orbit.svg",
                "5d36708d6465b6ea1044e54cb3919f65f1f17bca1e8db831d467a441e61c51e9",
                "Immutable articulated reference paired with the registered pose-map condition.",
                "Repository-authored Sprint 3 evidence; selected by allowlisted asset, never produced by model inference.")
        };

    public ControlledReplaySelection SelectRegisteredOutput(ConditionAsset asset, long seed)
    {
        _ = seed;
        return Selections.TryGetValue(asset.Slug, out var selection)
            ? selection
            : throw new InvalidOperationException("The condition asset has no registered replay output.");
    }
}

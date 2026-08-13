using GenerativeAI.Control.Domain.Conditioning;

namespace GenerativeAI.Control.Application.Conditioning;

internal static class ConditionedGenerationMapper
{
    public static AdapterRegistrationResource Map(AdapterRegistration adapter) => new(
        adapter.Id,
        adapter.Slug,
        adapter.Name,
        adapter.ExecutionMode.ToString(),
        adapter.ModelVersion,
        adapter.PolicyVersion,
        adapter.SourceReference,
        adapter.EvidenceBoundary);

    public static ConditionAssetResource Map(ConditionAsset asset) => new(
        asset.Id,
        asset.Slug,
        asset.Label,
        asset.Kind.ToString(),
        asset.Uri,
        asset.Sha256,
        asset.Provenance,
        asset.Version,
        asset.Width,
        asset.Height);

    public static GenerationJobResource Map(GenerationJob job) => new(
        job.Id,
        job.Status.ToString(),
        job.Attempt,
        job.CreatedAt,
        job.CompletedAt,
        job.CorrelationId,
        job.EvidenceBoundary,
        job.Version,
        Map(job.AdapterRegistration),
        Map(job.ConditionAsset),
        new GenerationControlResource(
            job.Control.Prompt,
            job.Control.NegativePrompt,
            job.Control.Seed,
            job.Control.Steps,
            job.Control.GuidanceScale),
        job.Outputs.OrderBy(output => output.Position).Select(Map).ToArray(),
        job.SafetyEvaluations.OrderBy(evaluation => evaluation.EvaluatedAt).Select(Map).ToArray());

    public static GenerationOutputResource Map(GenerationOutput output) => new(
        output.Id,
        output.Position,
        output.Uri,
        output.Sha256,
        output.Caption,
        output.Provenance,
        output.EvidenceKind.ToString(),
        output.IsReferenceOnly);

    private static SafetyEvaluationResource Map(SafetyEvaluation evaluation) => new(
        evaluation.Id,
        evaluation.Outcome.ToString(),
        evaluation.CriteriaVersion,
        evaluation.Finding,
        evaluation.Limitation,
        evaluation.EvaluatedAt);
}

using System.Globalization;
using GenerativeAI.Control.Domain.Auditing;
using GenerativeAI.Control.Domain.Conditioning;

namespace GenerativeAI.Control.Application.Conditioning;

public sealed class ConditionedGenerationCommandService(
    IConditionedGenerationRepository repository,
    IControlledReplaySelector replaySelector)
{
    private const string EvidenceBoundary = "This job records a controlled evidence replay. No model inference occurred, prompt alignment was not evaluated and the output must not be presented as generated media.";

    public async Task<CreateGenerationJobResult> CreateAsync(
        CreateGenerationJobCommand command,
        string idempotencyKey,
        string correlationId,
        CancellationToken cancellationToken)
    {
        var normalizedKey = idempotencyKey.Trim();
        if (normalizedKey.Length is < 8 or > 100)
        {
            throw new ConditionedGenerationException(
                "invalid_idempotency_key",
                "Idempotency key must contain between 8 and 100 characters.",
                "Idempotency-Key");
        }
        var normalizedCorrelationId = correlationId.Trim();
        if (normalizedCorrelationId.Length is < 1 or > 160)
        {
            throw new ConditionedGenerationException(
                "invalid_correlation_id",
                "Correlation identifier must contain between 1 and 160 characters.",
                "X-Correlation-ID");
        }
        var existing = await repository.FindJobByIdempotencyKeyAsync(normalizedKey, cancellationToken);
        if (existing is not null)
        {
            return new CreateGenerationJobResult(ConditionedGenerationMapper.Map(existing), true);
        }

        var adapters = await repository.ListAdaptersAsync(cancellationToken);
        var adapterSlug = command.AdapterSlug?.Trim().ToLowerInvariant() ?? string.Empty;
        var adapter = adapters.SingleOrDefault(item => item.Slug == adapterSlug);
        if (adapter is null || !adapter.IsEnabled)
        {
            throw new ConditionedGenerationException("adapter_not_available", "The selected adapter is not registered and enabled.", "adapterSlug");
        }

        var assets = await repository.ListConditionAssetsAsync(cancellationToken);
        var assetSlug = command.ConditionAssetSlug?.Trim().ToLowerInvariant() ?? string.Empty;
        var asset = assets.SingleOrDefault(item => item.Slug == assetSlug);
        if (asset is null)
        {
            throw new ConditionedGenerationException("condition_asset_not_found", "The selected condition asset is not registered.", "conditionAssetSlug");
        }

        GenerationControl control;
        try
        {
            control = new GenerationControl(command.Prompt, command.NegativePrompt, command.Seed, command.Steps, command.GuidanceScale);
        }
        catch (ArgumentException exception)
        {
            throw new ConditionedGenerationException(
                "invalid_generation_control",
                exception.Message,
                innerException: exception);
        }

        var now = DateTimeOffset.UtcNow;
        var job = new GenerationJob(
            Guid.NewGuid(),
            adapter,
            asset,
            control,
            normalizedKey,
            normalizedCorrelationId,
            1,
            now,
            EvidenceBoundary,
            "1.0");
        var selected = replaySelector.SelectRegisteredOutput(asset, command.Seed);
        var output = new GenerationOutput(
            Guid.NewGuid(),
            job.Id,
            1,
            selected.Uri,
            selected.Sha256,
            selected.Caption,
            selected.Provenance,
            OutputEvidenceKind.ControlledReferenceFixture,
            true);
        var evaluation = new SafetyEvaluation(
            Guid.NewGuid(),
            job.Id,
            SafetyEvaluationOutcome.ReviewRequired,
            "conditioned-evidence-policy/1.0",
            "The URI, hash, adapter and condition asset passed the registered evidence allowlists.",
            "No semantic media-safety model or prompt-alignment evaluator ran. Human review remains required.",
            now);
        job.CompleteControlledReplay(output, evaluation, now);
        var audit = new AuditEntry(
            Guid.NewGuid(),
            "portfolio-demo",
            "conditioned-generation.reference-replayed",
            nameof(GenerationJob),
            job.Id.ToString(),
            normalizedCorrelationId,
            now);
        await repository.AddJobAsync(job, audit, cancellationToken);
        return new CreateGenerationJobResult(ConditionedGenerationMapper.Map(job), false);
    }

    public async Task<OutputComparisonResource> CompareAsync(
        CreateOutputComparisonCommand command,
        CancellationToken cancellationToken)
    {
        if (command.LeftJobId == command.RightJobId)
        {
            throw new ConditionedGenerationException("comparison_requires_two_jobs", "Choose two different jobs to compare.");
        }

        var left = await repository.FindJobAsync(command.LeftJobId, cancellationToken);
        var right = await repository.FindJobAsync(command.RightJobId, cancellationToken);
        if (left is null || right is null)
        {
            throw new ConditionedGenerationException("comparison_job_not_found", "One or both comparison jobs were not found.");
        }

        var leftOutput = left.Outputs.OrderBy(output => output.Position).FirstOrDefault();
        var rightOutput = right.Outputs.OrderBy(output => output.Position).FirstOrDefault();
        if (leftOutput is null || rightOutput is null)
        {
            throw new ConditionedGenerationException("comparison_output_missing", "Both jobs require registered outputs.");
        }

        var differences = new List<ControlDifferenceResource>();
        AddDifference(differences, "Condition", left.ConditionAsset.Label, right.ConditionAsset.Label);
        AddDifference(differences, "Prompt", left.Control.Prompt, right.Control.Prompt);
        AddDifference(differences, "Negative prompt", left.Control.NegativePrompt, right.Control.NegativePrompt);
        AddDifference(differences, "Seed", left.Control.Seed.ToString(CultureInfo.InvariantCulture), right.Control.Seed.ToString(CultureInfo.InvariantCulture));
        AddDifference(differences, "Steps", left.Control.Steps.ToString(CultureInfo.InvariantCulture), right.Control.Steps.ToString(CultureInfo.InvariantCulture));
        AddDifference(differences, "Guidance", left.Control.GuidanceScale.ToString(CultureInfo.InvariantCulture), right.Control.GuidanceScale.ToString(CultureInfo.InvariantCulture));

        return new OutputComparisonResource(
            left.Id,
            right.Id,
            left.AdapterRegistrationId == right.AdapterRegistrationId,
            differences,
            ConditionedGenerationMapper.Map(leftOutput),
            ConditionedGenerationMapper.Map(rightOutput),
            "Differences describe controls and registered artifacts only. They do not establish causality, visual quality or model behavior.",
            "1.0");
    }

    private static void AddDifference(List<ControlDifferenceResource> differences, string field, string left, string right)
    {
        if (!string.Equals(left, right, StringComparison.Ordinal)) differences.Add(new ControlDifferenceResource(field, left, right));
    }
}

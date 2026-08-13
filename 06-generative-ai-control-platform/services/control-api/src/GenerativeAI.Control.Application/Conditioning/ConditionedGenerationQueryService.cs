namespace GenerativeAI.Control.Application.Conditioning;

public sealed class ConditionedGenerationQueryService(IConditionedGenerationRepository repository)
{
    public async Task<ConditionedGenerationSummaryResource> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var adapters = await repository.ListAdaptersAsync(cancellationToken);
        var assets = await repository.ListConditionAssetsAsync(cancellationToken);
        var jobs = await repository.ListJobsAsync(cancellationToken);
        return new ConditionedGenerationSummaryResource(
            adapters.Count,
            assets.Count,
            jobs.Count,
            jobs.Sum(job => job.Outputs.Count),
            jobs.Sum(job => job.SafetyEvaluations.Count),
            adapters.Select(adapter => adapter.ExecutionMode.ToString()).Distinct().SingleOrDefault() ?? string.Empty,
            "1.0");
    }

    public async Task<ConditionedGenerationCatalogResource> GetCatalogAsync(CancellationToken cancellationToken)
    {
        var adapters = await repository.ListAdaptersAsync(cancellationToken);
        var assets = await repository.ListConditionAssetsAsync(cancellationToken);
        return new ConditionedGenerationCatalogResource(
            adapters.Select(ConditionedGenerationMapper.Map).ToArray(),
            assets.Select(ConditionedGenerationMapper.Map).ToArray(),
            new GenerationControlResource(
                "Geometric structure guided by the registered condition",
                "blurred edges, unsupported detail",
                2407,
                28,
                6.5m),
            new GenerationControlLimitsResource(400, 400, 0, int.MaxValue, 1, 50, 0, 20),
            "The active adapter replays immutable reference evidence. It does not execute a diffusion model, interpret the prompt or prove condition alignment.",
            "1.0");
    }

    public async Task<IReadOnlyList<GenerationJobResource>> ListJobsAsync(CancellationToken cancellationToken)
    {
        var jobs = await repository.ListJobsAsync(cancellationToken);
        return jobs.Select(ConditionedGenerationMapper.Map).ToArray();
    }

    public async Task<GenerationJobResource?> FindJobAsync(Guid id, CancellationToken cancellationToken)
    {
        var job = await repository.FindJobAsync(id, cancellationToken);
        return job is null ? null : ConditionedGenerationMapper.Map(job);
    }
}

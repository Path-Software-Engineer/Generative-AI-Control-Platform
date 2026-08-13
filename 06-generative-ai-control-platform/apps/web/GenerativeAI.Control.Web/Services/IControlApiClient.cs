namespace GenerativeAI.Control.Web.Services;

public interface IControlApiClient
{
    Task<CatalogSummaryResource> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ModelFamilyResource>> ListFamiliesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ModelNoteResource>> ListNotesAsync(string? family = null, string? query = null, CancellationToken cancellationToken = default);
    Task<ModelNoteResource?> FindNoteAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SafetyNoteResource>> ListSafetyNotesAsync(CancellationToken cancellationToken = default);
    Task<GanProgressSummaryResource> GetGanProgressSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GanConceptCardResource>> ListGanConceptCardsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GanTrainingRunSummaryResource>> ListGanTrainingRunsAsync(CancellationToken cancellationToken = default);
    Task<GanTrainingRunResource?> FindGanTrainingRunAsync(string slug, CancellationToken cancellationToken = default);
    Task<ConditionedGenerationSummaryResource> GetConditionedGenerationSummaryAsync(CancellationToken cancellationToken = default);
    Task<ConditionedGenerationCatalogResource> GetConditionedGenerationCatalogAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GenerationJobResource>> ListConditionedGenerationJobsAsync(CancellationToken cancellationToken = default);
    Task<GenerationJobResource> CreateConditionedGenerationJobAsync(CreateGenerationJobRequest request, string idempotencyKey, CancellationToken cancellationToken = default);
    Task<OutputComparisonResource> CompareConditionedGenerationOutputsAsync(CreateOutputComparisonRequest request, CancellationToken cancellationToken = default);
}

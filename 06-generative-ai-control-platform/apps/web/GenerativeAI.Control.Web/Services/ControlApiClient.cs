using System.Net;
using System.Net.Http.Json;

namespace GenerativeAI.Control.Web.Services;

public sealed class ControlApiClient(HttpClient httpClient) : IControlApiClient
{
    public Task<CatalogSummaryResource> GetSummaryAsync(CancellationToken cancellationToken = default) =>
        GetRequiredAsync<CatalogSummaryResource>("/api/v1/catalog-summary", cancellationToken);

    public Task<IReadOnlyList<ModelFamilyResource>> ListFamiliesAsync(CancellationToken cancellationToken = default) =>
        GetRequiredAsync<IReadOnlyList<ModelFamilyResource>>("/api/v1/model-families", cancellationToken);

    public Task<IReadOnlyList<SafetyNoteResource>> ListSafetyNotesAsync(CancellationToken cancellationToken = default) =>
        GetRequiredAsync<IReadOnlyList<SafetyNoteResource>>("/api/v1/safety-notes", cancellationToken);

    public Task<GanProgressSummaryResource> GetGanProgressSummaryAsync(CancellationToken cancellationToken = default) =>
        GetRequiredAsync<GanProgressSummaryResource>("/api/v1/gan-progress/summary", cancellationToken);

    public Task<IReadOnlyList<GanConceptCardResource>> ListGanConceptCardsAsync(CancellationToken cancellationToken = default) =>
        GetRequiredAsync<IReadOnlyList<GanConceptCardResource>>("/api/v1/gan-progress/concepts", cancellationToken);

    public Task<IReadOnlyList<GanTrainingRunSummaryResource>> ListGanTrainingRunsAsync(CancellationToken cancellationToken = default) =>
        GetRequiredAsync<IReadOnlyList<GanTrainingRunSummaryResource>>("/api/v1/gan-progress/runs", cancellationToken);

    public Task<ConditionedGenerationSummaryResource> GetConditionedGenerationSummaryAsync(CancellationToken cancellationToken = default) =>
        GetRequiredAsync<ConditionedGenerationSummaryResource>("/api/v1/conditioned-generation/summary", cancellationToken);

    public Task<ConditionedGenerationCatalogResource> GetConditionedGenerationCatalogAsync(CancellationToken cancellationToken = default) =>
        GetRequiredAsync<ConditionedGenerationCatalogResource>("/api/v1/conditioned-generation/catalog", cancellationToken);

    public Task<IReadOnlyList<GenerationJobResource>> ListConditionedGenerationJobsAsync(CancellationToken cancellationToken = default) =>
        GetRequiredAsync<IReadOnlyList<GenerationJobResource>>("/api/v1/conditioned-generation/jobs", cancellationToken);

    public async Task<GenerationJobResource> CreateConditionedGenerationJobAsync(
        CreateGenerationJobRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, "/api/v1/conditioned-generation/jobs")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("Idempotency-Key", idempotencyKey);
        message.Headers.Add("X-Correlation-ID", $"web-{Guid.NewGuid():N}");
        using var response = await httpClient.SendAsync(message, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GenerationJobResource>(cancellationToken)
            ?? throw new InvalidOperationException("The API returned an empty generation job resource.");
    }

    public async Task<OutputComparisonResource> CompareConditionedGenerationOutputsAsync(
        CreateOutputComparisonRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "/api/v1/conditioned-generation/comparisons",
            request,
            cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<OutputComparisonResource>(cancellationToken)
            ?? throw new InvalidOperationException("The API returned an empty output comparison resource.");
    }

    public async Task<IReadOnlyList<ModelNoteResource>> ListNotesAsync(
        string? family = null,
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = new List<string>();
        if (!string.IsNullOrWhiteSpace(family)) parameters.Add($"family={Uri.EscapeDataString(family)}");
        if (!string.IsNullOrWhiteSpace(query)) parameters.Add($"query={Uri.EscapeDataString(query)}");
        var suffix = parameters.Count == 0 ? string.Empty : $"?{string.Join('&', parameters)}";
        return await GetRequiredAsync<IReadOnlyList<ModelNoteResource>>($"/api/v1/model-notes{suffix}", cancellationToken);
    }

    public async Task<ModelNoteResource?> FindNoteAsync(string slug, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"/api/v1/model-notes/{Uri.EscapeDataString(slug)}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ModelNoteResource>(cancellationToken);
    }

    public async Task<GanTrainingRunResource?> FindGanTrainingRunAsync(string slug, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"/api/v1/gan-progress/runs/{Uri.EscapeDataString(slug)}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GanTrainingRunResource>(cancellationToken);
    }

    private async Task<T> GetRequiredAsync<T>(string uri, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
            ?? throw new InvalidOperationException($"The API returned an empty resource for {uri}.");
    }
}

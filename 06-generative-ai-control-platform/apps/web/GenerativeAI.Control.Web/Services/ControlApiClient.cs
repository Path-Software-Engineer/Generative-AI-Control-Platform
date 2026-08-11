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

    private async Task<T> GetRequiredAsync<T>(string uri, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
            ?? throw new InvalidOperationException($"The API returned an empty resource for {uri}.");
    }
}

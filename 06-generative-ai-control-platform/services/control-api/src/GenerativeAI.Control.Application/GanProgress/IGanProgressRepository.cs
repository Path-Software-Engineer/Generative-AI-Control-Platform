using GenerativeAI.Control.Domain.GanProgress;

namespace GenerativeAI.Control.Application.GanProgress;

public interface IGanProgressRepository
{
    Task<IReadOnlyList<GanConceptCard>> ListConceptCardsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<GanTrainingRun>> ListRunsAsync(CancellationToken cancellationToken);
    Task<GanTrainingRun?> FindRunAsync(string slug, CancellationToken cancellationToken);
}

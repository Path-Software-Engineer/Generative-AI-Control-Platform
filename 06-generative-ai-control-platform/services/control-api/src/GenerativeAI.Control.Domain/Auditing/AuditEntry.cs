namespace GenerativeAI.Control.Domain.Auditing;

public sealed class AuditEntry
{
    private AuditEntry() { }

    public AuditEntry(Guid id, string actor, string action, string resourceType, string resourceId, string correlationId, DateTimeOffset occurredAt)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Actor = actor.Trim();
        Action = action.Trim();
        ResourceType = resourceType.Trim();
        ResourceId = resourceId.Trim();
        CorrelationId = correlationId.Trim();
        OccurredAt = occurredAt.ToUniversalTime();
    }

    public Guid Id { get; private set; }
    public string Actor { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;
    public string ResourceType { get; private set; } = string.Empty;
    public string ResourceId { get; private set; } = string.Empty;
    public string CorrelationId { get; private set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; private set; }
}

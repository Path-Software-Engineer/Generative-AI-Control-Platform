namespace GenerativeAI.Control.Domain.Catalog;

public sealed class ModelNoteStage
{
    private ModelNoteStage() { }

    public ModelNoteStage(Guid id, Guid modelNoteId, int position, string label, string description)
    {
        if (id == Guid.Empty || modelNoteId == Guid.Empty) throw new ArgumentException("Stage identifiers are required.");
        ArgumentOutOfRangeException.ThrowIfLessThan(position, 1);
        if (string.IsNullOrWhiteSpace(label)) throw new ArgumentException("A stage label is required.", nameof(label));

        Id = id;
        ModelNoteId = modelNoteId;
        Position = position;
        Label = label.Trim();
        Description = description.Trim();
    }

    public Guid Id { get; private set; }
    public Guid ModelNoteId { get; private set; }
    public ModelNote? ModelNote { get; private set; }
    public int Position { get; private set; }
    public string Label { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
}

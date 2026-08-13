namespace GenerativeAI.Control.Application.Conditioning;

public sealed class ConditionedGenerationException(
    string code,
    string message,
    string? field = null,
    Exception? innerException = null)
    : InvalidOperationException(message, innerException)
{
    public string Code { get; } = code;
    public string? Field { get; } = field;
}

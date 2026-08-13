namespace GenerativeAI.Control.Domain.Conditioning;

public sealed class GenerationControl
{
    private GenerationControl() { }

    public GenerationControl(string prompt, string negativePrompt, long seed, int steps, decimal guidanceScale)
    {
        if (string.IsNullOrWhiteSpace(prompt) || prompt.Trim().Length is < 3 or > 400)
        {
            throw new ArgumentException("Prompt must contain between 3 and 400 characters.", nameof(prompt));
        }
        negativePrompt ??= string.Empty;
        if (negativePrompt.Trim().Length > 400)
        {
            throw new ArgumentException("Negative prompt cannot exceed 400 characters.", nameof(negativePrompt));
        }
        if (seed is < 0 or > int.MaxValue) throw new ArgumentOutOfRangeException(nameof(seed));
        if (steps is < 1 or > 50) throw new ArgumentOutOfRangeException(nameof(steps));
        if (guidanceScale is < 0 or > 20) throw new ArgumentOutOfRangeException(nameof(guidanceScale));

        Prompt = prompt.Trim();
        NegativePrompt = negativePrompt.Trim();
        Seed = seed;
        Steps = steps;
        GuidanceScale = guidanceScale;
    }

    public string Prompt { get; private set; } = string.Empty;
    public string NegativePrompt { get; private set; } = string.Empty;
    public long Seed { get; private set; }
    public int Steps { get; private set; }
    public decimal GuidanceScale { get; private set; }
}

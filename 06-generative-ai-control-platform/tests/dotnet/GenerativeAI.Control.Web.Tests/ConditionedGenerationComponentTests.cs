using GenerativeAI.Control.Web.Components;
using GenerativeAI.Control.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GenerativeAI.Control.Web.Tests;

public sealed class ConditionedGenerationComponentTests
{
    [Fact]
    public async Task OutputCardMarksTheArtifactAsAReferenceReplay()
    {
        var output = new GenerationOutputResource(
            Guid.NewGuid(), 1, "/evidence/conditioned/output-edge-arch.svg", new string('a', 64),
            "Registered output", "Repository-authored fixture", "ControlledReferenceFixture", true);

        var markup = await RenderAsync<GenerationOutputCard>(new()
        {
            [nameof(GenerationOutputCard.Output)] = output
        });

        Assert.Contains("Reference replay", markup, StringComparison.Ordinal);
        Assert.Contains("sha256:aaaaaaaaaaaa", markup, StringComparison.Ordinal);
        Assert.Contains("Repository-authored fixture", markup, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ManifestCardKeepsControlsAndEvidenceBoundaryTogether()
    {
        var job = CreateJobResource();

        var markup = await RenderAsync<ControlManifestCard>(new()
        {
            [nameof(ControlManifestCard.Job)] = job
        });

        Assert.Contains("Reproducibility package", markup, StringComparison.Ordinal);
        Assert.Contains("controlled-evidence-replay-v1", markup, StringComparison.Ordinal);
        Assert.Contains("No model inference occurred", markup, StringComparison.Ordinal);
    }

    private static GenerationJobResource CreateJobResource() => new(
        Guid.NewGuid(), "Succeeded", 1, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow, "correlation",
        "No model inference occurred.", "1.0",
        new(Guid.NewGuid(), "controlled-evidence-replay-v1", "Controlled replay",
            "ControlledEvidenceReplay", "reference-fixture/1.0", "policy/1.0", "manifest.json", "Boundary"),
        new(Guid.NewGuid(), "edge-arch", "Edge arch", "EdgeMap", "/evidence/conditioned/condition-edge-arch.svg",
            new string('b', 64), "Repository fixture", "1.0", 960, 540),
        new("A governed reference", string.Empty, 7, 24, 5.5m),
        [],
        []);

    private static async Task<string> RenderAsync<TComponent>(Dictionary<string, object?> parameters)
        where TComponent : IComponent
    {
        await using var renderer = new HtmlRenderer(new ServiceCollection().BuildServiceProvider(), NullLoggerFactory.Instance);
        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var output = await renderer.RenderComponentAsync<TComponent>(ParameterView.FromDictionary(parameters));
            return output.ToHtmlString();
        });
    }
}

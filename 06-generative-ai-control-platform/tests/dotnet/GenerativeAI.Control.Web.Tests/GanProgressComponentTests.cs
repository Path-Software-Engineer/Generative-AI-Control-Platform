using GenerativeAI.Control.Web.Components;
using GenerativeAI.Control.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GenerativeAI.Control.Web.Tests;

public sealed class GanProgressComponentTests
{
    [Fact]
    public async Task SampleCardLabelsReferenceEvidenceAndHash()
    {
        var snapshot = new GanEpochSnapshotResource(
            15,
            "/evidence/gan/epoch-015.svg",
            new string('a', 64),
            "Diversity review",
            "Repeated and distinct modes.",
            true);

        var markup = await RenderAsync<GanSampleCard>(new Dictionary<string, object?>
        {
            [nameof(GanSampleCard.Snapshot)] = snapshot
        });

        Assert.Contains("Reference fixture", markup, StringComparison.Ordinal);
        Assert.Contains("not model output", markup, StringComparison.Ordinal);
        Assert.Contains("sha256:aaaaaaaaaaaa", markup, StringComparison.Ordinal);
    }

    [Fact]
    public async Task FailureCardSeparatesSignalEvidenceAndResponse()
    {
        var failure = new GanFailureModeResource(
            "mode-collapse", "Mode collapse", "Repeated outputs", "Illustrated fixture", "Review diversity", "High", true);

        var markup = await RenderAsync<GanFailureCard>(new Dictionary<string, object?>
        {
            [nameof(GanFailureCard.Failure)] = failure
        });

        Assert.Contains("Signal", markup, StringComparison.Ordinal);
        Assert.Contains("Evidence", markup, StringComparison.Ordinal);
        Assert.Contains("Review response", markup, StringComparison.Ordinal);
    }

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

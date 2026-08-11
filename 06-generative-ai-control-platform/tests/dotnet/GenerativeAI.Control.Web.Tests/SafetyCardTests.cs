using GenerativeAI.Control.Web.Components;
using GenerativeAI.Control.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GenerativeAI.Control.Web.Tests;

public sealed class SafetyCardTests
{
    [Fact]
    public async Task CardKeepsRiskControlAndRemainingBoundaryVisible()
    {
        var note = new SafetyNoteResource(
            Guid.NewGuid(),
            "conditioning",
            "Conditioning is guidance",
            "The condition can be ignored.",
            "Preserve provenance.",
            "No guarantee remains possible.",
            "High",
            "1.0");

        await using var renderer = new HtmlRenderer(new ServiceCollection().BuildServiceProvider(), NullLoggerFactory.Instance);
        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var output = await renderer.RenderComponentAsync<SafetyCard>(ParameterView.FromDictionary(
                new Dictionary<string, object?> { [nameof(SafetyCard.Note)] = note }));
            return output.ToHtmlString();
        });

        Assert.Contains("Risk", markup, StringComparison.Ordinal);
        Assert.Contains("Control", markup, StringComparison.Ordinal);
        Assert.Contains("Remaining boundary", markup, StringComparison.Ordinal);
    }
}

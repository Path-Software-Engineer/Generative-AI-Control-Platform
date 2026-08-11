using GenerativeAI.Control.Web.Components;
using GenerativeAI.Control.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GenerativeAI.Control.Web.Tests;

public sealed class FamilyCardTests
{
    [Fact]
    public async Task CardExposesMechanismVersionAndDeepLink()
    {
        var family = new ModelFamilyResource(
            Guid.NewGuid(),
            "vae",
            "Variational Autoencoder",
            "A structured latent distribution.",
            "Encode, sample and decode.",
            "#72d6c9",
            1,
            "1.0",
            DateTimeOffset.UtcNow,
            1);

        await using var renderer = new HtmlRenderer(new ServiceCollection().BuildServiceProvider(), NullLoggerFactory.Instance);
        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var output = await renderer.RenderComponentAsync<FamilyCard>(ParameterView.FromDictionary(
                new Dictionary<string, object?> { [nameof(FamilyCard.Family)] = family }));
            return output.ToHtmlString();
        });

        Assert.Contains("Encode, sample and decode", markup, StringComparison.Ordinal);
        Assert.Contains("href=\"/notes?family=vae\"", markup, StringComparison.Ordinal);
        Assert.Contains("v1.0", markup, StringComparison.Ordinal);
    }
}

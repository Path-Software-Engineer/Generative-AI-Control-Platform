using System.Security.Cryptography;

namespace GenerativeAI.Control.Web.Services;

public sealed class CloudFrontPayloadHashHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Content is not null)
        {
            var originalContent = request.Content;
            var payload = await originalContent.ReadAsByteArrayAsync(cancellationToken);
            var replacement = new ByteArrayContent(payload);
            foreach (var header in originalContent.Headers)
            {
                replacement.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
            request.Content = replacement;
            request.Headers.TryAddWithoutValidation(
                "x-amz-content-sha256",
                Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant());
        }

        return await base.SendAsync(request, cancellationToken);
    }
}

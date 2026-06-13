using System.Net;

namespace RegionOS.Services.Ai;

public abstract class AiProviderBase : IAiProvider
{
    protected readonly HttpClient Http;
    private const int MaxAttempts = 4;

    public abstract string ProviderName { get; }

    protected AiProviderBase(IHttpClientFactory factory)
    {
        Http = factory.CreateClient();
    }

    protected abstract HttpRequestMessage BuildRequest(string systemPrompt, string userPrompt);
    protected abstract string ParseContent(string responseJson);

    public async Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        for (int attempt = 0; attempt < MaxAttempts; attempt++)
        {
            using var request = BuildRequest(systemPrompt, userPrompt);
            var response = await Http.SendAsync(request, ct);

            if (response.StatusCode == HttpStatusCode.TooManyRequests && attempt < MaxAttempts - 1)
            {
                // Respeta el header Retry-After si existe, si no usa backoff exponencial
                var retryAfter = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(Math.Pow(2, attempt + 1));
                await Task.Delay(retryAfter, ct);
                continue;
            }

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(ct);
            return ParseContent(json);
        }

        throw new InvalidOperationException($"[{ProviderName}] Se agotaron los reintentos por rate limit (429).");
    }
}

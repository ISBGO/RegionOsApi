using System.Text;
using System.Text.Json;

namespace RegionOS.Services.Ai;

public class ClaudeProvider : AiProviderBase
{
    private readonly string _apiKey;
    private readonly string _model;
    private const string AnthropicVersion = "2023-06-01";

    public override string ProviderName => "Claude";

    public ClaudeProvider(IHttpClientFactory factory, IConfiguration config) : base(factory)
    {
        _apiKey = config["AI:Claude:ApiKey"] ?? throw new InvalidOperationException("AI:Claude:ApiKey no configurado.");
        _model = config["AI:Claude:Model"] ?? "claude-haiku-4-5-20251001";
    }

    protected override HttpRequestMessage BuildRequest(string systemPrompt, string userPrompt)
    {
        var body = new
        {
            model = _model,
            max_tokens = 4096,
            system = systemPrompt,
            messages = new[]
            {
                new { role = "user", content = userPrompt }
            }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages")
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
        request.Headers.Add("x-api-key", _apiKey);
        request.Headers.Add("anthropic-version", AnthropicVersion);
        return request;
    }

    protected override string ParseContent(string responseJson)
    {
        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString() ?? string.Empty;
    }
}

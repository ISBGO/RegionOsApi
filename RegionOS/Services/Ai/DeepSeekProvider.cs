using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RegionOS.Services.Ai;

public class DeepSeekProvider : AiProviderBase
{
    private readonly string _apiKey;
    private readonly string _model;

    public override string ProviderName => "DeepSeek";

    public DeepSeekProvider(IHttpClientFactory factory, IConfiguration config) : base(factory)
    {
        _apiKey = config["AI:DeepSeek:ApiKey"] ?? throw new InvalidOperationException("AI:DeepSeek:ApiKey no configurado.");
        _model = config["AI:DeepSeek:Model"] ?? "deepseek-chat";
    }

    protected override HttpRequestMessage BuildRequest(string systemPrompt, string userPrompt)
    {
        var body = new
        {
            model = _model,
            response_format = new { type = "json_object" },
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user",   content = userPrompt }
            }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.deepseek.com/chat/completions")
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        return request;
    }

    protected override string ParseContent(string responseJson)
    {
        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }
}

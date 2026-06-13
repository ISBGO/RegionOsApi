using System.Text;
using System.Text.Json;

namespace RegionOS.Services.Ai;

public class GeminiProvider : AiProviderBase
{
    private readonly string _apiKey;
    private readonly string _model;

    public override string ProviderName => "Gemini";

    public GeminiProvider(IHttpClientFactory factory, IConfiguration config) : base(factory)
    {
        _apiKey = config["AI:Gemini:ApiKey"] ?? throw new InvalidOperationException("AI:Gemini:ApiKey no configurado.");
        _model = config["AI:Gemini:Model"] ?? "gemini-1.5-flash";
    }

    protected override HttpRequestMessage BuildRequest(string systemPrompt, string userPrompt)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

        var body = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = systemPrompt } }
            },
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = userPrompt } }
                }
            },
            generationConfig = new
            {
                response_mime_type = "application/json"
            }
        };

        return new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
    }

    protected override string ParseContent(string responseJson)
    {
        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? string.Empty;
    }
}

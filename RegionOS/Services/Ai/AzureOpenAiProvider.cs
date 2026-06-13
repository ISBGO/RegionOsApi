using System.Text;
using System.Text.Json;

namespace RegionOS.Services.Ai;

public class AzureOpenAiProvider : AiProviderBase
{
    private readonly string _apiKey;
    private readonly string _endpoint;
    private readonly string _deployment;
    private const string ApiVersion = "2024-02-01";

    public override string ProviderName => "AzureOpenAI";

    public AzureOpenAiProvider(IHttpClientFactory factory, IConfiguration config) : base(factory)
    {
        _apiKey = config["AI:AzureOpenAI:ApiKey"] ?? throw new InvalidOperationException("AI:AzureOpenAI:ApiKey no configurado.");
        _endpoint = config["AI:AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("AI:AzureOpenAI:Endpoint no configurado.");
        _deployment = config["AI:AzureOpenAI:DeploymentName"] ?? throw new InvalidOperationException("AI:AzureOpenAI:DeploymentName no configurado.");
    }

    protected override HttpRequestMessage BuildRequest(string systemPrompt, string userPrompt)
    {
        var url = $"{_endpoint.TrimEnd('/')}/openai/deployments/{_deployment}/chat/completions?api-version={ApiVersion}";

        var body = new
        {
            response_format = new { type = "json_object" },
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user",   content = userPrompt }
            }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
        request.Headers.Add("api-key", _apiKey);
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

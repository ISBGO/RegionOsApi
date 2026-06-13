namespace RegionOS.Services.Ai;

public interface IAiProviderFactory
{
    IAiProvider GetProvider();
}

public class AiProviderFactory : IAiProviderFactory
{
    private readonly IServiceProvider _services;
    private readonly string _providerName;

    public AiProviderFactory(IServiceProvider services, IConfiguration config)
    {
        _services = services;
        _providerName = config["AI:Provider"] ?? "OpenAI";
    }

    public IAiProvider GetProvider() => _providerName.ToLowerInvariant() switch
    {
        "openai"       => _services.GetRequiredService<OpenAiProvider>(),
        "azureopenai"  => _services.GetRequiredService<AzureOpenAiProvider>(),
        "gemini"       => _services.GetRequiredService<GeminiProvider>(),
        "claude"       => _services.GetRequiredService<ClaudeProvider>(),
        "deepseek"     => _services.GetRequiredService<DeepSeekProvider>(),
        _ => throw new InvalidOperationException($"Proveedor de IA '{_providerName}' no soportado. Opciones: OpenAI, AzureOpenAI, Gemini, Claude, DeepSeek.")
    };
}

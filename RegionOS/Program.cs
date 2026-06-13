using RegionOS.Services;
using RegionOS.Services.Ai;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:4173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpClient();

// Data
builder.Services.AddSingleton<IRegionDataService, RegionDataService>();

// AI providers
builder.Services.AddTransient<OpenAiProvider>();
builder.Services.AddTransient<AzureOpenAiProvider>();
builder.Services.AddTransient<GeminiProvider>();
builder.Services.AddTransient<ClaudeProvider>();
builder.Services.AddTransient<DeepSeekProvider>();
builder.Services.AddTransient<IAiProviderFactory, AiProviderFactory>();

// Services
builder.Services.AddTransient<IProjectGenerationService, ProjectGenerationService>();
builder.Services.AddTransient<IRegionAiRecommendService, RegionAiRecommendService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

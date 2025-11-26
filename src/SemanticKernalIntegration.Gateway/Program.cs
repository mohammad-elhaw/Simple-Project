using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

var apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
var endpoint = Environment.GetEnvironmentVariable("OPENROUTER_ENDPOINT") 
    ?? "https://openrouter.ai/api/v1";


builder.Logging.AddConsole();

builder.Services.AddSingleton<Kernel>(sp =>
{
    var config = builder.Configuration.GetSection("OpenRouter");

    return Kernel.CreateBuilder()
        .AddOpenAIChatCompletion(
            modelId: config["Model"]!,
            apiKey: apiKey,
            endpoint: new Uri(endpoint)
        )
        .Build();
});

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opts =>
    {
        opts.SuppressModelStateInvalidFilter = true;
    })
    .AddApplicationPart(typeof(SemanticKernalIntegration.API.AssemblyReference).Assembly);

var app = builder.Build();

app.MapControllers();

await app.RunAsync();

using Babbi.ApiService.AppData;
using Babbi.ApiService.Auth;
using Babbi.ApiService.Configuration;
using Babbi.ApiService.Endpoints;
using Babbi.ApiService.Middleware;
using Babbi.ApiService.Services;
using Babbi.ApiService.Storage;

var builder = WebApplication.CreateBuilder(args);

// Add Aspire service defaults (health, logging, telemetry)
builder.AddServiceDefaults();

// Add ProblemDetails for consistent error responses
builder.Services.AddBabbiProblemDetails();

// Bind configuration options
builder.Services.Configure<AzureSpeechOptions>(builder.Configuration.GetSection(AzureSpeechOptions.SectionName));
builder.Services.Configure<FoundryOptions>(builder.Configuration.GetSection(FoundryOptions.SectionName));

// Add storage (will fail with clear message if not configured)
builder.Services.AddSingleton<TableStorageClientFactory>();

// Add app data loader
builder.Services.AddSingleton<AppDataLoader>();

// Add demo auth (Phase 0)
builder.Services.AddDemoAuth();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

// Add in-memory conversation store (Phase 0)
builder.Services.AddSingleton<InMemoryConversationStore>();

// Add Table Storage repositories
builder.Services.AddScoped<UserProfileRepository>();
builder.Services.AddScoped<ConversationSessionRepository>();
builder.Services.AddScoped<ConversationTurnRepository>();
builder.Services.AddScoped<ProgressRepository>();

// Add services
builder.Services.AddScoped<ProgressService>();
builder.Services.AddScoped<BabbiResponseComposer>();
builder.Services.AddScoped<GameEvaluationService>();

var app = builder.Build();

// Map Aspire default endpoints (health, etc.)
app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseBabbiExceptionHandler();
}

app.UseHttpsRedirection();

// Use demo auth middleware
app.UseDemoAuth();

// Required for endpoints with authorization metadata
app.UseAuthorization();

// Health check endpoint
app.MapGet("/api/health", () => Results.Ok(new { status = "healthy" }))
    .WithName("Health")
    .WithTags("health");

// Map API endpoints
app.MapDemoLoginEndpoints();
app.MapProfileEndpoints();
app.MapAvatarEndpoints();
app.MapScenarioEndpoints();
app.MapSessionEndpoints();
app.MapTurnEndpoints();
app.MapProgressEndpoints();
app.MapGameEndpoints();

app.Run();

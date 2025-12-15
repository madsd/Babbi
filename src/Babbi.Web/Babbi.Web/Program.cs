using Babbi.Web.Client.Pages;
using Babbi.Web.Components;
using Babbi.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Aspire service defaults (health, logging, telemetry)
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// Add session state (scoped to handle per-user state)
builder.Services.AddScoped<SessionState>();

// Add Azure Speech configuration and services
builder.Services.Configure<AzureSpeechOptions>(
    builder.Configuration.GetSection(AzureSpeechOptions.SectionName));
builder.Services.AddScoped<AzureSpeechService>();
builder.Services.AddScoped<SpeechInterop>();

// Add Babbi API client with service discovery
builder.Services.AddHttpClient<BabbiApiClient>(client =>
{
    // Use Aspire service discovery to resolve the API service
    client.BaseAddress = new Uri("https+http://apiservice");
});

var app = builder.Build();

// Map Aspire default endpoints (health, etc.)
app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Babbi.Web.Client._Imports).Assembly);

app.Run();

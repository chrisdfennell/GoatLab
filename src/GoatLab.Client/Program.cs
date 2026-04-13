using GoatLab.Client;
using GoatLab.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// HttpClient pointing back to the host (Server project)
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// MudBlazor
builder.Services.AddMudServices();

// API Services
builder.Services.AddScoped<ApiService>();
builder.Services.AddScoped<GoatService>();
builder.Services.AddScoped<HealthService>();
builder.Services.AddScoped<BreedingService>();
builder.Services.AddScoped<MilkService>();
builder.Services.AddScoped<SalesService>();
builder.Services.AddScoped<FinanceService>();
builder.Services.AddScoped<PastureService>();
builder.Services.AddScoped<CalendarService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<CareGuideService>();
builder.Services.AddScoped<ToolsService>();
builder.Services.AddScoped<LeafletService>();
builder.Services.AddScoped<GoogleMapsService>();
builder.Services.AddScoped<SettingsService>();
builder.Services.AddScoped<BarnService>();
builder.Services.AddScoped<VoiceService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<WeatherService>();
builder.Services.AddScoped<PwaService>();
builder.Services.AddScoped<ShowService>();
builder.Services.AddScoped<OfflineQueueService>();
builder.Services.AddScoped<PurchaseService>();
builder.Services.AddScoped<ProtocolService>();

await builder.Build().RunAsync();

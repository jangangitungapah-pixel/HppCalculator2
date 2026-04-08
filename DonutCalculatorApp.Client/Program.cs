using DonutCalculatorApp.Client;
using DonutCalculatorApp.Client.Configurations;
using DonutCalculatorApp.Client.Extensions;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Options;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection(AppSettings.SectionName));

builder.Services.AddApplicationServices();

var host = builder.Build();

var appSettings = host.Services.GetRequiredService<IOptions<AppSettings>>().Value;
AppSettings.Validate(appSettings);

await host.RunAsync();

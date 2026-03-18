using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SupportHoursAnalytics.Application.Abstractions.Services;
using SupportHoursAnalytics.Application.DTOs;
using SupportHoursAnalytics.Application.Services;
using SupportHoursAnalytics.Infrastructure.DependencyInjection;

var settings = new HostApplicationBuilderSettings
{
  Args = args,
  ContentRootPath = AppContext.BaseDirectory
};

var builder = Host.CreateApplicationBuilder(settings);

builder.Services.Configure<SupportSourceOptions>(
    "Source",
    builder.Configuration.GetSection("Source"));

builder.Services.Configure<AnalyticsOptions>(
    builder.Configuration.GetSection("Analytics"));

builder.Services.AddInfrastructure();
builder.Services.AddScoped<IAnalyticsRunner, AnalyticsRunner>();

using var host = builder.Build();
using var scope = host.Services.CreateScope();

var runner = scope.ServiceProvider.GetRequiredService<IAnalyticsRunner>();
await runner.RunAsync();

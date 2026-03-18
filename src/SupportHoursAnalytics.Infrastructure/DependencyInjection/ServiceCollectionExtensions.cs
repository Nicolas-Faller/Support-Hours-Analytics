using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using SupportHoursAnalytics.Application.Abstractions.Clients;
using SupportHoursAnalytics.Application.Abstractions.Services;
using SupportHoursAnalytics.Infrastructure.Clients;
using SupportHoursAnalytics.Infrastructure.Exports.Excel;

namespace SupportHoursAnalytics.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services)
  {
    services.AddHttpClient<ISupportHoursDataClient, SupportHoursDataClient>(client =>
    {
      client.Timeout = TimeSpan.FromSeconds(60);
      client.DefaultRequestHeaders.Accept.Clear();
      client.DefaultRequestHeaders.Accept.Add(
              new MediaTypeWithQualityHeaderValue("application/json"));
    });

    services.AddScoped<ISupportHoursExcelExporter, SupportHoursExcelExporter>();

    return services;
  }
}

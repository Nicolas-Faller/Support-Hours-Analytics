namespace SupportHoursAnalytics.Application.Abstractions.Services;

public interface IAnalyticsRunner
{
  Task RunAsync(CancellationToken cancellationToken = default);
}

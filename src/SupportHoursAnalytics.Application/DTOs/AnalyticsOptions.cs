namespace SupportHoursAnalytics.Application.DTOs;

public sealed class AnalyticsOptions
{
  public string? ClientNameFilter { get; init; }
  public string? AnalystNameFilter { get; init; }
  public DateTime? StartDateUtc { get; init; }
  public DateTime? EndDateUtc { get; init; }
  public bool IncludeOnlyBillable { get; init; }
  public string ExportFileNamePrefix { get; init; } = "support-hours-report";
}

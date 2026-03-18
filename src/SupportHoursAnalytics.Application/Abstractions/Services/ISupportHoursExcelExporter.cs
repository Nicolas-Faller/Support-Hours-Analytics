using SupportHoursAnalytics.Domain.Entities;
using SupportHoursAnalytics.Domain.ValueObjects;

namespace SupportHoursAnalytics.Application.Abstractions.Services;

public interface ISupportHoursExcelExporter
{
  Task<string> ExportAsync(
      IReadOnlyList<SupportHourEntry> entries,
      SupportHoursSummary summary,
      string fileNamePrefix,
      CancellationToken cancellationToken = default);
}

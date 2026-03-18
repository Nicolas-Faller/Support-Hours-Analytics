using SupportHoursAnalytics.Application.DTOs;
using SupportHoursAnalytics.Domain.Entities;

namespace SupportHoursAnalytics.Application.Abstractions.Clients;

public interface ISupportHoursDataClient
{
  Task<string> AuthenticateAsync(
      SupportSourceOptions options,
      CancellationToken cancellationToken = default);

  Task<IReadOnlyList<SupportHourEntry>> GetEntriesAsync(
      SupportSourceOptions options,
      string authToken,
      string? clientNameFilter,
      string? analystNameFilter,
      DateTime? startDateUtc,
      DateTime? endDateUtc,
      bool includeOnlyBillable,
      CancellationToken cancellationToken = default);
}

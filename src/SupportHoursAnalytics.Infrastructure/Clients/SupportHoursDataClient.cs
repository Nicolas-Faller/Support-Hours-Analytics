using Microsoft.Extensions.Logging;
using SupportHoursAnalytics.Application.Abstractions.Clients;
using SupportHoursAnalytics.Application.DTOs;
using SupportHoursAnalytics.Domain.Entities;

namespace SupportHoursAnalytics.Infrastructure.Clients;

public class SupportHoursDataClient : ISupportHoursDataClient
{
  private readonly HttpClient _httpClient;
  private readonly ILogger<SupportHoursDataClient> _logger;

  public SupportHoursDataClient(
      HttpClient httpClient,
      ILogger<SupportHoursDataClient> logger)
  {
    _httpClient = httpClient;
    _logger = logger;
  }

  public async Task<string> AuthenticateAsync(
      SupportSourceOptions options,
      CancellationToken cancellationToken = default)
  {
    if (options.UseMock)
    {
      _logger.LogInformation("Mock authentication enabled for {Url}", options.Url);
      await Task.Delay(50, cancellationToken);
      return $"mock-token-{Guid.NewGuid():N}";
    }

    _logger.LogInformation("Authenticating against {Url}", options.Url);
    throw new NotImplementedException("Real API authentication will be implemented in the next step.");
  }

  public async Task<IReadOnlyList<SupportHourEntry>> GetEntriesAsync(
      SupportSourceOptions options,
      string authToken,
      string? clientNameFilter,
      string? analystNameFilter,
      DateTime? startDateUtc,
      DateTime? endDateUtc,
      bool includeOnlyBillable,
      CancellationToken cancellationToken = default)
  {
    if (options.UseMock)
    {
      _logger.LogInformation("Mock support hours retrieval enabled for {Url}", options.Url);

      var entries = CreateMockEntries();

      if (!string.IsNullOrWhiteSpace(clientNameFilter))
      {
        entries = entries
            .Where(x => x.ClientName.Equals(clientNameFilter, StringComparison.OrdinalIgnoreCase))
            .ToList();
      }

      if (!string.IsNullOrWhiteSpace(analystNameFilter))
      {
        entries = entries
            .Where(x => x.AnalystName.Equals(analystNameFilter, StringComparison.OrdinalIgnoreCase))
            .ToList();
      }

      if (startDateUtc.HasValue)
      {
        entries = entries
            .Where(x => x.WorkDateUtc >= startDateUtc.Value)
            .ToList();
      }

      if (endDateUtc.HasValue)
      {
        entries = entries
            .Where(x => x.WorkDateUtc <= endDateUtc.Value)
            .ToList();
      }

      if (includeOnlyBillable)
      {
        entries = entries
            .Where(x => x.IsBillable)
            .ToList();
      }

      await Task.Delay(100, cancellationToken);

      return entries;
    }

    _logger.LogInformation("Retrieving support hour entries from {Url}", options.Url);
    throw new NotImplementedException("Real API data retrieval will be implemented in the next step.");
  }

  private static List<SupportHourEntry> CreateMockEntries()
  {
    return
    [
        new(
                EntryId: "1001",
                ClientName: "Acme Corp",
                AnalystName: "Nicolas",
                Category: "Incident",
                WorkDateUtc: new DateTime(2026, 3, 15, 13, 0, 0, DateTimeKind.Utc),
                HoursSpent: 2.5m,
                IsBillable: true,
                Description: "Investigated service outage and restored connectivity."),

            new(
                EntryId: "1002",
                ClientName: "Globex",
                AnalystName: "Nicolas",
                Category: "Change Request",
                WorkDateUtc: new DateTime(2026, 3, 16, 15, 0, 0, DateTimeKind.Utc),
                HoursSpent: 1.75m,
                IsBillable: true,
                Description: "Updated monitoring configuration for production servers."),

            new(
                EntryId: "1003",
                ClientName: "Acme Corp",
                AnalystName: "Julia",
                Category: "Internal Meeting",
                WorkDateUtc: new DateTime(2026, 3, 16, 17, 0, 0, DateTimeKind.Utc),
                HoursSpent: 1.0m,
                IsBillable: false,
                Description: "Weekly support planning and backlog review."),

            new(
                EntryId: "1004",
                ClientName: "Initech",
                AnalystName: "Carlos",
                Category: "Maintenance",
                WorkDateUtc: new DateTime(2026, 3, 17, 10, 0, 0, DateTimeKind.Utc),
                HoursSpent: 3.25m,
                IsBillable: true,
                Description: "Performed maintenance activities and validation checks."),

            new(
                EntryId: "1005",
                ClientName: "Globex",
                AnalystName: "Julia",
                Category: "Documentation",
                WorkDateUtc: new DateTime(2026, 3, 17, 14, 0, 0, DateTimeKind.Utc),
                HoursSpent: 0.75m,
                IsBillable: false,
                Description: "Updated support documentation and runbook notes.")
    ];
  }
}

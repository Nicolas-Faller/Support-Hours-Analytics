using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SupportHoursAnalytics.Application.Abstractions.Clients;
using SupportHoursAnalytics.Application.Abstractions.Services;
using SupportHoursAnalytics.Application.DTOs;
using SupportHoursAnalytics.Domain.Entities;
using SupportHoursAnalytics.Domain.ValueObjects;

namespace SupportHoursAnalytics.Application.Services;

public class AnalyticsRunner : IAnalyticsRunner
{
  private readonly ILogger<AnalyticsRunner> _logger;
  private readonly ISupportHoursDataClient _supportHoursDataClient;
  private readonly ISupportHoursExcelExporter _supportHoursExcelExporter;
  private readonly IOptionsMonitor<SupportSourceOptions> _sourceOptionsMonitor;
  private readonly IOptions<AnalyticsOptions> _analyticsOptions;

  public AnalyticsRunner(
      ILogger<AnalyticsRunner> logger,
      ISupportHoursDataClient supportHoursDataClient,
      ISupportHoursExcelExporter supportHoursExcelExporter,
      IOptionsMonitor<SupportSourceOptions> sourceOptionsMonitor,
      IOptions<AnalyticsOptions> analyticsOptions)
  {
    _logger = logger;
    _supportHoursDataClient = supportHoursDataClient;
    _supportHoursExcelExporter = supportHoursExcelExporter;
    _sourceOptionsMonitor = sourceOptionsMonitor;
    _analyticsOptions = analyticsOptions;
  }

  public async Task RunAsync(CancellationToken cancellationToken = default)
  {
    var source = _sourceOptionsMonitor.Get("Source");
    var analytics = _analyticsOptions.Value;

    ValidateSource(source);

    _logger.LogInformation("Support Hours Analytics started.");
    _logger.LogInformation("Source URL: {Url}", source.Url);
    _logger.LogInformation("ClientNameFilter: {ClientNameFilter}", analytics.ClientNameFilter);
    _logger.LogInformation("AnalystNameFilter: {AnalystNameFilter}", analytics.AnalystNameFilter);
    _logger.LogInformation("StartDateUtc: {StartDateUtc}", analytics.StartDateUtc);
    _logger.LogInformation("EndDateUtc: {EndDateUtc}", analytics.EndDateUtc);
    _logger.LogInformation("IncludeOnlyBillable: {IncludeOnlyBillable}", analytics.IncludeOnlyBillable);
    _logger.LogInformation("ExportFileNamePrefix: {ExportFileNamePrefix}", analytics.ExportFileNamePrefix);

    var authToken = await _supportHoursDataClient.AuthenticateAsync(source, cancellationToken);

    _logger.LogInformation("Authentication succeeded. Token length: {Length}", authToken.Length);

    var entries = await _supportHoursDataClient.GetEntriesAsync(
        source,
        authToken,
        analytics.ClientNameFilter,
        analytics.AnalystNameFilter,
        analytics.StartDateUtc,
        analytics.EndDateUtc,
        analytics.IncludeOnlyBillable,
        cancellationToken);

    _logger.LogInformation("Retrieved {Count} support hour entries.", entries.Count);

    foreach (var entry in entries.Take(5))
    {
      _logger.LogInformation(
          "Entry: {EntryId} | Client: {ClientName} | Analyst: {AnalystName} | Category: {Category} | Date: {WorkDateUtc} | Hours: {HoursSpent} | Billable: {IsBillable}",
          entry.EntryId,
          entry.ClientName,
          entry.AnalystName,
          entry.Category,
          entry.WorkDateUtc,
          entry.HoursSpent,
          entry.IsBillable);
    }

    var summary = BuildSummary(entries);

    _logger.LogInformation("Support hours summary:");
    _logger.LogInformation("TotalEntries: {TotalEntries}", summary.TotalEntries);
    _logger.LogInformation("TotalHours: {TotalHours}", summary.TotalHours);
    _logger.LogInformation("BillableHours: {BillableHours}", summary.BillableHours);
    _logger.LogInformation("NonBillableHours: {NonBillableHours}", summary.NonBillableHours);
    _logger.LogInformation("UniqueClients: {UniqueClients}", summary.UniqueClients);
    _logger.LogInformation("UniqueAnalysts: {UniqueAnalysts}", summary.UniqueAnalysts);
    _logger.LogInformation("AverageHoursPerEntry: {AverageHoursPerEntry}", summary.AverageHoursPerEntry);

    var exportPath = await _supportHoursExcelExporter.ExportAsync(
        entries,
        summary,
        analytics.ExportFileNamePrefix,
        cancellationToken);

    _logger.LogInformation("Excel report saved at: {ExportPath}", exportPath);
  }

  private static SupportHoursSummary BuildSummary(
      IReadOnlyList<SupportHourEntry> entries)
  {
    if (entries.Count == 0)
    {
      return new SupportHoursSummary(
          TotalEntries: 0,
          TotalHours: 0,
          BillableHours: 0,
          NonBillableHours: 0,
          UniqueClients: 0,
          UniqueAnalysts: 0,
          AverageHoursPerEntry: 0);
    }

    var totalHours = entries.Sum(x => x.HoursSpent);
    var billableHours = entries.Where(x => x.IsBillable).Sum(x => x.HoursSpent);
    var nonBillableHours = totalHours - billableHours;
    var uniqueClients = entries
        .Select(x => x.ClientName)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Count();
    var uniqueAnalysts = entries
        .Select(x => x.AnalystName)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Count();

    return new SupportHoursSummary(
        TotalEntries: entries.Count,
        TotalHours: totalHours,
        BillableHours: billableHours,
        NonBillableHours: nonBillableHours,
        UniqueClients: uniqueClients,
        UniqueAnalysts: uniqueAnalysts,
        AverageHoursPerEntry: Math.Round(totalHours / entries.Count, 2));
  }

  private static void ValidateSource(SupportSourceOptions options)
  {
    if (string.IsNullOrWhiteSpace(options.Url))
      throw new InvalidOperationException("Source:Url is required.");

    if (string.IsNullOrWhiteSpace(options.Username))
      throw new InvalidOperationException("Source:Username is required.");

    if (string.IsNullOrWhiteSpace(options.Password))
      throw new InvalidOperationException("Source:Password is required.");
  }
}

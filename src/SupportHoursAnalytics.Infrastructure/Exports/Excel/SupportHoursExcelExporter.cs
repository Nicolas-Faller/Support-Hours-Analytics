using ClosedXML.Excel;
using SupportHoursAnalytics.Application.Abstractions.Services;
using SupportHoursAnalytics.Domain.Entities;
using SupportHoursAnalytics.Domain.ValueObjects;

namespace SupportHoursAnalytics.Infrastructure.Exports.Excel;

public class SupportHoursExcelExporter : ISupportHoursExcelExporter
{
  public Task<string> ExportAsync(
      IReadOnlyList<SupportHourEntry> entries,
      SupportHoursSummary summary,
      string fileNamePrefix,
      CancellationToken cancellationToken = default)
  {
    var baseDirectory = Directory.GetCurrentDirectory();
    var outputDirectory = Path.Combine(baseDirectory, "samples", "outputs");

    Directory.CreateDirectory(outputDirectory);

    var safePrefix = string.IsNullOrWhiteSpace(fileNamePrefix)
        ? "support-hours-report"
        : fileNamePrefix.Trim();

    var fileName = $"{safePrefix}-{DateTime.UtcNow:yyyyMMdd-HHmmss}.xlsx";
    var filePath = Path.Combine(outputDirectory, fileName);

    using var workbook = new XLWorkbook();

    BuildEntriesWorksheet(workbook, entries);
    BuildSummaryWorksheet(workbook, summary);

    workbook.SaveAs(filePath);

    return Task.FromResult(filePath);
  }

  private static void BuildEntriesWorksheet(
      XLWorkbook workbook,
      IReadOnlyList<SupportHourEntry> entries)
  {
    var worksheet = workbook.Worksheets.Add("Entries");

    var headers = new[]
    {
            "EntryId",
            "ClientName",
            "AnalystName",
            "Category",
            "WorkDateUtc",
            "HoursSpent",
            "IsBillable",
            "Description"
        };

    for (var i = 0; i < headers.Length; i++)
    {
      worksheet.Cell(1, i + 1).Value = headers[i];
    }

    var headerRange = worksheet.Range(1, 1, 1, headers.Length);
    headerRange.Style.Font.Bold = true;
    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

    var row = 2;

    foreach (var entry in entries)
    {
      worksheet.Cell(row, 1).Value = entry.EntryId;
      worksheet.Cell(row, 2).Value = entry.ClientName;
      worksheet.Cell(row, 3).Value = entry.AnalystName;
      worksheet.Cell(row, 4).Value = entry.Category;
      worksheet.Cell(row, 5).Value = entry.WorkDateUtc;
      worksheet.Cell(row, 6).Value = (double)entry.HoursSpent;
      worksheet.Cell(row, 7).Value = entry.IsBillable ? "Yes" : "No";
      worksheet.Cell(row, 8).Value = entry.Description;

      row++;
    }

    if (row > 2)
    {
      worksheet.Range(1, 1, row - 1, headers.Length).SetAutoFilter();
    }

    worksheet.SheetView.FreezeRows(1);
    worksheet.Columns().AdjustToContents();
  }

  private static void BuildSummaryWorksheet(
      XLWorkbook workbook,
      SupportHoursSummary summary)
  {
    var worksheet = workbook.Worksheets.Add("Summary");

    worksheet.Cell(1, 1).Value = "Metric";
    worksheet.Cell(1, 2).Value = "Value";

    var headerRange = worksheet.Range(1, 1, 1, 2);
    headerRange.Style.Font.Bold = true;
    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

    worksheet.Cell(2, 1).Value = "TotalEntries";
    worksheet.Cell(2, 2).Value = summary.TotalEntries;

    worksheet.Cell(3, 1).Value = "TotalHours";
    worksheet.Cell(3, 2).Value = (double)summary.TotalHours;

    worksheet.Cell(4, 1).Value = "BillableHours";
    worksheet.Cell(4, 2).Value = (double)summary.BillableHours;

    worksheet.Cell(5, 1).Value = "NonBillableHours";
    worksheet.Cell(5, 2).Value = (double)summary.NonBillableHours;

    worksheet.Cell(6, 1).Value = "UniqueClients";
    worksheet.Cell(6, 2).Value = summary.UniqueClients;

    worksheet.Cell(7, 1).Value = "UniqueAnalysts";
    worksheet.Cell(7, 2).Value = summary.UniqueAnalysts;

    worksheet.Cell(8, 1).Value = "AverageHoursPerEntry";
    worksheet.Cell(8, 2).Value = (double)summary.AverageHoursPerEntry;

    worksheet.Columns().AdjustToContents();
  }
}

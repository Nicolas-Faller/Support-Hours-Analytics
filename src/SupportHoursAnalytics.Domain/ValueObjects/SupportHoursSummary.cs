namespace SupportHoursAnalytics.Domain.ValueObjects;

public sealed record SupportHoursSummary(
    int TotalEntries,
    decimal TotalHours,
    decimal BillableHours,
    decimal NonBillableHours,
    int UniqueClients,
    int UniqueAnalysts,
    decimal AverageHoursPerEntry);

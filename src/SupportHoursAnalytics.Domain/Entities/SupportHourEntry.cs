namespace SupportHoursAnalytics.Domain.Entities;

public sealed record SupportHourEntry(
    string EntryId,
    string ClientName,
    string AnalystName,
    string Category,
    DateTime WorkDateUtc,
    decimal HoursSpent,
    bool IsBillable,
    string Description);

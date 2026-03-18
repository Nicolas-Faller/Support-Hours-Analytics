<div align="center">

# Support Hours Analytics

A .NET 8 CLI application for analyzing support hour entries, applying business filters, calculating consolidated indicators, and exporting the results to Excel.

</div>

---

## Overview

**Support Hours Analytics** is a backend and reporting-focused portfolio project designed to simulate a real business workflow for support hour analysis.

The application retrieves support hour entries from a source system, applies optional filters such as client, analyst, date range, and billable-only mode, calculates summary indicators, and generates an Excel report.

The project currently supports:

- configuration-based data source setup
- mock authentication
- mock support hour retrieval
- filtering by client, analyst, and date range
- optional billable-only filtering
- consolidated summary calculation
- Excel report generation

This project was built to demonstrate practical backend and reporting skills in a scenario that resembles internal analytics and operational reporting workflows.

---

## Features

- Read source configuration from `appsettings.json`
- Authenticate against a support data source
- Retrieve support hour entries
- Filter by client name
- Filter by analyst name
- Filter by date range
- Include only billable entries when needed
- Calculate consolidated summary metrics
- Export entries and summary data to Excel
- Run fully in mock mode without external dependencies

---

## Tech Stack

- **.NET 8**
- **C#**
- **Console / CLI application**
- **Microsoft.Extensions.Hosting**
- **Microsoft.Extensions.Options**
- **Microsoft.Extensions.DependencyInjection**
- **HttpClient**
- **ClosedXML**
- **xUnit**
- **FluentAssertions**
- **FluentValidation**

---

## Project Structure

```text
support-hours-analytics/
├── src/
│   ├── SupportHoursAnalytics.Cli/
│   ├── SupportHoursAnalytics.Application/
│   ├── SupportHoursAnalytics.Domain/
│   └── SupportHoursAnalytics.Infrastructure/
├── tests/
│   ├── SupportHoursAnalytics.UnitTests/
│   └── SupportHoursAnalytics.IntegrationTests/
├── samples/
│   ├── mock-data/
│   └── outputs/
└── README.md
```

---

## Architecture

### Domain
Core entities and value objects such as support hour entries and summary models.

### Application
Contracts, DTOs, and orchestration logic for data retrieval, filtering, summary calculation, and export flow.

### Infrastructure
Data client implementation, mock data flow, dependency injection setup, and Excel export implementation.

### CLI
Application entry point, configuration loading, dependency injection bootstrap, and execution startup.

---

## Main Use Case

Support teams often need a consolidated view of worked hours across clients, analysts, categories, and billing conditions.

This project simulates that workflow by:

- connecting to a support data source
- retrieving hour entries
- applying business-oriented filters
- calculating aggregated indicators
- generating an Excel report for analysis

This makes the tool a strong portfolio example of:

- business data processing
- reporting automation
- configuration-driven execution
- Excel export generation

---

## Configuration

The application uses `appsettings.json`.

Example:

```json
{
  "Source": {
    "Url": "https://mock-support-api.local",
    "Username": "analytics-user",
    "Password": "change-me",
    "UseMock": true
  },
  "Analytics": {
    "ClientNameFilter": "",
    "AnalystNameFilter": "",
    "StartDateUtc": "2026-03-15T00:00:00Z",
    "EndDateUtc": "2026-03-18T00:00:00Z",
    "IncludeOnlyBillable": false,
    "ExportFileNamePrefix": "support-hours-report"
  }
}
```

### Important fields

- `UseMock`: enables local execution without a real source API
- `ClientNameFilter`: filters entries by client
- `AnalystNameFilter`: filters entries by analyst
- `StartDateUtc`: lower bound for entry date filtering
- `EndDateUtc`: upper bound for entry date filtering
- `IncludeOnlyBillable`: includes only billable entries
- `ExportFileNamePrefix`: defines the generated Excel file name prefix

---

## Execution Flow

1. Load configuration
2. Authenticate against the source system
3. Retrieve support hour entries
4. Apply optional filters
5. Calculate consolidated summary metrics
6. Export entries and summary to Excel

---

## Mock Mode

Mock mode exists to make the project fully runnable without external dependencies.

When `UseMock = true`, the application:

- returns a fake authentication token
- loads mock support hour entries
- applies the configured filters locally
- calculates summary indicators
- generates a real Excel report

This allows the full analytics flow to be demonstrated locally.

---

## Current Mock Scenario

With the default mock setup:

- retrieved entries: `5`
- total hours: `9.25`
- billable hours: `7.50`
- non-billable hours: `1.75`
- unique clients: `3`
- unique analysts: `3`
- average hours per entry: `1.85`

Expected summary:

- `TotalEntries = 5`
- `TotalHours = 9.25`
- `BillableHours = 7.50`
- `NonBillableHours = 1.75`
- `UniqueClients = 3`
- `UniqueAnalysts = 3`
- `AverageHoursPerEntry = 1.85`

---

## Running the Project

### 1. Restore dependencies

```bash
dotnet restore
```

### 2. Build the solution

```bash
dotnet build
```

### 3. Run the CLI

```bash
dotnet run --project src/SupportHoursAnalytics.Cli
```

---

## Excel Output

The application writes Excel reports to:

```text
samples/outputs/
```

Example file name:

```text
support-hours-report-YYYYMMDD-HHMMSS.xlsx
```

The generated workbook contains:

- **Entries** worksheet
- **Summary** worksheet

---

## Sample Console Output

```text
Support Hours Analytics started.
Authentication succeeded.
Retrieved 5 support hour entries.
TotalEntries: 5
TotalHours: 9.25
BillableHours: 7.50
NonBillableHours: 1.75
UniqueClients: 3
UniqueAnalysts: 3
AverageHoursPerEntry: 1.85
Excel report saved at: samples/outputs/support-hours-report-YYYYMMDD-HHMMSS.xlsx
```

---

## Entry Fields

Each support hour entry contains:

- `EntryId`
- `ClientName`
- `AnalystName`
- `Category`
- `WorkDateUtc`
- `HoursSpent`
- `IsBillable`
- `Description`

---

## Why This Project

This project was built to demonstrate practical software development skills in a realistic analytics and reporting scenario, including:

- CLI application design
- configuration-driven execution
- business-oriented filtering
- summary calculation
- mockable data retrieval workflows
- Excel export generation
- operational reporting automation

---

## Future Improvements

Possible next steps for this project:

- integration with a real support system API
- CSV export support
- grouping and aggregation by client or analyst
- command-line arguments for runtime overrides
- JSON report generation
- dashboard/API version of the project
- test coverage expansion
- Docker support

---

## Repository Goals

This repository is part of a backend and automation portfolio focused on:

- C# / .NET development
- reporting automation
- business data processing
- operational tooling
- integration-oriented software solutions

---

## Author

Built by **Nicolas** as part of a backend portfolio in **C# / .NET**.

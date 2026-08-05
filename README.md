# Company Management

A small three-layer .NET Framework 4.5.2 application for tracking companies, employees,
projects, tasks and technologies. Data access uses LINQ to SQL against a SQL Server
database.

## Layout

| Path | Assembly | Purpose |
| --- | --- | --- |
| `CompanyManagementDataLayer/` | `CompanyManagementDataLayer` | LINQ to SQL model (`CMDataClasses.dbml`), queries, persistence and field-level validation. |
| `CompanyManagementBusinessLayer/` | `CompanyManagementBusinessLayer` | Business rules, business objects (`BO*`) and mapping from the data model. |
| `CMConsole/` | `CMConsole` | Interactive console front end. |
| `Database/CompanyManagement.sql` | – | Schema and reference data for the `CompanyManagement` database. |

## Business rules

Enforced by `BusinessLayer`; the limits live in `CMBusinessResources.resx` so they can be
changed without touching code.

- A manager can be assigned to at most `MaxNumberOfProjectsPM` (3) projects.
- Any other employee can be assigned to at most `MaxNumberOfProjectsEmployee` (2) projects.
- A task can use at most `MaxNumberOfTechnologies` (4) technologies, and only technologies
  that are already assigned to the task's project.
- A technology used in more than `MaxNumberOfProjects` (2) projects cannot be deleted.
- Tasks cannot be created in a completed project.
- A task or project that has already started cannot be deleted.

`StatusId` and `DesignationId` values come from `CMEnum` and must match the reference rows
inserted by `Database/CompanyManagement.sql`.

## Getting started

1. Create an empty database named `CompanyManagement` on SQL Server, then run
   `Database/CompanyManagement.sql` against it.
2. Point the connection string at that database. It is read from the entry point's
   configuration file, `CMConsole/App.config`:

   ```xml
   <add name="CompanyManagementDataLayer.Properties.Settings.CompanyManagementConnectionString"
        connectionString="Data Source=.;Initial Catalog=CompanyManagement;Integrated Security=True"
        providerName="System.Data.SqlClient" />
   ```

3. Open `CompanyManagement.sln` in Visual Studio (2015 or later) and run `CMConsole`, or
   build from the command line:

   ```
   msbuild CompanyManagement.sln
   CMConsole\bin\Debug\CMConsole.exe
   ```

The console prints a numbered menu; every operation prompts for the IDs it needs and
prints the error message when a business rule rejects the operation.

## Errors

- `DataValidationException` – a required field is missing or a referenced row does not exist.
- `BusinessRuleException` – one of the business rules above was violated.

## Known gaps

- No automated tests: `BusinessLayer` creates its own `DataLayer`, so it needs an
  abstraction before the rules can be unit tested.
- LINQ to SQL and .NET Framework 4.5.2 are both out of support; a port to .NET 8 with
  Entity Framework Core would be the natural next step.

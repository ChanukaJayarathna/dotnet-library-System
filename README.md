# Library Management System

Desktop library management system built with C#.NET, WinForms, Dapper, and MySQL.

## Features

- Book registration and search
- Member registration and search
- Borrow / return flow with fine calculation
- Reservation handling
- Reporting placeholders
- Three-tier structure with validation in the UI and business layer

## Solution Structure

- `src/Library.Data` - data models and Dapper/MySQL repository
- `src/Library.Business` - business rules and validation
- `src/Library.UI` - WinForms desktop application
- `sql/init_db.sql` - database schema and starter tables

## Requirements

- .NET 7 SDK
- MySQL Server 8.x or compatible
- Windows to run the WinForms desktop app

## Database Setup

1. Create a MySQL instance.
2. Run `sql/init_db.sql` to create the `library_db` schema and tables.
3. Update the connection string in `src/Library.UI/AppServices.cs`.

## Run the App

```powershell
dotnet build .\dotnet-library-System.sln
dotnet run --project .\src\Library.UI\Library.UI.csproj
```

## Notes

- The UI project targets `net7.0-windows` and uses WinForms, so it must run on Windows.
- Input validation is handled in the forms and service layer for the current scaffold.
- Reporting buttons are placeholders for future export or print integration.

## Next Improvements

- Add a dedicated settings screen for the connection string
- Add reservation fulfillment tracking and overdue views
- Add CSV/PDF export and a print preview workflow
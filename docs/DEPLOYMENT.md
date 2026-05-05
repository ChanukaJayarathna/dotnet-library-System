# Deployment Guide

## Local Development

1. Install the .NET 7 SDK and MySQL Server.
2. Create the database using `sql/init_db.sql`.
3. Open `src/Library.UI/AppServices.cs` and update the connection string.
4. Build the solution:

```powershell
dotnet build .\dotnet-library-System.sln
```

5. Run the desktop application:

```powershell
dotnet run --project .\src\Library.UI\Library.UI.csproj
```

## Windows Deployment

- Publish the WinForms project from Visual Studio or the command line.
- Make sure the target machine has the correct .NET runtime installed.
- Ensure the MySQL server is reachable from the deployed machine.
- Update the connection string before shipping if the database server changes.

## Operational Notes

- `Library.UI` is a WinForms app and must run on Windows.
- The UI project uses `net7.0-windows`.
- The repository layer expects the `library_db` schema created by `sql/init_db.sql`.
- Connection failures will surface as service-layer exceptions in the forms.

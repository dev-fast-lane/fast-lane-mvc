# Devs in the Fast Lane

ITPE3200 Web Applications group project built with ASP.NET Core MVC on .NET 10.

## Requirements

- .NET 10 SDK
- Git
- Node.js is not required

## Start the application

Run these commands from the repository root:

If PowerShell warns that the file came from another computer, unblock its
security mark before running the commands below:

```powershell
Unblock-File -Path .\dotnet-tools.json
```

On Windows, `Unblock-File` removes the security mark that can be added when
the repository is downloaded from the internet. Run it if PowerShell warns
that `dotnet-tools.json` came from another computer. It is safe to skip when
no such warning appears.

```powershell
dotnet tool restore
dotnet restore src/FastLane.Web
dotnet ef database update --project src/FastLane.Web --startup-project src/FastLane.Web
dotnet run --project src/FastLane.Web
```

Open the URL printed in the terminal. The HTTP development URL is normally:

```text
http://localhost:5021
```

The application starts on the town page. The SQLite database is stored in
`src/FastLane.Web/app.db` and is updated by the Entity Framework migrations.

## Stop the application

Press `Ctrl+C` in the terminal where the application is running.
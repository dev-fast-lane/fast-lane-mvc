# Devs in the Fast Lane

ITPE3200 Web Applications group project built with ASP.NET Core MVC on .NET 10.

## Requirements

- .NET 10 SDK
- Git
- Node.js is not required

## Start the application

Run these commands from the repository root:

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
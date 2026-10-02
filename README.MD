# Devs in the Fast Lane

ITPE3200 Web Applications, group project. ASP.NET Core MVC on .NET 10.

## Requirements

- .NET 10 SDK
- Node.js is not used

## How to run

```bash
dotnet tool restore
dotnet ef database update --project src/FastLane.Web
dotnet run --project src/FastLane.Web
```

Open the URL shown in the terminal.
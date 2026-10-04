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

## Start data (courses and questions)

The first time the application starts with an empty database, it adds the
courses and questions from `src/FastLane.Web/Data/Seed/Courses`. There is one
JSON file per course, named `<track>-<level>.json` (for example
`frontend-junior.json`). Use that file as a template when adding a course:

- `track`: `Frontend`, `Backend` or `Database`
- `level`: `Junior`, `Mid` or `Senior`
- `title`, `description` and `fee` for the course
- `questions`: each question has `text`, an optional `codeSnippet`, an
  `explanation` shown after answering, `isExamQuestion` and 2-6 `options`
  where exactly one has `isCorrect: true`

Aim for about 12 practice questions and at least 8 exam questions per course,
since the exam draws 5 random exam questions. Invalid questions are skipped
and logged when the app starts.

Courses are only added when the database has none. To load changed files
again, stop the app, delete `src/FastLane.Web/app.db`, run
`dotnet ef database update` and start the app.

## Stop the application

Press `Ctrl+C` in the terminal where the application is running.
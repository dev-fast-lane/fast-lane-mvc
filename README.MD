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
The app also applies missing migrations itself when it starts, so the
`dotnet ef database update` step is only needed if you want to run it by hand.

## Stop the application

Press `Ctrl+C` in the terminal where the application is running.

## Seed data

On startup `DatabaseSeeder` adds what is missing:

- the roles `Admin` and `Player` (every user who plays gets `Player`)
- an admin user from `AdminUser:Email` / `AdminUser:Password` in
  `appsettings.Development.json` (a development-only login; use user secrets
  or environment variables for anything else)
- the courses and questions in `src/FastLane.Web/Data/Seed/Courses/*.json`
- the jobs in `Data/Seed/JobSeed.cs`

### Adding or changing a course

Each JSON file is one course. A course that already exists in the database
(same `career` + `level`) is not touched, so to see changes to a file, delete
`app.db` and start the app again.

```json
{
  "career": "Frontend",
  "level": "Junior",
  "title": "HTML & CSS Basics",
  "description": "Short text shown at the school.",
  "fee": 50,
  "questions": [
    {
      "text": "Which HTML element is used for the most important heading on a page?",
      "codeSnippet": null,
      "options": ["<h1>", "<head>", "<header>", "<title>"],
      "correctIndex": 0,
      "explanation": "Shown after a practice answer.",
      "isExamQuestion": false
    }
  ]
}
```

- `career`: `Frontend`, `Backend` or `Database`; `level`: `Junior`, `Mid` or `Senior`
- a question needs 2-6 options and `correctIndex` must point at one of them;
  invalid questions are skipped and logged
- a session draws 5 questions, so each course needs at least 5 practice and
  5 exam questions (`isExamQuestion: true`)
- options are shuffled when shown, so the order in the file does not matter

## Credits

- The course questions in `Data/Seed/Courses` were drafted with help from
  Claude (Anthropic) and must be reviewed by the group.
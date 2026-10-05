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

To start the application with hot reload while developing, run:

```powershell
dotnet watch --project .\src\FastLane.Web run
```

Open the URL printed in the terminal. The HTTP development URL is normally:

```text
http://localhost:5021
```

The application starts on the town page. The SQLite database is stored in
`src/FastLane.Web/app.db` and is updated by the Entity Framework migrations.
The app also applies missing migrations itself when it starts.

## Stop the application

Press `Ctrl+C` in the terminal where the application is running.

## Questions (seed data)

The questions live in `src/FastLane.Web/Data/Seed/Questions`, one JSON file per
career and rank (for example `frontend-junior.json`). On startup `QuestionSeeder`
adds the questions for every career + rank that has no questions in the
database yet. Questions that already exist are never changed, so to see changes
to a file, delete `app.db` and start the app again.

```json
{
  "career": "Frontend",
  "rank": "Junior",
  "questions": [
    {
      "text": "Which HTML element is used for the most important heading on a page?",
      "codeSnippet": null,
      "options": ["<h1>", "<head>", "<header>", "<title>"],
      "correctIndex": 0,
      "explanation": "Shown after the player answers.",
      "isExamQuestion": false
    }
  ]
}
```

- `career`: `Frontend`, `Backend` or `Database`; `rank`: `Junior`, `Mid` or `Senior`
- a question needs 2-6 options and `correctIndex` must point at one of them;
  invalid questions are skipped and logged as errors
- `isExamQuestion` marks exam questions. It is not stored yet, because
  `Question` has no such column.

## Credits

- The questions in `Data/Seed/Questions` were drafted with help from Claude
  (Anthropic) and must be reviewed by the group.
- `wwwroot/js/sky.js` (birds and planes over the map) and the sprites in
  `wwwroot/images/Sky` were made with help from Claude (Anthropic).

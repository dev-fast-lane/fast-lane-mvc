# Project: Devs in the Fast Lane

Group project for ITPE3200 Web Applications (OsloMet, autumn 2026). A gamified learning
platform inspired by the game *Jones in the Fast Lane*. Students learn web development by
taking courses, passing exams, getting jobs and climbing from IT support to Tech Lead.
This repo is the **MVP (Basic Project)**: a proof of concept, not a finished game.

## Tech stack (required by the assignment)
- ASP.NET Core MVC on **.NET 10** for both backend and frontend (Razor views, no SPA)
- EF Core with **SQLite**, ASP.NET Core Identity with roles `Admin` and `Player`
- Bootstrap for styling. Node.js is not used. Client libs live in `wwwroot/lib`
  (bootstrap, jquery, jquery-validation, jquery-validation-unobtrusive).
- Plain JavaScript only for the town animation (`wwwroot/js`). Game rules never live in JS.

## Structure
```
FastLane.slnx            solution (only references src/FastLane.Web)
global.json              SDK 10.0.100, rollForward latestFeature
dotnet-tools.json        local tool dotnet-ef 10.0.12
src/FastLane.Web/
  Controllers/           HomeController (town, Error), GameController (buildings, jobs, end week),
                         SchoolController (enroll, practice, exam, answer)
  Services/              PlayerService, GameService (hours/money/week/jobs), SchoolService, GameResult
  ViewModels/            one per page/form (School, Attempt, AnswerInput, Feedback, JobCentre, ...)
  Models/                entities + GameRules (all numbers), QuestionRules, Buildings, Roles, enums
  Data/                  ApplicationDbContext, DatabaseSeeder, Migrations/
  Data/Seed/             Courses/*.json (one file per course), CourseSeed, JobSeed
  Views/                 Shared/_TownLayout (game screen), Game/* (building panels), School/*
  Areas/Identity/Pages/  _ViewStart + _Layout overriding the Identity UI layout (light card)
  wwwroot/css/town.css   town map, panel, status bar, pixel buttons, courses, questions
  wwwroot/js/road.js     road geometry (ROAD.ring + ROAD.stops)
  wwwroot/js/walk.js     walks the marker along the road before opening a building
  wwwroot/images/        pixel-art assets (see "Assets")
```

## Commands
```bash
dotnet tool restore
dotnet ef migrations add <Name> --project src/FastLane.Web
dotnet ef database update --project src/FastLane.Web
dotnet run --project src/FastLane.Web     # http://localhost:5021
```
Stop the running app before `dotnet ef` or `dotnet build`, otherwise the exe is locked
(or build with `-c Release`, which uses another output folder).
The database file is `src/FastLane.Web/app.db` (git-ignored via `*.db`).
To test without touching it: `--ConnectionStrings:DefaultConnection="DataSource=<path>.db"`.

## Game rules (MVP)
All numbers live in `Models/GameRules.cs`.
- Three schools (careers): Frontend, Backend, Database. Each has Junior, Mid, Senior courses.
- Mid unlocks after Junior is certified, Senior after Mid.
- Course flow: enroll (pay fee) → practice sessions of 5 questions (2 hours) with instant
  feedback and explanation → after 10 correct practice answers the exam unlocks →
  exam of 5 random exam questions (4 hours), 4 correct gives a Certificate.
  The first exam is included in the fee; a retake costs 4 hours and 50% of the fee.
- 40 hours per week. "End week" (sleep in `housing_tent`) refills hours and increments the week.
- Money comes only from job shifts (6 hours each, at the job's workplace).
  A job needs N certificates at level X or higher, in any career (`Data/Seed/JobSeed.cs`):
  IT Support (1 Junior), Junior Developer (1 Mid), Startup Developer (1 Senior), Tech Lead (3 Senior).
- Player starts with 200 money, week 1, 40 hours, no job. Fees: Junior 50, Mid 100, Senior 150.

## Data model
Built on the model from PR #23 (`AddGameModels`) and extended in `ExtendGameModels`:
- `Question`: Career, Level (`Rank`), Text, CodeSnippet, `List<string> Options`, CorrectIndex,
  Explanation, IsExamQuestion. Questions belong to a course by Career + Level (no FK).
- `Course`: Career, Level, Title, Description, Fee (unique Career + Level).
- `Player`: UserId (unique FK to `AspNetUsers`), Name, Money, Points, Streak, Week, HoursLeft, JobId.
  Created by `PlayerService.GetOrCreateAsync` on the first building visit; gets the `Player` role.
- `Enrollment` (PlayerId + CourseId unique, CorrectPracticeAnswers), `Attempt` (practice or exam,
  `List<int> QuestionIds` drawn at start, CurrentIndex, Score, IsFinished, Passed),
  `Certificate` (PlayerId + CourseId unique), `Job` (Title, BuildingId, Wage, RequiredLevel,
  RequiredCertificates), `Submission` (one row per answer).
- `CareerProgress` (Xp, Rank per career) from PR #23 exists but is not used yet.

## Current state of the code (as of 2026-10-05)
**Done**
- Startup: `DatabaseSeeder` runs `Migrate()`, seeds roles Admin/Player, the admin user from
  `AdminUser:Email/Password` (in `appsettings.Development.json`), courses + questions from
  `Data/Seed/Courses/*.json` (only courses that do not exist yet) and jobs.
  `dotnet ef` stops at `Build()`, so the seeder does not run during migrations.
- 9 course files (Frontend Junior: 12 practice + 8 exam; others 6 + 5). Written with Claude,
  must be reviewed by the group.
- Status bar (week, money, hours, job, login/logout) and the clock frame follow the player.
- Schools, practice with feedback, exams, certificates, Job Centre, work shifts, end week.
- `[Authorize]` on Game and School controllers; the town front page is public.
- Every rule is checked in the services (also when a POST is sent by hand); violations are
  logged with `LogWarning` and shown to the player via `TempData["Error"]`.
- Error handling: exceptions go to `/Home/Error` outside Development; status codes (404 etc.)
  re-execute `/Home/Error/{code}` and are logged with `LogWarning`.

**Not done yet**
- Admin CRUD for courses/questions (#6, #17). `QuestionRules` is ready for the form.
- Attempt history page, use of `CareerProgress`, Full-stack Academy, shop and other housing
  (they show "Coming soon").
- No automated tests.

## How the town UI works
- `Views/Shared/_TownLayout.cshtml` is the whole game screen (status bar, map, clock, panel).
  `Home/Index` uses it with no body (front page: character shown). `Views/Game` and
  `Views/School` use it through their `_ViewStart`, and the view body is rendered inside the
  centre panel under the building name and `_GameMessages`.
- `GameController.Building(id)` validates `id` against `Buildings.Names`, sets
  `ViewBag.BuildingId` / `ViewBag.BuildingName` and picks the panel view: `School`,
  `JobCentre`, `Workplace`, `Home` (tent) or `ComingSoon`. `SchoolController` sets the school
  as building so questions are shown on the school interior.
- POST actions redirect back to the building (Post/Redirect/Get). Exception: a practice answer
  renders `School/Feedback` directly; the "Next" link goes back to `School/Attempt/{id}`.
  Each answer posts the QuestionId, so a refresh cannot answer the same question twice.
- Building positions are inline `left/top/width` in % of the 480×270 map.
- **The building id is the shared key** across:
  1. `Models/Buildings.cs` (`Names`, `Schools`, `JobCentre`, `Home`),
  2. the `<a asp-route-id="...">` links in `_TownLayout.cshtml`,
  3. `ROAD.stops` in `road.js`,
  4. image names `images/Buildings/{id}.png` and `images/Interiors/interior_{id}.png`,
  5. `Job.BuildingId` in `JobSeed.cs` for workplaces.
- `walk.js` only handles `.building` links. It reads the target id from the last URL segment,
  stores the player's location in `sessionStorage` (`fastlane-location`, default
  `housing_tent`), and walks the shortest way around `ROAD.ring`. Location is cosmetic only
  and not stored on the server; walking costs no hours.

### Building ids and their game meaning
| Id | Name | MVP meaning |
|---|---|---|
| `school_frontend` / `school_backend` / `school_database` | schools | Junior/Mid/Senior courses of that career |
| `school_fullstack` | Full-stack Academy | coming soon (not in MVP rules) |
| `work_job_centre` | Job Centre | list jobs, apply if certificates are met |
| `work_it_help`, `work_office_basic`, `work_startup`, `work_tech_corp` | workplaces | work shifts for the job located there |
| `housing_tent` | Tent | home: sleep = end week |
| other `housing_*`, `shop_clothes` | | coming soon (out of scope) |

## Assets
- `images/Buttons/btn_<name>_{normal,hover,pressed,disabled}.png` (36×16 px): answer_a–d,
  apply, back, buy, done, enter, exam, hint, next, no, pay, quit, sleep, study, submit,
  work, yes. Pattern: `.pixel-btn` + one class per button (`.btn-pay`, `.btn-study`, ...) that
  swaps the background image on `:hover` / `:active` / `:disabled`. Disabled buttons are only a
  hint; the rule is always enforced on the server.
- `images/Clock/clock_00..24.png`: frame = share of the week's hours used (`ClockFrame`).
- `images/Character/` layered sprite sheets (body, hair, shirt, hat; 8×4 frames) and
  `images/Topdown/token_*.png` map markers. Character is hard-coded (male, blue, cap).
- `Interiors/interior_housing_shabby_block.png` has no matching building.

## Known loose ends
- Building positions are still hard-coded in `_TownLayout.cshtml` (names/ids are in `Buildings`).
- Answer buttons are text buttons, since the pixel answer images only go to D and the rule
  allows up to 6 options.

## GitHub issues
Open: #6 (admin CRUD courses), #16 (DB setup), #17 (question model + admin CRUD),
#19 (seed: roles, admin, courses, questions). #17 and #19 still say "no Career enum,
questions belong to Course"; the group chose the Career + Level model from #23 instead.

## Conventions
- Business logic lives in Services (registered with DI), not in controllers.
  All checks on hours and money go through `IGameService`.
- Use ViewModels for forms. **All validation server-side** (`[Required]`, `[Range]`,
  `ModelState`). Custom rule: a question needs 2–6 options and exactly one correct.
- Unlock rules and costs are checked on every POST/GET in the service, never only by hiding
  buttons, since actions can be reached by URL.
- Use `ILogger<T>`: `LogWarning` for rule violations, `LogError` for exceptions.
- Code comments in **English**. Neat, modular, readable code (it is graded).
- Document any borrowed code in README under "Credits".
- Git: never commit to `main`. Branch per issue (`feature/<issue>-<name>`), PR with
  `Closes #<issue>`. Don't commit `app.db`. Only create migrations when asked.
- Keep changes small and focused on one issue at a time.

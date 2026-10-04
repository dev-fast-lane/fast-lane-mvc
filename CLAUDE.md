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
  Controllers/           HomeController (town front page, Error), GameController (buildings)
  Data/                  ApplicationDbContext, Migrations/
  Models/                ErrorViewModel only (domain models not created yet)
  Views/                 Home/Index, Game/Building, Shared/_Town, _Layout, Error
  Areas/Identity/        only _ViewStart (default Identity UI from the NuGet package)
  wwwroot/css/town.css   town map, panel, pixel buttons, character, marker
  wwwroot/js/road.js     road geometry (ROAD.ring + ROAD.stops)
  wwwroot/js/walk.js     walks the marker along the road before opening a building
  wwwroot/images/        pixel-art assets (see "Assets")
```
`Services/` and `ViewModels/` do not exist yet; create them when the first service/form is added.

## Commands
```bash
dotnet tool restore
dotnet ef migrations add <Name> --project src/FastLane.Web
dotnet ef database update --project src/FastLane.Web
dotnet run --project src/FastLane.Web     # http://localhost:5021
```
Stop the running app before `dotnet ef` or `dotnet build`, otherwise the exe is locked.
The database file is `src/FastLane.Web/app.db` (git-ignored via `*.db`).

## Game rules (MVP)
- Three schools (Tracks): Frontend, Backend, Database. Each has Junior, Mid, Senior courses.
- Mid unlocks after Junior is passed, Senior after Mid.
- Course flow: enroll (pay fee) → practice sessions of 5 questions (2 hours) with instant
  feedback and explanation → after 10 correct practice answers the exam unlocks →
  exam of 5 random exam questions (4 hours), 4 correct gives a Certificate.
  Retake costs 4 hours and 50% of the fee.
- Each week has a number of hours. Actions cost hours. "End week" refills hours and
  increments the week counter.
- Money comes only from job shifts (6 hours each). Jobs require certificates.
- Player starts with 200 money, week 1, no job.

## Data model (target)
Player (linked to Identity user: Money, Week, HoursLeft, JobId), Track, Course
(TrackId, Level, Title, Description, Fee; unique TrackId+Level), Question (CourseId,
Text, Explanation, IsExamQuestion), AnswerOption (QuestionId, Text, IsCorrect),
Enrollment, Attempt (PlayerId, CourseId, IsExam, Score, Passed, Week), Certificate, Job.

Identity uses plain `IdentityUser` (`AddDefaultIdentity<IdentityUser>`), so `Player` should
hold a `UserId` (string FK to `AspNetUsers`) rather than subclassing the user.

## Current state of the code (as of 2026-10-04)
What is actually implemented, versus the plan above:

**Done**
- Project skeleton, Identity + roles registered in `Program.cs`, SQLite connection.
- Identity schema migration (`00000000000000_CreateIdentitySchema`).
- Town front page: clickable buildings, animated idle character, player marker that walks
  along the road to the clicked building, then opens `/Game/Building/{id}`.
- Building page: same town map, centre panel shows the interior image + building name and
  a "Done" button back to the town. No game content inside buildings yet.

**Not done yet** (despite what earlier notes said)
- **Track and Course do not exist.** `20261002123508_AddCourses` has empty `Up/Down`,
  `ApplicationDbContext` has no `DbSet`s and the model snapshot only has Identity tables.
  Add the entity classes + DbSets first, then (when asked) a real migration. The empty
  migration can stay; it is harmless.
- No roles or admin user are seeded; no `Migrate()` on startup; no seed data.
- No services, view models, admin CRUD, practice/exam, jobs, end week or attempt history.
- No status bar (money / week / hours).
- Login/Register are unreachable from the UI: `_Layout` renders no navbar and does not
  include `_LoginPartial`. The pages exist at `/Identity/Account/Login` and `/Register`.
- No `[Authorize]` anywhere yet; the town is open to anonymous users.
- Error handling: `UseExceptionHandler("/Home/Error")` only outside Development;
  no `UseStatusCodePagesWithReExecute`, so 404s show the browser default.

## How the town UI works
- `Views/Shared/_Town.cshtml` is the whole game screen. Both `Home/Index` and
  `Game/Building` render only `<partial name="_Town" />`.
- `GameController.Building(id)` validates `id` against a static dictionary of building ids
  and sets `ViewBag.BuildingId` / `ViewBag.BuildingName`. `null` id → front page mode
  (character shown), otherwise building mode (interior background + panel).
- Building positions are inline `left/top/width` in % of the 480×270 map.
- **The building id is the shared key** across:
  1. `GameController.Buildings` dictionary,
  2. the `<a asp-route-id="...">` links in `_Town.cshtml`,
  3. `ROAD.stops` in `road.js`,
  4. image names `images/Buildings/{id}.png` and `images/Interiors/interior_{id}.png`.
  Adding or renaming a building means touching all four.
- `walk.js` reads the target id from the last URL segment of the link (`href`), stores the
  player's location in `sessionStorage` (`fastlane-location`, default `housing_tent`), and
  walks the shortest way around `ROAD.ring`. Location is cosmetic only and not stored on
  the server; walking costs no hours.

### Building ids and their planned game meaning
| Id | Name | MVP meaning |
|---|---|---|
| `school_frontend` / `school_backend` / `school_database` | schools | the three Tracks → school page with Junior/Mid/Senior |
| `school_fullstack` | Full-stack Academy | not in MVP rules (3 tracks only) – show "coming soon" or treat as later scope |
| `work_job_centre` | Job Centre | job center: list jobs, apply if certificates are met |
| `work_it_help`, `work_office_basic`, `work_startup`, `work_tech_corp` | workplaces | where job shifts are worked (natural career ladder IT support → Tech Lead) |
| `housing_*` | housing (tent is the start) | out of scope (housing/rent); `housing_tent` could host "End week"/sleep |
| `shop_clothes` | Clothes Shop | out of scope (shop) |

## Assets
- `images/Buttons/btn_<name>_{normal,hover,pressed,disabled}.png` (36×16 px): answer_a–d,
  apply, back, buy, done, enter, exam, hint, next, no, pay, quit, sleep, study, submit,
  work, yes. Pattern: `.pixel-btn` + one class per button that swaps the background image
  on `:hover` / `:active` (only `.btn-done` is defined so far). Use a `disabled` class for
  locked actions (e.g. locked exam) — but enforce the rule on the server too.
- `images/Clock/clock_00..24.png`: 25 frames, can show hours used this week in the town.
  Currently fixed at `clock_00`.
- `images/Character/` layered sprite sheets (body, hair, shirt, hat; 8×4 frames) and
  `images/Topdown/token_*.png` map markers. Character is hard-coded (male, blue, cap).
- `Interiors/interior_housing_shabby_block.png` has no matching building.

## Known loose ends (fix in a small, separate issue, not inside feature work)
- `Properties/launchSettings.json` in the repo root is a leftover (port 5299) after the
  project moved to `src/`; the real one is `src/FastLane.Web/Properties/launchSettings.json`.
- `Views/Home/Privacy.cshtml` has no controller action.
- `_Layout` has a fixed `<title>`; use `ViewData["Title"]` so pages get proper titles.
- `walk.js`: `placeMarker` ignores its `angle` parameter, `route.passed` is unused, and the
  click handler has odd indentation. `.top-layer` / `@keyframes step` in `town.css` are unused.
- The building list is hard-coded in the controller and view; once game data exists,
  consider a single source (e.g. a small `Buildings` class or view model).

## GitHub issues
Several open issues overlap (#8, #10, #11, #12, #15, #16 are all "EF Core + SQLite +
DbContext"; #9 and #14 are both "Question model"). Some use older wording that differs from
the design above: "FastLaneDbContext" (the code uses `ApplicationDbContext`), a "Career
enum" and "10 questions per building" (#18, #19). Follow this file: questions belong to a
`Course` (Track + Level), and seed data means ~10 questions per course, split between
practice and exam questions so the exam can draw 5.

## Suggested order of work
1. Domain models + DbSets (Track, Course, Question, AnswerOption, Player, Job, Enrollment,
   Attempt, Certificate) and `Migrate()` on startup.
2. Seeder: roles, an admin user, 3 tracks × 3 courses, questions, jobs.
3. Navbar/login in `_Layout`, `[Authorize]`, create `Player` on first login, status bar.
4. Admin CRUD for courses and questions (with the 2–6 options / exactly one correct rule).
5. `IGameService`: hours/money checks, enroll, practice, exam, certificate, unlock rules.
6. School page inside the school buildings; job centre + work shifts; end week; history.
7. Error pages (status codes) and logging pass.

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

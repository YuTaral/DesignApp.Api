# DesignApp.Api

Backend for **DesignApp**, an AI room styler. Users build a room in 3D (or start from a photo, which the AI reads into a 3D plan), furnish and restyle it, and the AI turns any view of it into a realistic photo; the photos are saved in designs.

The React frontend lives in the separate `DesignApp.Web` repository.

## How the AI works

1. **Build or read a room.** A room is built on a floor plan (walls, floor, windows, doors and furniture from a catalog),
   or read from a photo: Claude (vision) reads the room's type, size, surfaces and objects, and its finish (ceiling and
   trim colors, floor material, paint sheen, light), architecture (ceiling style, mouldings, wainscot, casings) and kitchen
   and bathroom fittings (fronts, handles, hardware, sink, tap, basin, tile pattern) into a plan, which is tidied
   (overlaps moved apart, wall-side furniture pushed back) and opens in the builder beside the photo. Sample houses
   work the same way: their photos are read like uploads.
2. **Describe objects.** Claude Haiku turns a description ("a black floor lamp") into an object to place.
3. **Photograph it.** The builder's 3D view, each object's box and a prompt written from the plan go to FLUX 3 Image
   Klein on fal.ai, which draws a realistic photo; SkiaSharp then brings the photo's colors back to the plan's. An
   object whose name says another material than its own ("black mesh office chair" in cognac leather) is named in the
   prompt without it, so the photo shows the material picked.
   Photos can be changed in words, and one is the room's photo in its design.

Every AI provider sits behind an interface, with free fakes for development and tests.

## Stack

- ASP.NET Core 10 Minimal APIs, OpenAPI with the Scalar docs UI
- Aspire for local orchestration, OpenTelemetry traces, health checks and resilience
- PostgreSQL via EF Core (snake_case schema, migrations in `Infrastructure/Database/Migrations`)
- S3-compatible storage for photos and masks through the AWS SDK: RustFS locally, any S3 service in the cloud
- SkiaSharp for photo processing: uploads are validated, turned upright, scaled to at most 4096 px, converted to sRGB JPEG and stripped of metadata (including GPS location)
- ASP.NET Core Identity accounts (email and password, or Google) with password reset by email, in a secure cookie, with a private guest id per browser before sign-in
- Rate-limited uploads and sign-in attempts, RFC 9457 problem details for every error
- xUnit unit tests, and integration tests against real Postgres and RustFS containers (Testcontainers); CI on GitHub Actions

## Solution layout

```
src/
  DesignApp.AppHost          Aspire orchestration: Postgres, the API and the web app
  DesignApp.ServiceDefaults  Telemetry, health checks, HTTP resilience
  DesignApp.Api              HTTP endpoints, auth, CORS, OpenAPI
  DesignApp.Application      Use cases and the interfaces the AI providers implement
  DesignApp.Domain           Rooms, room plans, photos and designs
  DesignApp.Infrastructure   Database, storage and AI provider clients
tests/
  DesignApp.UnitTests        Domain, use case, imaging and AI-provider tests
  DesignApp.IntegrationTests The real API against Postgres and RustFS containers
```

Fixed values (limits, durations, setting keys, routes, cookie and header names, table names and
the messages people see) live in each project's `Constants` class at its root, in nested groups
such as `Constants.Photos` or `Constants.Messages`. Add a new value there first and reference it;
don't write it inline. Texts with values are small methods, such as `Constants.Messages.UnknownAiMode(mode)`.
Exceptions: developer-only exception texts, logger templates and math constants stay where they are used.
Enums are part of it: `AiMode`, `RoomType`, `ItemShape` and the room builder's other choices are nested in the
Domain's `Constants`; files that use them add `using static DesignApp.<Layer>.Constants;`.

Domain, Application and Api are grouped by **type**, one folder per kind of class:

| Project | Folders |
|---|---|
| Domain | `Entities/` (Room, RoomPlan, PhotoTake, Design, DesignRoom), `Objects/` (value objects such as `HexColor`, `PlanItem`, `RoomFinish`), `Extensions/`, `Exceptions/` |
| Application | `Interfaces/` (every port: repositories, file storage, current user, AI, imaging), `UseCases/` (one sealed class per use case, in `Designs/`, `Plans/` or `Rooms/` by the entity it changes, such as `UploadRoom` and `BuildPlanFromRoom`), `Objects/` (the records passed between steps), `Helpers/` (`GuestIds`, and `RoomRemover`, which several use cases share) |
| Api | `Endpoints/`, `Requests/`, `Responses/`, `Services/`, `Middleware/`, `Setup/`, `Helpers/` |

Infrastructure is grouped by **technology** instead (`Ai/`, `Background/`, `Database/`, `FileStorage/`, `Photos/`...),
because there the code that changes together is the code around one technology. A use case takes only the
services it needs. Each top-level folder is a namespace, such as `DesignApp.Application.UseCases`; subfolders such as
`UseCases/Designs` don't add to it.

Every type has its own file named after it, small records and interfaces included (`StoredFile.cs` next to
`IFileStorage.cs`). The one exception is `Objects/Result.cs`, which keeps `Result<T>` with its `Result` helper.

Inside Infrastructure's technology folders, interfaces sit in an `Interfaces/` subfolder (such as
`Ai/Interfaces/IAiSettingsStore.cs`) and records and static helpers in an `Objects/` subfolder (such as
`Database/Objects/OptionalJson.cs`); those subfolders don't change the namespace.

## Running locally

Requirements: .NET 10 SDK and Docker Desktop (running).

Clone both repositories into the same parent folder, so the AppHost can find the frontend:

```
DesignApp/
  DesignApp.Api/
  DesignApp.Web/
```

```bash
dotnet run --project src/DesignApp.AppHost
```

The Aspire dashboard opens with links to the API, the API docs (`/scalar`), the web app, the storage console and the test inbox (http://localhost:8025), which catches the emails the app sends until a mail server is set. Postgres and storage run as persistent containers, so data survives restarts. The database is migrated automatically on startup in Development.

### Endpoints

The full list, with request and response shapes, is in the Scalar docs at `/scalar` in Development.

| Method | Path | What it does |
|---|---|---|
| `GET` | `/api/account` | Whether the browser is signed in, and as whom |
| `GET` | `/api/account/options` | The other ways to sign in: Google's client id, when set up |
| `POST` | `/api/account/google` | Sign in with Google's token, creating or linking the account |
| `POST` | `/api/account/forgot-password`, `/reset-password` | Email a link to choose a new password, and set it |
| `POST` | `/api/account/sign-up`, `/sign-in`, `/sign-out` | Create an account or sign in (email and password; the browser's guest rooms move into the account), or sign out |
| `POST` | `/api/rooms` | Upload a photo (multipart field `photo`; JPEG, PNG or WebP up to 15 MB; optional `ai`) and create a room; nothing runs on it yet |
| `GET` | `/api/rooms/{id}` | The room: its photo, size, AI and the plan, photos or panorama it has |
| `GET` | `/api/rooms/{id}/photo` | The room's photo (with `?set=` once it has photos to choose from) |
| `POST` | `/api/rooms/{id}/plan` | Read the room's photo into a new room plan (one Claude call with the real AI); an optional body names the design its photos go into |
| `GET` | `/api/builder/catalog/{roomType}` | The room builder's windows and doors and things to hang on walls (every room: a painting, a mirror, a wall shelf; and the room type's own, such as upper cabinets and a cooker hood in a kitchen) and the 10 most common objects of a room type, each in three variations (sizes and shapes: L-shaped and P-shaped corner sofas, round tables and rugs...), with usual sizes (cm), colors and a window's or hung thing's height above the floor. Room types: living room, bedroom, kitchen, bathroom, dining room, home office, kids' room, open-plan living, hallway, laundry room, walk-in closet and studio; a type can borrow another's objects in `catalog.json` (`borrows`), so an open-plan room offers the kitchen's units, the dining table and the sofa written once |
| `POST` | `/api/plans` | Start a room to build: type, walls (m), colors and floor type (`?ai=` Fake or Real). Unless `furnish` is false it starts with a suggested layout sized for the room: a door, windows with glass of about a tenth of the floor area, and the room type's main furniture with the usual clearances |
| `GET`, `PUT` | `/api/plans/{id}` | A built room: read it, or save its name, walls, colors, floor type, the number of the wall its photo looks at (`view`) and where the camera stands to look at it (`corner`: `None` straight across from its middle, or the near `Left` or `Right` corner, looking diagonally across the room), and objects (positions and sizes in cm; a window, door or hung thing has a `wall` number, its place along it and its `elevation`, and a hung thing's `depth` is how far it sticks out). Its `outline` is its walls' corners in cm, clockwise from the top-left one at 0, 0, with walls that turn at right angles (L, T and U rooms, alcoves); walls are numbered from that corner, so a rectangle's are 0 back, 1 right, 2 front, 3 left. A save without an `outline` makes a `width` × `length` rectangle |
| `POST` | `/api/plans/{id}/describe` | Turn a description into an object to place (Claude Haiku with the real AI) |
| `POST` | `/api/plans/{id}/generate` | Turn the room's 3D view (multipart `guide`) into a photo: a Generate run's first photo makes a room, and the others (`roomId`) are added to it to choose from, each with its `note` (its view); a signed-in user's room goes into the plan's own design (`designId` on the plan). The prompt is written from the plan with every size and place as the photo sees them, and forbids anything else; optional `style` (Boho, Scandinavian…) and `instructions` fields add the user's choice; `boxes` (a JSON list of each object's box in the 3D view, as the app sends it) keeps the image model to the plan's layout; `seed` makes the photo repeatable, to compare changes fairly; `view` and `corner` make it of another view than the room's own (the app makes photos of several views at once this way; the room keeps its own view); FLUX 3 Image Klein on fal.ai draws it, with each object's decorations; `look` is `Exact` (the 3D view's look) or `Realistic` (a real photograph, the 3D view drawn as a flat layout sketch for positions only, with no plank pattern on the floor), both with their colors corrected back to the plan; furniture the camera would stand in is left out of the 3D view and the prompt; a run's later photos (`roomId`, `referenceBoxes`) copy every object from its first photo, so all views show the same room |
| `POST` | `/api/plans/{id}/panorama` | A 360-degree photo of the room from one spot (`spotX`, `spotY`, multipart `guide` twice as wide as tall), as a new room whose photo is the view straight ahead; more views are saved from it without AI. Takes `style`, `look`, `instructions`, `boxes`, `masks` and `replaces` as above, and `roomId` with `referenceBoxes` to put it into a run's room instead, every object copied from that room's first photo, so the 360-degree photo matches the run's views |
| `GET` | `/api/rooms/{id}/takes` | The room's photos to choose from (a Generate run's photos and their AI changes), oldest first; `chosenTakeId` on the room is its photo |
| `GET` | `/api/rooms/{id}/takes/{takeId}/photo` | One of those photos (it never changes) |
| `POST` | `/api/rooms/{id}/takes/{takeId}/change` | Have the room's AI make a new version of a photo with a change in the user's words (`instructions`); paid with the real AI |
| `POST` | `/api/rooms/{id}/takes/{takeId}/choose` | Make a photo the room's photo, the one its design and lists show |
| `POST` | `/api/rooms/{id}/plan-design` | Put a room of a plan's photos into the plan's own design (an account's; for a guest's photos after signing in) |
| `GET` | `/api/palettes` | The paint palettes (RAL Classic) with each paint's code, name and on-screen color, offered in the builder's color choices |
| `GET` | `/api/library` | The built-in sample houses with their rooms |
| `GET` | `/api/library/{design}/cover` | A house's cover: its first six rooms in two rows of three, made once and kept in memory |
| `GET` | `/api/library/{design}/{room}/{layout}/photo` | The photo of one layout of a library room |
| `GET` | `/api/library/{design}/{room}/{layout}/thumbnail` | A 640 px copy of that photo for lists, made once and kept in memory |
| `POST` | `/api/library/{design}/{room}/{layout}/plan` | Read a layout's photo into a new room plan of the visitor (`?ai=`, and the same optional body as a room's), as for an uploaded photo |
| `GET` `POST` | `/api/designs` | List the account's designs, or create one from a room |
| `GET` `PUT` `DELETE` | `/api/designs/{id}` | Open a design, change its name and description, or delete it with its rooms |
| `POST` | `/api/designs/{id}/rooms` | Add one of the account's rooms to a design |
| `DELETE` | `/api/designs/{id}/rooms/{roomId}` | Remove a room from a design (which deletes it) |

### Designs and rooms

A design has a name, an optional description (up to 300 characters) and 1 to 20 rooms, each with its photos. A room belongs to at most one design. Rooms are only kept inside a design: removing a room from its design deletes it (photo and all), deleting a design deletes its rooms, and an upload that isn't added to a design within 24 hours is deleted by a background job that runs every hour. A design always keeps at least one room; to remove the last one, delete the design.

### The built-in library

Visitors can start without a photo: the library holds ready-made **sample houses**, one style each. Every room
has one or more **layouts** (different photos of it, such as three kitchens). There
are four houses, each with seven rooms of three layouts: **Minimalist**, **Industrial loft**, **Mid-century
modern** and **Bohemian** (about 86 MB of photos in all). The files ship inside the API as embedded
resources, in `src/DesignApp.Infrastructure/Library/<design>/`:

- `design.json`: the id (the folder's name), name, style, description, list order and the rooms (id, title and
  layout ids, the first being the default);
- per layout, in the room's folder: `<layout>.jpg` (the processed photo; its size is read from it).

Opening a layout copies its photo into an ordinary room of the visitor and reads it into a plan, as for an upload;
from there it is like any photo (deleted after 24 hours unless its plan's photos go into a design).

To add a style or a layout: make the photos (`AiLab generate`, below), save each as `<layout>.jpg` in the room's
folder and list the layout in `design.json`. A new style is a new folder; no code changes. The unit tests check
that every listed layout has a readable photo of the size listed.

### Accounts and guests

Visitors can build rooms and read photos without an account: each browser gets its own random guest id in an HTTP-only cookie (`designapp.guest`), so guests never see each other's rooms. Signing up or signing in moves that browser's rooms into the account, so nothing made before signing in is lost; signing in from several browsers brings all their rooms together. Saving designs needs an account.

Accounts are ASP.NET Core Identity users in Postgres, signed in with a 30-day sliding cookie (`designapp.session`). Both cookies are HTTP-only, Secure and SameSite=Lax, so other sites can't send them with a form post. Passwords need at least 8 characters; 5 wrong passwords in a row lock an account for 5 minutes, and each address gets 20 sign-up or sign-in attempts per 10 minutes (`RateLimits:AccountAttemptsPer10Minutes`). A wrong email and a wrong password get the same answer. There is no email confirmation at sign-up yet.

**Password reset:** "Forgot password?" emails a link that works once, for an hour, and gives the same answer for any email (one email a minute per account, and 5 requests per hour per address, `RateLimits:EmailsPerHour`). The link leads to `Web:PublicUrl`. A new password signs out the account's other browsers within 30 minutes. Email goes over SMTP. Locally every email lands in a Mailpit test inbox, so nothing leaves the PC, until a mail server is set (made-up addresses such as `@example.com` still go to the inbox, so the browser tests keep working). For Brevo, with a verified sender as `From` and an SMTP key (not an API key) as the password:

```bash
dotnet user-secrets --project src/DesignApp.Api set Email:Host smtp-relay.brevo.com
dotnet user-secrets --project src/DesignApp.Api set Email:Port 587
dotnet user-secrets --project src/DesignApp.Api set Email:From "DesignApp <verified sender>"
dotnet user-secrets --project src/DesignApp.Api set Email:UserName <SMTP login>
dotnet user-secrets --project src/DesignApp.Api set Email:Password <SMTP key>
```

**Google sign-in:** off until `Google:ClientId` is set. Create an OAuth client ID of type "Web application" in Google Cloud Console with the web app's address as an authorized JavaScript origin (`http://localhost:5173` and `http://localhost` locally); no client secret is needed:

```bash
dotnet user-secrets --project src/DesignApp.Api set Google:ClientId <client id>
```

Google joins an existing account only for addresses it runs (Gmail, Google Workspace). If that account's email was never proven, its password is removed, since someone else may have signed up with the address.

### Database migrations

The EF Core tool is pinned in `dotnet-tools.json`:

```bash
dotnet tool restore
dotnet ef migrations add <Name> --project src/DesignApp.Infrastructure --startup-project src/DesignApp.Infrastructure --output-dir Database/Migrations
```

### AI providers and secrets

In Development the API uses **fake AI providers** by default (`Ai:UseFakes` is `true` in `appsettings.Development.json`): a photo is read as the same sample living room, a description becomes a matching catalog object, and a "photo" of a built room is its 3D view. Each step waits briefly (`Ai:FakeStepDelay`) so the progress UI is visible. The whole app runs without API keys and at no cost. The tests use the same fakes, with no delay.

To call the real Claude and FLUX models, store the keys with user secrets (they are never committed):

```bash
dotnet user-secrets --project src/DesignApp.Api set "Ai:AnthropicApiKey" "<your key>"
dotnet user-secrets --project src/DesignApp.Api set "Ai:FalKey" "<your key>"
```

With the keys set, the upload page shows a **Fake AI / Real AI** switch (`Ai:AllowAiSwitch`, on in Development only), so each photo or plan can use either without restarting. Fake is the default; the choice lasts for the browser tab, and `GET /api/ai` says what the API can use. Setting `Ai:UseFakes` to `false` makes the real AI the default instead.

If your Anthropic key belongs to the organization rather than a workspace (it starts with `sk-ant-usr-`), also set `Ai:AnthropicWorkspaceId` to the workspace's id (`wrkspc_...`, shown in the Claude Console under Settings > Workspaces).

Outside Development the fakes are off and there is no switch: every run uses the real AI, and the API refuses to start without both keys. Reading a photo into a plan is one Claude call (about 2 cents); a photo of a built room is about 1 cent on FLUX.

### Tuning the AI (the `ai_settings` table)

How the real AI is tuned lives in the database, in the one-row `ai_settings` table, so it can change without a rebuild or restart: each run reads the row. The migration seeds it with the built-in defaults (`Constants.Ai.Defaults` in the Infrastructure project), so a fresh database behaves exactly like the code.

| Column | Default | What it does |
|---|---|---|
| `image_endpoint` | `https://queue.fal.run/blackforestlabs/flux-3/klein/edit-image` | The room builder's image model, which turns the 3D view into a photo with the objects' decorations. FLUX 3 Image Klein is $0.009 a photo, decorations included, and kept the camera, sizes and colors best in a November 2026 test against FLUX Kontext dev, Seedream 5.5, MAI-Image-2.5, Muse Image and H3-Image. Another model must take the same request (`image_urls`, `image_size`). |

Until there is an admin app, change it in pgAdmin (the Aspire dashboard shows the database's connection details). The API keys are not in this table; they stay in user secrets. An endpoint that isn't https fails the run with the reason in the log, so a typo never sends a broken request. If the row is deleted, the built-in defaults are used (with a warning in the log) until a row with id 1 is inserted again.

## Tests

```bash
dotnet test DesignApp.slnx
```

The integration tests start throwaway Postgres and RustFS containers, so Docker must be running.

The browser passes live in the web repository: with the app running, `npm run e2e` in `DesignApp.Web`
runs them in Firefox against the five sample photos.

## Tools

- `tools/docs`: builds the two Word documents next to the repositories (`npm install` once, then
  `npm run docs`). The Class Reference is generated from the code's XML documentation comments, so it
  always matches the commit it follows.
- `tools/AiLab photo-plan <folder> <photo>... [--yes | --replay]`: Build in 3D on photos outside the API (paid with
  `--yes`: one Claude call a photo; `--replay` reads earlier answers again for free). `edit`, `fill` and
  `compare-images` try image models. Run with `dotnet run --project tools/AiLab -- ...`; keys come from the API's
  user secrets.
- `tools/AiLab generate <prompts.json> <folder> [--rooms a,b] [--candidates n] [--reference <photo>] [--yes]`:
  makes library photos with an image model on fal (the prompts file sets the model, size, price per image and the
  house's shared style; `library/<style>/prompts.json` made each house). Without `--yes` it only prints
  what it would make and the cost; with it, it is **paid**. The first room is made from text; `--reference` makes
  the others from the chosen photo so the whole house matches.
- `tools/hooks/build-check.sh`: a Claude Code Stop hook (set in `../.claude/settings.json`) that builds the
  solution when a turn ends with uncommitted C# changes and sends any errors back.

## Third-party licenses

All dependencies are MIT or Apache-2.0 licensed.

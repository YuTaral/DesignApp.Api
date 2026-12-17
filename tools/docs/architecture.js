// Builds "DesignApp - Architecture Overview.docx": the system design explained at a high level.
const { d, styles, numbering, p, h1, h2, bullet, step, title, table, footer } = require('./common')
const { Document, Packer } = d

// Portrait A4, 2 cm margins: usable width 11906 - 2*1134 = 9638.
const children = [
  ...title('DesignApp: Architecture Overview', 'How the system is put together, and why'),

  h1('1. What the system does'),
  p('DesignApp is an AI room styler. The user builds a room in 3D (walls, floor, windows, doors and furniture from a catalog), or starts from a photo, which the AI reads into a 3D plan. They furnish and restyle it, and the AI turns any view of it, or a 360-degree view, into a realistic photo that can be changed in words. Ready-made sample houses are another way to start. Anyone can try it without an account; signing in saves rooms and their photos into designs that open again on any device. Photos and uploads that are never saved into a design are deleted after a day.'),
  p('Two things shape the whole design:'),
  bullet('**A live 3D builder.** Dragging furniture, changing a wall color and looking around the room happen dozens of times per second, so they must run in the browser.'),
  bullet('**Paid, swappable AI.** Reading a photo costs about 2 cents and a photo of a room about 1 cent, and the models keep improving, so every AI sits behind an interface with a free fake for development and tests.'),

  h1('2. The big picture'),
  p('The system has three parts that run side by side, started together by .NET Aspire with one F5 in Visual Studio, and it calls a few outside services:'),
  table(['Part', 'Role', 'Technology'], [
    ['Web app', 'Everything the user sees: the room builder with its floor plan, wall, ceiling and 3D views, the photos, sample houses, My designs, sign-in and password reset. Runs entirely in the browser.', 'React 19 single-page app, three.js, TanStack Router and Query, Zustand'],
    ['API', 'Accounts and guests, room plans, photos and designs, calls to the AI, and image processing. Serves JSON and images.', '.NET 10 Minimal APIs, ASP.NET Core Identity, EF Core, SkiaSharp'],
    ['Storage', 'Accounts, plans, rooms and designs in a database; photos as files.', 'PostgreSQL, RustFS (S3-compatible)'],
    ['AI services (external)', 'Claude reads a photo into a plan and turns a typed description into an object; an image model draws the photos.', 'Anthropic API (Claude Sonnet 5.5 and Haiku 5.5), fal.ai (GPT Image 2.5 Flare)'],
    ['Email and sign-in (external)', 'Password reset links go out by email (locally into a test inbox, so nothing leaves the PC); Google can sign people in once its client id is set.', 'SMTP (Mailpit locally), Google sign-in'],
  ], [1900, 4600, 3138]),

  h2('How a room becomes a photo'),
  step('**Start a room.** The user picks the room type, its walls and floor and gets a suggested layout, or uploads a photo or opens a sample house\'s one. An uploaded photo is cleaned first (upright, sRGB, metadata and location removed).'),
  step('**Reading a photo.** Claude reads the room\'s type, size, surfaces, finish, fittings and objects into a plan. The plan is tidied (overlaps moved apart, wall-side furniture pushed back) and opens in the builder beside the photo.'),
  step('**Building in the browser.** Everything is edited locally on the floor plan, a wall, the ceiling or in 3D, with undo; the plan is saved to the API. A typed description ("a black floor lamp") becomes an object to place.'),
  step('**Generating a photo.** The browser renders the chosen views and sends each one with the box of every object. The API writes a prompt from the plan, with sizes and places as that view sees them, and the image model draws the photo; SkiaSharp then brings its colors back to the plan\'s. Later views copy the objects from the first one, so they show the same room.'),
  step('**Choosing and changing.** A run\'s photos are kept side by side. The user can ask for a change in words, which makes a new version, and picks the one that represents the room. A 360-degree photo can be looked around, and any view of it saved without another AI call.'),
  step('**Saving.** A signed-in user\'s photos go into the plan\'s design. Removing a room from a design deletes it; a room never saved into a design is deleted after 24 hours.'),

  h1('3. Backend: Clean Architecture'),
  p('The API is split into four layers. Each layer may only depend on the layers inside it, so the core rules never know about databases, HTTP or AI vendors.'),
  table(['Layer', 'Contains', 'Depends on'], [
    ['Domain (center)', 'The business rules: room plans and their items, rooms and their photos, designs, colors, walls and outlines. Pure C#.', 'Nothing'],
    ['Application', 'One class per use case, in the UseCases folder (Designs, Plans or Rooms, by the entity it changes), such as creating a plan, building a plan from a photo, generating a room\'s photo or saving a guest\'s rooms to the account; next to it the interfaces they need: "something that reads a photo into a plan", "something that stores files", "who is the current user".', 'Domain'],
    ['Infrastructure', 'The real implementations of those interfaces: Claude, FLUX on fal.ai, the fake AIs, Postgres (with Identity\'s account tables), S3 storage, image processing, email, the Google check and the cleanup worker.', 'Application, Domain'],
    ['Api (outside)', 'HTTP endpoints, JSON shapes, sign-in and guest cookies, password reset and Google accounts, error handling, rate limits, wiring everything together.', 'All of the above'],
  ], [2200, 5600, 1838]),
  p('This is also called "ports and adapters": the Application layer defines ports (interfaces), and Infrastructure plugs adapters into them. Swapping the image model, or S3 for Azure Blob Storage, means writing one new adapter; no use case changes.'),

  h2('The ideas that matter most'),
  bullet('**The domain guards itself.** The entities check their own values, such as walls that turn at right angles or a design\'s number of rooms, so bugs elsewhere can\'t create an impossible room.'),
  bullet('**Expected problems are values, not exceptions.** A photo the AI can\'t read or a design that is full comes back as a refusal with a message for the user. Exceptions are reserved for real failures, which users never see the details of. A request the browser abandoned (a page left mid-load) simply ends, without an error.'),
  bullet('**The AI is chosen per room.** Each room and plan records whether the fake or the real AI serves it. The fakes are free and quick; production always uses the real AI. In development Claude\'s part can go through Claude Code on the developer\'s PC, so it runs on their Claude subscription rather than the paid API; that route is refused outside development.'),
  bullet('**Photos are never overwritten.** Every generated photo and every change is stored as its own file, and the room points at the chosen one. Database rows carry a version stamp, so two requests can\'t silently overwrite each other.'),
  bullet('**Only saved rooms are kept.** Removing a room from its design deletes its row and files; deleting a design deletes its rooms; and a background job deletes rooms that weren\'t saved to a design within 24 hours, so storage only holds what users chose to keep.'),
  bullet('**Accounts without walls.** Visitors try everything as a guest: each browser gets its own private guest id in a cookie. Signing up or in moves that browser\'s rooms into the account, so nothing is lost. Accounts use ASP.NET Core Identity with an HTTP-only, Secure, SameSite=Lax cookie; wrong passwords lock an account for a few minutes. A forgotten password is reset through an emailed link that works once, for an hour, and asking for it never says whether an email has an account. "Continue with Google" accepts only a token Google made for this app; it joins an existing account only for addresses Google runs, and removes the old password of an account whose email was never proven. The use cases only see "the current user", so they don\'t know about cookies at all.'),
  bullet('**The image model is set in the database.** Its address is in the one-row `ai_settings` table, read at each run, so another model with the same request needs no rebuild. The keys stay in secrets.'),
  bullet('**Costs are bounded.** One Claude call reads a photo and one image call draws a view, a paid image call is never retried on its own, and uploads, sign-in attempts and reset emails are rate-limited.'),
  bullet('**Every fixed value has one home.** Limits, durations, setting keys, routes, cookie and table names and the messages people see live in a `Constants` class per project, never written inline. Enums live there too, such as `RoomType` and `AiMode` in the Domain. The web app keeps its own in `src/lib/constants.ts`, and its limits name the API constant they follow.'),

  h1('4. Frontend: a single-page app'),
  p('The web app is organized by feature (builder, photos, designs, library, paints, upload, account) rather than by technical type. The builder, the largest feature, groups its files by kind: `models` (the 3D model of each object), `scene` (the 3D scene, textures and 360° views), `catalog` (each room type’s objects and designs), `room` (the plan’s store and geometry), `hooks`, `inspector`, `views` and `photo`. It keeps three kinds of state apart:'),
  bullet('**Server state** (the account, plans, rooms and their photos, designs) lives in TanStack Query, which caches, retries and refetches; signing in or out fetches everything again.'),
  bullet('**Builder state** (the plan being edited, the selection and the undo history) lives in one Zustand store, which the floor plan, wall and 3D views all draw from.'),
  bullet('**The 3D scene** is three.js, built from the plan outside React; the same scene renders the views sent to the image model, so the photo starts from exactly what the user sees.'),
  p('Only the home page is in the first load; every other page, and the 3D engine with the builder, loads when it is opened.'),

  h1('5. Why not MVC?'),
  p('MVC (Model-View-Controller) suits apps where the server renders a page for every click: forms, lists, admin screens. DesignApp is mostly a live 3D builder plus paid AI calls, which MVC isn\'t built for.'),
  table(['Need', 'Classic server-side MVC', 'What DesignApp does'], [
    ['Drag furniture and look around in 3D', 'Each change is a request and a new page', 'The browser does it alone with three.js'],
    ['Swap or fake the AI', 'AI calls usually sit in controllers or services', 'Use cases talk to interfaces; adapters are swapped'],
    ['Test without database or AI', 'Hard when logic lives in controllers', '247 unit tests run in memory in under a minute'],
    ['Future mobile app', 'Pages can\'t be reused', 'The same JSON API serves any client'],
  ], [2700, 3400, 3538]),
  p('**The trade-off:** this architecture is heavier. There are more projects and files, a change often touches several layers, and there is more indirection to follow. For a small app with simple forms, MVC or Razor Pages would be the simpler and better choice. Here it pays off because of the 3D builder, the swappable AI providers and the testing.'),

  h1('6. How it is tested'),
  bullet('**Unit tests (247)** run the domain rules, use cases, image processing, guest ids, the 24-hour cleanup and the AI and Google request handling in memory, with fakes.'),
  bullet('**API tests (57)** start the real API against real Postgres and storage containers, with the fake AI: uploads, room plans, photos, accounts and guests, password reset and Google sign-in (with email and Google faked), designs, the sample houses and two writers saving the same room.'),
  bullet('**Browser tests** drive Firefox against the developer\'s own running app: building rooms, the catalog and shapes, openings, tiles and presets, photos and designs, the sample houses, accounts with a real reset through the test inbox, keyboard focus and requests abandoned mid-load.'),
  bullet('**Paid AI** is never called by tests. Real runs are done by hand, on purpose, with the AiLab tool or the app\'s Real AI switch.'),

  h1('7. What comes next'),
  bullet('**Account basics:** email confirmation at sign-up, and a real mail provider in place of the test inbox.'),
  bullet('**Going live:** hosting the API, database and storage in the cloud, with the real AI and its limits always on, the live address set for Google and emailed links, and the keys that protect sign-in cookies kept between deployments.'),
]

const doc = new Document({
  creator: 'DesignApp', title: 'DesignApp: Architecture Overview', styles, numbering,
  sections: [{
    properties: { page: { size: { width: 11906, height: 16838 }, margin: { top: 1134, bottom: 1134, left: 1134, right: 1134 } } },
    footers: footer('DesignApp: Architecture Overview'),
    children,
  }],
})
/** The document's bytes. */
module.exports = async () => ({ buffer: await Packer.toBuffer(doc) })

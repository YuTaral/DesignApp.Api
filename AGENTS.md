# Agent instructions (DesignApp.Api)

For any coding agent (Codex, Cursor, Copilot, Claude Code...). The project's rules live in **`CLAUDE.md`** in this
folder: read it first and follow it exactly. It covers the commands, the house rules (commits, Word files, secrets,
paid AI, testing), and the code conventions. The React frontend is the sibling repo `../DesignApp.Web`, with its own
`CLAUDE.md`, `AGENTS.md` and the style guide `DESIGN.md`; the two repos are always changed and tested together.

Below are the working habits the user has asked for. They come from earlier sessions and are not written anywhere
else in the repo. They apply to both repos.

## Before you start

- Never commit or push without the user's explicit OK for that commit; "commit" means commit only. After every
  commit, regenerate the Word files (`cd tools/docs && npm run docs`).
- Real AI runs (Claude, FLUX on fal.ai) cost money: ask first, with a cost estimate (a Klein photo is about 1 cent,
  reading a photo into a plan with Claude about 2 cents). Plans must be created with `?ai=Real` or the "photo" is the
  fake AI's copy of the 3D view. Development uses the fakes.
- Secrets live only in user secrets (`Ai:AnthropicApiKey`, `Ai:FalKey`). Check them by name; never print them.
- Another task's uncommitted changes may be in the working tree. Don't revert or commit them; say which files both
  tasks touch.

## Writing code

- Reuse before you write: look for code that already does the same thing and share it (Application `Helpers/`,
  Infrastructure `Objects/`, test `TestDoubles/`, web `src/components/`, e2e `e2e/ff.mjs`). Before reporting, scan the
  changed code for duplication with `npx jscpd` (min 40 tokens, 5 lines; migrations excluded).
- Keep each file's line endings and byte-order mark as they were.

## Testing (the user's way)

1. Test on the user's own run: Visual Studio, `DesignApp.AppHost` as the startup project, F5 with the `https`
   profile, at **http://localhost:5173**. Never start a second AppHost from the command line. After backend changes,
   restart that run (Debug menu, then Restart; or the green **https** button when it is stopped), and confirm the API
   process really restarted. If you can't control Visual Studio, ask the user to.
2. Look at the changed UI yourself first: screenshots of every new or changed control at desktop and phone width,
   light and dark (`../DesignApp.Web/tools/design-tests/ui-sweep.mjs` and `ui-dialogs.mjs`). Fix cut-off labels,
   overflow, overlap and contrast before running the tests.
3. Hunt for bugs: try to break the change, not only the main path. Cover edge cases (empty and long values, limits,
   other room types, rotated or L-shaped objects, near corners), interactions (undo, zoom, room shape, copy and paste,
   other tabs), reload and navigation, and the console.
4. Run the tests: `dotnet build` / `dotnet test` (with `--artifacts-path <temp folder>` while the F5 run locks `bin`),
   and `npm run e2e` in `DesignApp.Web` (Firefox passes, using the five sample photos in
   `C:\Users\yutar\Desktop\DesignApp\rooms`). In tall dialogs the passes click with `clickInDialog`; after adding
   catalog objects, update the catalog counts the tests check.
5. Afterwards, check Visual Studio didn't pause and leave the user's run running.
6. Report what you checked, on which run, what the bug hunt covered and found, and what was not covered.

## Photo pipeline (don't break it)

Every view of a Generate run, and its 360° view, must show the same room. That relies on:

- a flat sketch guide for the Realistic look;
- the run's first photo sent as the reference, with whole-object boxes;
- color masks;
- leaving out furniture within 30 cm of the camera;
- the "keep bare floor bare" prompt line.

Re-test any change to photo code with two views of one room (about 2 cents, with the user's OK).

## Design tests

To test a room type, research its top 5 current designs, build each by hand in the room builder, and photograph it
with the Realistic look. Then send the user a sheet (original | 3D build | photo) and list what the app can't do yet.
The scripts are in `../DesignApp.Web/tools/design-tests/` (see its README).

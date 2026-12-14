---
name: run-app
description: Launch the I Did The Thing MAUI Blazor app on Windows and drive its UI over WebView2 remote debugging with Playwright (phone-size viewport, clicks, form fills, screenshots), with backup/seed/restore of the local SQLite database. Use to run the app, screenshot it, or verify a UI change in the real app.
---

# Run and drive I Did The Thing

The Windows target is a MAUI window hosting WebView2. Starting it with a WebView2 remote debugging port lets Playwright attach over CDP and drive the Blazor UI like a browser page. There is no hot reload: after any code change, stop the app and launch it again.

Paths below are relative to the repo root. `SKILL_DIR` is `.claude/skills/run-app`.

## 1. One-time driver install

```bash
[ -d .claude/skills/run-app/driver/node_modules/playwright-core ] || npm install --prefix .claude/skills/run-app/driver
```

No browser download is needed; it attaches to the app's WebView2.

## 2. Protect the real database

The app's database is the unpackaged MAUI data dir: `%LOCALAPPDATA%\User Name\com.ididthething.app\Data\ididthething.db3` (`python -I .claude/skills/run-app/scripts/db.py where`). With the app stopped, move it aside before testing:

```bash
python -I .claude/skills/run-app/scripts/db.py backup
```

This refuses if a backup already exists, so an earlier run's backup is never overwritten. Always run `restore` at the end (step 6).

## 3. Launch

Run in the background (Bash tool, `run_in_background: true`), log to the session scratchpad:

```bash
cd src/IDidTheThing.App && WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS="--remote-debugging-port=9222" dotnet run -f net10.0-windows10.0.19041.0 > "<scratchpad>/app.log" 2>&1
```

Then wait for the page (first build takes a minute or two):

```bash
bash .claude/skills/run-app/scripts/wait-ready.sh
```

The app runs migrations on startup, so a fresh database exists once it is ready.

## 4. Seed test data (optional)

```bash
python -I .claude/skills/run-app/scripts/db.py seed
```

Adds 3 reps, 6 keywords and about 60 entries across today, yesterday, the last two weeks of weekdays and two dates from last year (more than one page of 50, so Load more shows). It refuses if entries exist unless `--force`. The app reads on navigation, so switch tabs after seeding to see the data.

Other helpers:
- `db.py query "select ..."` prints rows, for checking what a filter should return.
- `db.py lock 60` holds an exclusive lock so writes fail. Run it in the background, then submit a form: the save fails after the 30 s SQLite busy timeout, which exercises error UI.

## 5. Drive it

Write a script in the session scratchpad and run it with `node`. Require the helper by absolute path so `playwright-core` resolves from the driver folder:

```js
const { connect, goTo, run, DESKTOP } = require('C:/dev/i-did-the-thing/.claude/skills/run-app/driver/lib.js');

run(async () => {
  const { page, setViewport, done } = await connect();
  await goTo(page, 'History');
  await page.screenshot({ path: '<scratchpad>/history.png' });
  await page.getByRole('button', { name: /Filters/ }).click();
  await page.locator('dialog[open]').waitFor();
  await page.keyboard.press('Escape');
  await setViewport(DESKTOP);
  await done();
});
```

Then Read each screenshot and look at it. A blank or wrong-page frame means something failed.

Notes:
- `connect()` sets a 390x844 phone viewport by default (`viewport: null` keeps the window size). The override only lasts as long as the CDP session, so every script has to set it again; `connect()` does that.
- Navigate with the bottom tab links (`goTo(page, 'Log' | 'History')`), not `page.goto`. Page URLs are `https://0.0.0.1/...`, and reloading restarts the Blazor app.
- Console errors, warnings and page errors are printed automatically.
- Prefer roles and labels for locators (`getByRole`, `#id` on labeled inputs); the UI is built to be screen-reader friendly, so these are stable.
- Blazor re-renders asynchronously: wait on an element or text, or add a short `waitForTimeout` after actions that hit the database.
- Never trigger `alert`/`confirm` dialogs; native `<dialog>` elements are fine.
- `done()` only disconnects; it does not close the app.

## 6. Clean up

1. Stop the app with TaskStop on the background task id. Confirm with `tasklist //FI "IMAGENAME eq IDidTheThing.App.exe"`.
2. Restore the database (the app must be stopped or the files are locked):

```bash
python -I .claude/skills/run-app/scripts/db.py restore
```

This deletes the test database and puts the original back, or just deletes it if none existed before.

## Troubleshooting

- `wait-ready.sh` times out: read the launch log. A build error shows there; a running copy of the app also makes the build fail because the exe is locked.
- Port 9222 answers but the title doesn't match: another WebView2 or Chrome instance owns the port. Use a different port in both the env var and `connect({ port })`.
- Android isn't covered here; this skill drives the Windows build only.

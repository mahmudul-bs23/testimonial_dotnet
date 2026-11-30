---
name: verify-app
description: Build, test, run and smoke-check the testimonial app end to end with Playwright MCP. Use after finishing a feature step or before committing/merging.
---

# verify-app

Verify the Testimonial app actually works — not just that it compiles.

## 1. Build and test (from repo root)
```
dotnet build TestimonialApp.sln
dotnet test TestimonialApp.sln --no-build
```
Stop and fix on any error or warning introduced by the change.

## 2. Start the app (background)
```
dotnet run --project src/TestimonialApp --launch-profile http
```
Wait until `http://localhost:5181` responds. Migrations apply on startup (SQL Server Express `BS-1025\SQLEXPRESS`, DB `TestimonialDb`).

## 3a. Scripted journey (fast, repeatable)
Serve `docs/` as a fake external site, then run the scripted browser journey (uses local Chrome):
```
python -m http.server 8080 --directory docs      # background
cd tests/e2e && npm install && node journey.mjs  # writes docs/screenshots/*.png, prints ✅/❌ per check
```

## 3b. Playwright MCP exploratory check (only the parts that exist so far)
Use a fresh unique email like `verify+<timestamp>@example.com`, password `Passw0rd!`.
1. Register → lands on dashboard / settings.
2. Settings: create page (name, slug `verify-<timestamp>`, brand color) → success message.
3. Open `/collect/<slug>` logged out (new context or after logout): submit without consent → validation error; submit valid → thank-you page.
4. Dashboard shows Total 1 / Pending 1. Testimonials list shows the item with **Pending** badge.
5. Approve it → **Published**. Try approving a no-consent testimonial (if one exists) → error message.
6. `/wall/<slug>` and `/embed/wall/<slug>` show the testimonial; page source must NOT contain the submitter email.
7. Resize to 375px wide and take a screenshot of the wall to check the responsive grid.
8. Ownership: register a second user, request `/dashboard/testimonials/<first id>` → 404.

Save screenshots for the README to `docs/screenshots/<nn>-<name>.png` when asked.

## 4. Report
List each check as ✅/❌ with a one-line note, then stop the background app process.

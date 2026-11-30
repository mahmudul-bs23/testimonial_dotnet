# Praiseboard — a small testimonial collection app

ASP.NET Core MVC (.NET 10) course project. A business signs up, creates one testimonial page, shares a collection link, approves incoming testimonials, and shows them on a public wall or embeds the wall on its own site with an iframe.

Requirements: [simple_testimonial_project_requirements.md](simple_testimonial_project_requirements.md) · Data model: [docs/data-model.md](docs/data-model.md) · Agent rules: [CLAUDE.md](CLAUDE.md)

![Public wall](docs/screenshots/13-wall-desktop.png)

---

## How to run

**Prerequisites:** .NET 10 SDK and SQL Server (Express, LocalDB or full).

```bash
git clone <this repo> && cd testimonial_dotnet
dotnet tool restore                     # installs dotnet-ef 10 (local tool)
```

Set the connection string in `src/TestimonialApp/appsettings.json` → `ConnectionStrings:DefaultConnection`. The default is
`Server=BS-1025\SQLEXPRESS;Database=TestimonialDb;Trusted_Connection=True;TrustServerCertificate=True`.
For LocalDB, use `Server=(localdb)\MSSQLLocalDB;Database=TestimonialDb;Trusted_Connection=True`.

```bash
dotnet ef database update --project src/TestimonialApp   # optional: the app also applies migrations at startup
dotnet run --project src/TestimonialApp                  # http://localhost:5181
```

Open http://localhost:5181 and click **Sign up free**. The app has no seed data: register, create your page, then open the collection link in a private window to submit a testimonial.

### Tests

```bash
dotnet test                       # 27 xUnit tests (consent rule, public query, slug/color/logo validation)
```

End-to-end browser journey (24 checks, and it regenerates every screenshot in `docs/screenshots`). It uses the Google Chrome already installed on the machine:

```bash
dotnet run --project src/TestimonialApp                      # terminal 1
python -m http.server 8080 --directory docs                  # terminal 2: fake "external website" for the embed
cd tests/e2e && npm install && node journey.mjs              # terminal 3
```

---

## Features

### Done ✅ (PRD acceptance checklist)

| Requirement | Where |
|---|---|
| Register, log in, log out (ASP.NET Core Identity) | `/Identity/Account/*` |
| Create one testimonial page (name, unique slug, description, logo, brand color) | `/dashboard/settings` |
| Share the collection link (copy button and a mailto share link) | `/dashboard/collect` |
| Public submission form without an account: consent required, honeypot, rate limit of 5 posts per minute per IP | `/collect/{slug}` |
| Submissions are saved as **Pending**, then a thank-you page is shown | `CollectionController` |
| Dashboard: total, pending, published and rejected counts, recent submissions, quick links | `/dashboard` |
| Testimonial list with All, Pending, Published and Rejected filters, search and pagination | `/dashboard/testimonials` |
| View and edit, approve, reject, and delete (with confirmation) | `/dashboard/testimonials/{id}` |
| A testimonial without consent **cannot be published** | `Testimonial.TryPublish` |
| Responsive public wall with only published and consented testimonials, branding, empty state, SEO meta | `/wall/{slug}` |
| Embed page with a copyable iframe snippet and live preview; the frameable public embed works on other origins | `/dashboard/embed`, `/embed/wall/{slug}` |
| Submitter email is never shown on the wall or embed | `PublicTestimonialViewModel` has no email field |
| Owners can't reach other users' data (404) | every query is scoped to the current user's workspace |
| EF Core migrations create the database | `Data/Migrations` |

Security essentials (PRD §8) were checked by a security-review subagent:

- antiforgery tokens on every POST
- `[Bind]` whitelists and ViewModels, with no entities bound from requests
- no `Html.Raw`
- strict hex validation for the brand color
- logo validation by size, extension, content type and file signature
- `X-Frame-Options: SAMEORIGIN` everywhere except `/embed/*` (`frame-ancestors *`)
- HTTPS redirection and HSTS in production

### Not done / limitations ⚠️

- **No emails.** Email confirmation is turned off and "Forgot password" won't send anything, because the PRD excludes email workflows.
- **Low-severity hardening items from the security review, left for deployment:**
  - Set `AllowedHosts` to the real domain.
  - Add `UseForwardedHeaders` behind a reverse proxy, otherwise the per-IP rate limit sees the proxy's IP.
- **Logos are stored on local disk** (`wwwroot/uploads`), which is fine for one server but not for scaled-out hosting.
- Things the PRD explicitly ruled out were not built: single-testimonial embeds, video, teams, billing, analytics and integrations.

---

## Screenshots

| | |
|---|---|
| Landing ![](docs/screenshots/01-landing.png) | Create page ![](docs/screenshots/02-create-page.png) |
| Dashboard ![](docs/screenshots/08-dashboard-pending.png) | Collection link ![](docs/screenshots/04-collect-link.png) |
| Public form ![](docs/screenshots/05-collect-form.png) | Consent validation ![](docs/screenshots/06-collect-validation.png) |
| Moderation list ![](docs/screenshots/11-testimonials-moderated.png) | Edit / details ![](docs/screenshots/10-testimonial-details.png) |
| Delete confirmation ![](docs/screenshots/12-delete-confirm.png) | Wall on mobile ![](docs/screenshots/14-wall-mobile.png) |
| Embed code ![](docs/screenshots/15-embed-code.png) | Embed on an external site ![](docs/screenshots/16-embed-external-site.png) |
| Another user gets 404 ![](docs/screenshots/17-ownership-404.png) | Thank-you page ![](docs/screenshots/07-thank-you.png) |

---

## How it was built: the agentic workflow

I built it in steps, each going plan → implement → verify, with a commit after each step. Git history: `Step 0-1` → `Step 2-3` → two parallel feature branches → merge → security and polish.

| Tool | What I used it for |
|---|---|
| **Plan mode** | Before any code: read the PRD, asked about the stack (.NET 10, SQL Server Express, which agent tools), and got the step plan approved. |
| **CLAUDE.md** | Commands (build, test, run, migrations) and project rules: never trust `WorkspaceId` from the client, consent before publish, no email in public views, ViewModels only. |
| **Subagent: parallel feature in a git worktree** | After Step 3, a background subagent built the **public wall and embed** in a separate worktree (`../testimonial_wall-embed`, branch `feature/wall-embed`). At the same time I built the **dashboard and moderation** on `feature/moderation`. Both merged into `main` with **no conflicts** (see `git log --graph`). I planned the split to keep conflicts away: shared pieces (`WorkspaceService`, `DashboardControllerBase`, layouts, CSS classes) went in before branching, and each branch got its own files and per-folder `_ViewStart`. |
| **Subagent: security review** (`.claude/agents/security-reviewer.md`) | A read-only reviewer with a checklist from PRD §8. It found 0 High and 0 Medium issues and 4 Low ones. I fixed 2: a stricter logo check (content type plus the WebP `WEBP` marker, so a renamed WAV is refused) and an SRI hash on the CDN stylesheet. The other 2 are documented above. |
| **Skill** (`.claude/skills/verify-app/SKILL.md`) | My "definition of verified": build, test, run the app, the browser journey, and a ✅/❌ report. |
| **Playwright** (MCP server in `.mcp.json`, plus the `tests/e2e/journey.mjs` script) | UI verification in a real browser: the full user journey, a mobile layout check, clipboard copy, the iframe on a different origin, 404 for another user's data, and every screenshot in this README. |

> **Note on the Skill / custom agent / Playwright MCP:** Claude Code only loads project skills, custom agents and project MCP servers when a session starts, and MCP servers also need approval. In the build session they were created part-way through, so the security reviewer ran as a general-purpose subagent following `security-reviewer.md`, and browser checks ran through the Playwright library script. *(After restarting Claude Code: approve the `playwright` MCP server and run `/verify-app`, then update this note with that run.)*

---

## Reflection

> *Draft written with Claude Code. Edit it into your own words before submitting.*

**What worked well.** Planning before coding paid off. Pinning down the stack (.NET 10, SQL Server Express) and the step order in plan mode meant every later step had a clear finish line: build, tests, a running check, then a commit. Writing CLAUDE.md rules early ("never trust WorkspaceId from the client", "no email in public view models") kept the security-sensitive code consistent. The security-review subagent later confirmed this with no High or Medium findings. The parallel worktree also worked well: because shared pieces were built *before* branching, the wall/embed branch and the moderation branch merged without a single conflict.

**Where it went wrong and how I fixed it.**

- The built-in worktree isolation failed on Windows because of a drive-letter case mismatch (`d:` vs `D:`). I created the worktree by hand with `git worktree add` and pointed the subagent at it.
- The subagent still left a stray `curl` output file in the main checkout, which slipped into a commit. I caught it in review and removed it.
- Razor treats `page` as a reserved word, which broke a build.
- A JavaScript `confirm()` with the submitter's name inside an HTML attribute was an XSS risk, so I removed the name.
- The browser tests failed several times. The selectors were too broad (the sidebar's Logout button is also a submit button). Later runs also hit my own rate limiter, which became a test of its own.

**What I'd plan differently.** I'd create the skill, the custom agents and `.mcp.json` *before* starting the session, so they're loaded and can be used from the first step. I'd also write the end-to-end script right after Step 1 and grow it with each feature, instead of mainly using curl checks in the middle steps.

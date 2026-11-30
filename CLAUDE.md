# CLAUDE.md — Testimonial Platform (ASP.NET Core MVC, .NET 10)

Small MVP testimonial collection app. Requirements: `simple_testimonial_project_requirements.md` (the PRD is the source of truth — do not add features outside it). Data model: `docs/data-model.md`.

## Commands (run from repo root)
- Restore tools: `dotnet tool restore`
- Build: `dotnet build TestimonialApp.sln`
- Test: `dotnet test TestimonialApp.sln`
- Run: `dotnet run --project src/TestimonialApp` → https://localhost:7181 / http://localhost:5181
- Add migration: `dotnet ef migrations add <Name> --project src/TestimonialApp --output-dir Data/Migrations`
- Update DB: `dotnet ef database update --project src/TestimonialApp`
- DB: SQL Server Express `BS-1025\SQLEXPRESS`, database `TestimonialDb` (Windows auth). Migrations are also applied automatically at startup.

## Layout
- `src/TestimonialApp/Controllers` — one controller per area (Dashboard, Testimonials, Settings, Embed, Collection, Wall)
- `Models/` — EF entities only (`Workspace`, `Testimonial`, `TestimonialStatus`)
- `ViewModels/` — every form/view uses a ViewModel; never bind entities from requests
- `Services/WorkspaceService.cs` — get current user's workspace; public testimonial query
- `Views/Shared/_DashboardLayout.cshtml` (sidebar) vs `_PublicLayout.cshtml` / `_EmbedLayout.cshtml`
- `tests/TestimonialApp.Tests` — xUnit + EF InMemory

## Rules
- Keep it simple: no repositories, CQRS, MediatR, AutoMapper, or extra tables.
- Dashboard controllers are `[Authorize]` and always resolve the workspace from the logged-in user — never trust `WorkspaceId`/owner ids from the client. Testimonial lookups filter by `WorkspaceId` of the current user (return 404 otherwise).
- Public pages (wall/embed) show only `Status == Published && ConsentToDisplay`, projected to a ViewModel with **no email**.
- Publishing requires `ConsentToDisplay == true`.
- All POST forms use antiforgery tokens (`[ValidateAntiForgeryToken]` / auto via tag helpers). Server-side validation always.
- Razor encodes output by default — never use `Html.Raw` on user content.
- After any change: build, run tests; for UI changes verify with Playwright MCP (see `/verify-app` skill).
- Commit after each completed step; use feature branches for parallel work.

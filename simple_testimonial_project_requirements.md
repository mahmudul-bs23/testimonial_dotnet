# Simple Testimonial Platform — MVP Requirements

## 1. Purpose
Build a **small, working testimonial collection app** in ASP.NET Core MVC, inspired by the basic workflow of Testimonial.to. This is a pet project. Keep implementation deliberately simple: a few real features working end-to-end, not a large SaaS platform.

**Core user journey:** Sign up → create a page → share its link → receive testimonials → approve them → show them on a public page → copy an embed.

Use original branding and UI. Do not copy Testimonial.to's logo, assets, or exact design.

## 2. Technology
- ASP.NET Core MVC with C#
- Entity Framework Core
- SQL Server (SQLite is acceptable for local development if it simplifies setup)
- ASP.NET Core Identity
- Razor Views
- Bootstrap 5 and simple custom CSS
- Straightforward architecture. No microservices, complex repositories, CQRS, or unnecessary abstractions.

## 3. Scope

### Include
- User registration, login and logout.
- One testimonial page/workspace per user.
- Public testimonial submission form.
- Dashboard with basic counts.
- List and review testimonials.
- Approve, reject, edit and delete testimonials.
- Public page displaying approved testimonials.
- Simple iframe embed of the public testimonial wall.
- Basic workspace/page settings.

### Do not build
- Billing, payment, plans, usage limits.
- Multiple workspaces per account.
- Team members, roles, invitations.
- AI features.
- Advanced analytics.
- CRM, marketing, Zapier or other integrations.
- Video uploads, processing or transcription.
- Complex theme builder, drag-and-drop.
- Complicated API system or multi-language support.
- Email workflows or notifications beyond what is essential for authentication.
- Features that don't help the core workflow.

## 4. Basic Features

### 4.1 Authentication
- Register with email and password.
- Login and logout.
- Protect dashboard routes.
- Each user can access only their own workspace and testimonials.
- Use ASP.NET Core Identity; do not reinvent authentication.

### 4.2 Create and manage a testimonial page
After registering, user creates a page with:
- Business/project name (required).
- Unique URL slug (required).
- Short description (optional).
- Logo (optional).
- Brand color (optional; default if empty).

Allow editing these in a simple settings screen.

Example public URLs:
- Collection: `/collect/{slug}`
- Wall: `/wall/{slug}`

### 4.3 Public collection form
Visitors submit without registering.
Fields:
- Testimonial text (required).
- Name (required).
- Job title (optional).
- Company (optional).
- Rating 1–5 (optional).
- Email (optional; private and never displayed publicly).
- Consent checkbox (required): permission to display testimonial publicly.

On submission, save to database as **Pending**, and show a thank-you message.

Basic spam protection: honeypot field; implement basic rate limiting if practical.

### 4.4 Dashboard
Show:
- Total testimonials.
- Pending count.
- Published count.
- Quick links to testimonials, collection page, public wall, embed, settings.
- A small list of recent submissions.

### 4.5 Manage testimonials
Simple list/table with submitter name, testimonial preview, rating, date, status and actions.

Filters: All, Pending, Published, Rejected.

Actions:
- View details.
- Edit testimonial text and public fields.
- Approve/publish.
- Reject.
- Delete (confirmation).

Rules:
- Consent required for publication.
- Only published and consented testimonials appear publicly.
- Email remains private.

Pagination/search optional, if straightforward.

### 4.6 Public testimonial wall
URL: `/wall/{slug}`

Show workspace name, optional logo/description, and published testimonials. Cards may display name, role/company (if supplied), rating, and text. Use a responsive grid/list, simple branding, a friendly empty state, and basic SEO metadata.

Only display published testimonials with consent. Never expose email or private data.

### 4.7 Embed
Create a simple dashboard Embed page with copyable iframe code for an external site.

Example (adjust to actual route):
```html
<iframe
  src="https://your-domain.com/embed/wall/your-slug"
  width="100%"
  height="500"
  frameborder="0"
  loading="lazy"
  title="Testimonials">
</iframe>
```

Embed endpoint must be public, responsive, and show only published/consented testimonials, without private fields. Copy button is desirable. A single-testimonial embed is **not required**.

### 4.8 Settings
A single settings page:
- Page/business name.
- Slug.
- Description.
- Logo (optional).
- Brand color (optional).

## 5. Simple Data Model
Use EF Core; do not add tables/entities without practical need.

### ApplicationUser
Use ASP.NET Core Identity's user model. Add a display name only if needed.

### Workspace (one per user)
- Id
- OwnerUserId
- Name
- Slug (unique)
- Description (nullable)
- LogoPath (nullable)
- BrandColor (nullable)
- CreatedAt
- UpdatedAt

### Testimonial
- Id
- WorkspaceId
- Text
- SubmitterName
- SubmitterEmail (nullable/private)
- SubmitterRole (nullable)
- SubmitterCompany (nullable)
- Rating (nullable, 1–5)
- ConsentToDisplay
- Status (Pending, Published, Rejected)
- CreatedAt
- UpdatedAt
- PublishedAt (nullable)

Do not create separate settings, audit, analytics or embed-configuration tables unless genuinely needed.

## 6. Simple MVC Structure
Example:
```text
/Controllers
    DashboardController.cs
    TestimonialsController.cs
    CollectionController.cs
    WallController.cs
    SettingsController.cs
    EmbedController.cs
/Models
    Workspace.cs
    Testimonial.cs
/ViewModels
    DashboardViewModel.cs
    TestimonialViewModel.cs
    PublicSubmissionViewModel.cs
    SettingsViewModel.cs
/Data
    ApplicationDbContext.cs
/Views
    /Dashboard
    /Testimonials
    /Collection
    /Wall
    /Settings
    /Embed
    /Shared
/wwwroot
    /css
    /js
    /uploads (only if uploads are implemented)
```
Identity can use its normal setup. Add service classes only when they make code clearer or prevent duplication.

## 7. Basic UI
- Simple, modern SaaS-style layout.
- Sidebar: Dashboard, Testimonials, Collect, Wall, Embed, Settings.
- Responsive desktop/mobile.
- Bootstrap 5.
- Status labels for Pending, Published, Rejected.
- Form validation and useful success/error messages.
- Confirm deletion.
- Empty states.
- No elaborate animation or overly custom components.

## 8. Security Essentials
- Authenticate dashboard routes.
- Verify workspace ownership on every management action.
- Antiforgery tokens on forms.
- Server-side validation.
- Encode user-provided text when rendering.
- Validate image uploads if implemented (size/type).
- Never expose submitter email publicly.
- Enforce consent before publication.
- Do not trust WorkspaceId or owner IDs from the client.
- HTTPS and secure configuration for deployment.

## 9. Routes

Authenticated:
- `/dashboard`
- `/dashboard/testimonials`
- `/dashboard/testimonials/{id}` (details/edit)
- `/dashboard/collect`
- `/dashboard/settings`
- `/dashboard/embed`

Public:
- `/collect/{slug}`
- `/wall/{slug}`
- `/embed/wall/{slug}`

Routes may be adjusted to fit MVC conventions.

## 10. Acceptance Checklist
- [ ] User can register, log in and log out.
- [ ] User can create their testimonial page.
- [ ] User can share collection link.
- [ ] Visitor can submit testimonial without account.
- [ ] Submission is saved and starts Pending.
- [ ] Dashboard shows total, pending and published counts.
- [ ] Owner can view submissions.
- [ ] Owner can edit, publish, reject and delete.
- [ ] Testimonial without consent cannot be published.
- [ ] Wall displays only published testimonials with consent.
- [ ] Wall is responsive.
- [ ] Embed code can be copied and works on an external page.
- [ ] Private email is not visible in public wall/embed.
- [ ] Owner cannot access another user's data.
- [ ] EF Core migrations create the database.
- [ ] README has setup/run instructions.

## 11. AI Coding Agent Instructions
1. Inspect the existing repository before changing it.
2. If no project exists, create a new ASP.NET Core MVC project.
3. Present a short plan before coding.
4. Implement in small steps:
   - Step 1: setup, Identity, database, layout.
   - Step 2: workspace setup/settings.
   - Step 3: public submission form and persistence.
   - Step 4: dashboard and moderation.
   - Step 5: public wall and embed.
   - Step 6: polish, basic security review, tests and README.
5. Build and fix errors after each step before continuing.
6. Keep code and architecture simple; do not add features outside this document.
7. Core buttons/workflows must not be mockups or TODOs.
8. Use a real database, not mock data for the core workflow.
9. Use ViewModels for forms and views; avoid exposing entities unnecessarily.
10. Create migrations and make the app runnable from a clean database.
11. Include a README with setup instructions.
12. If something is optional or too complex for this MVP, skip it and report it rather than building an elaborate workaround.

## 12. Definition of Done
A user can register, create one page, share a collection link, receive testimonials, review and publish them, view them on a public wall, and embed that wall elsewhere.

**Keep the project small. Prioritize these working flows over architecture sophistication or extra features.**

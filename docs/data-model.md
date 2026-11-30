# Data Model

Three things live in the database: ASP.NET Core Identity tables (users, logins, …), `Workspaces` and `Testimonials`. No other tables — settings live on the workspace, embed config is derived from the slug.

```mermaid
erDiagram
    AspNetUsers ||--o| Workspaces : "owns (1–0..1)"
    Workspaces ||--o{ Testimonials : "has"

    AspNetUsers {
        string Id PK
        string Email
        string PasswordHash
    }
    Workspaces {
        int Id PK
        string OwnerUserId FK "unique — one workspace per user"
        string Name "required, max 100"
        string Slug "required, unique, [a-z0-9-], 3–50"
        string Description "nullable, max 500"
        string LogoPath "nullable, /uploads/<guid>.png"
        string BrandColor "nullable, #RRGGBB"
        datetime CreatedAt
        datetime UpdatedAt
    }
    Testimonials {
        int Id PK
        int WorkspaceId FK "cascade delete"
        string Text "required, max 2000"
        string SubmitterName "required, max 100"
        string SubmitterEmail "nullable — PRIVATE, never shown publicly"
        string SubmitterRole "nullable"
        string SubmitterCompany "nullable"
        int Rating "nullable, 1–5"
        bool ConsentToDisplay
        int Status "Pending=0, Published=1, Rejected=2"
        datetime CreatedAt
        datetime UpdatedAt
        datetime PublishedAt "nullable"
    }
```

## Rules enforced in code
| Rule | Where |
|---|---|
| One workspace per user | unique index on `Workspaces.OwnerUserId`; settings controller creates only if missing |
| Unique slug | unique index on `Workspaces.Slug` + validation in settings |
| New submissions start `Pending` | `CollectionController` sets status server-side |
| Publish requires consent | `TestimonialsController.Approve` refuses when `ConsentToDisplay == false` |
| Public shows only published + consented | `WorkspaceService.PublicTestimonials()` used by wall and embed |
| Email private | public ViewModel `PublicTestimonialViewModel` has no email field |
| Ownership | every dashboard query filters on the current user's `WorkspaceId` |

All timestamps are UTC.

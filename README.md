# Discover Egypt

**Discover Egypt** is a cultural-experience marketplace that connects visitors with local hosts who share Egyptian food, crafts, traditions, and everyday life. The MVP focuses on experience discovery and booking, with host and administrator workflows for reviewing and delivering experiences.

> **MVP scope:** Tourist, Host, and Admin are the MVP roles. Guide registration, profiles, verification, discovery, guide bookings, and guide payouts are deferred to a later phase.

## The problem

Visitors can have difficulty finding trustworthy, locally hosted cultural activities and understanding how a booking is reviewed, paid for, and supported. Local hosts also need a clear way to describe an experience, provide the evidence required for review, and manage booking requests.

## Goals

- Make published Egyptian cultural experiences discoverable to visitors.
- Help tourists find experiences that fit their preferences.
- Give hosts a structured flow to create, submit, and manage experiences.
- Give admins tools to review experiences and handle disputes and account actions.
- Make booking, payment status, cancellation terms, and evidence privacy clear.

## MVP features

### Public discovery

- Public Home and a separate Explore Experiences page.
- Search, filters, sorting, and pagination for published experiences.
- Experience details and public host information.

### Tourist

- Account registration and sign-in.
- Preferences for interests, budget, duration, area, language, and optional experience type.
- Rule-based recommendations: interests 40%, budget 25%, duration 15%, area 10%, and previous ratings 10%. A selected language is an eligibility requirement; experience type is optional.
- Experience booking, payment status, booking history, reviews, notifications, and a tourist dashboard.
- Booking sharing through a secure read-only link.

### Host

- Host profile and experience creation/editing within the permitted status rules.
- Private experience verification evidence and experience media.
- Admin review outcomes for submitted experiences.
- Paid booking requests, booking details, accept/reject decisions, and service completion.
- Earnings and payout status tracking; payouts are simulated in the MVP.

### Admin

- Account activation/deactivation and account administration.
- Experience review: approve, reject with a reason, or unpublish.
- Booking and payment monitoring.
- Dispute review and resolution, including the associated refund or sanction outcome.

## Key business rules

- Experience bookings must start at least 72 hours after booking; a Host has 12 hours to respond.
- The platform fee is 15% of the service amount and is stored with the booking.
- If a tourist cancels an accepted booking at least 48 hours before its start, the service amount and platform fee are refunded. For a cancellation less than 48 hours before start, 50% of the service amount is refunded and 50% is allocated to the Host; the platform fee is retained.
- Payment is through Stripe Checkout in test mode. No real money is collected or paid out by the MVP.
- Exact meeting details are shown only after booking confirmation. Verification evidence is private and access-controlled.
- Guide workflows are outside the MVP.

## Architecture

The solution is organized as a layered ASP.NET Core MVC application:

| Project | Responsibility |
|---|---|
| `DiscoverEgypt.Domain` | Core entities, enums, and business concepts |
| `DiscoverEgypt.Application` | Use cases, MediatR requests/handlers, validation, DTOs, and contracts |
| `DiscoverEgypt.Persistence` | Entity Framework Core, SQL Server, Identity, repositories, migrations, and development seed data |
| `DiscoverEgypt.Infrastructure` | File storage and Stripe payment integration |
| `DiscoverEgypt.Presentation` | ASP.NET Core MVC controllers, Razor views, and web composition |
| `DiscoverEgypt.Tests` | Automated test project |

## Technology

- .NET 10 / ASP.NET Core MVC / Razor
- Entity Framework Core 10 and SQL Server
- ASP.NET Core Identity
- MediatR (CQRS), FluentValidation, and AutoMapper
- Stripe Checkout in test mode
- Local file storage in Development; Azure Blob Storage is also supported by the code

## Requirements

- .NET 10 SDK
- SQL Server instance accessible from the machine (the default connection uses `Server=.`)
- Visual Studio 2022 with the .NET 10 workload, or a terminal with the .NET SDK
- Stripe test keys to exercise the Stripe Checkout flow

## Run locally

### 1. Open the solution

Open `DiscoverEgypt/DiscoverEgypt.slnx` in Visual Studio and set `DiscoverEgypt.Presentation` as the startup project. The provided `https` launch profile uses `https://localhost:7144` and `http://localhost:5223`.

### 2. Configure the database

The default connection is in `DiscoverEgypt/DiscoverEgypt.Presentation/appsettings.json`:

```text
Server=.;Database=DiscoverEgyptDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

Make sure SQL Server is running and the Windows account can connect. If your SQL Server instance uses another name, update `ConnectionStrings:DefaultConnection` in `appsettings.Development.json` or set it with User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=DiscoverEgyptDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True" --project .\DiscoverEgypt\DiscoverEgypt.Presentation\DiscoverEgypt.Presentation.csproj
```

When the application runs in Development, it applies the checked-in EF Core migrations and seeds lookup/demo data. The development seed password is configured as `DevelopmentSeed:DemoPassword` in `appsettings.Development.json`; the current local demo value is `Demo@12345`.

Seeded demo sign-ins include:

| Role | Email |
|---|---|
| Tourist | `demo.tourist@discoveregypt.test` |
| Host | `demo.host@discoveregypt.test` |
| Admin | `demo.admin@discoveregypt.test` |

Use the configured development seed password for these local accounts. Demo credentials are for local development only; do not use them in a deployed environment. The seeder also creates a Guide test profile, but Guide workflows are outside the MVP.

### 3. Configure Stripe test keys

Add test credentials with User Secrets to enable Stripe Checkout. Keep live keys out of source control.

```powershell
dotnet user-secrets set "Stripe:SecretKey" "sk_test_your_key" --project .\DiscoverEgypt\DiscoverEgypt.Presentation\DiscoverEgypt.Presentation.csproj
dotnet user-secrets set "Stripe:PublishableKey" "pk_test_your_key" --project .\DiscoverEgypt\DiscoverEgypt.Presentation\DiscoverEgypt.Presentation.csproj
dotnet user-secrets set "Stripe:WebhookSecret" "whsec_your_secret" --project .\DiscoverEgypt\DiscoverEgypt.Presentation\DiscoverEgypt.Presentation.csproj
```

Stripe credentials are only needed for payment flows. Configure a Stripe test webhook endpoint for the application's payment webhook when testing asynchronous payment updates.

### 4. Restore and run

From the repository root:

```powershell
dotnet restore .\DiscoverEgypt\DiscoverEgypt.slnx
dotnet run --project .\DiscoverEgypt\DiscoverEgypt.Presentation\DiscoverEgypt.Presentation.csproj --launch-profile https
```

Or start the `DiscoverEgypt.Presentation` project from Visual Studio. Browse to `https://localhost:7144` when using the `https` launch profile.

## Local file storage

In Development, experience media and private verification evidence use local storage under:

```text
%LOCALAPPDATA%\DiscoverEgypt\ExperienceStorage\media
%LOCALAPPDATA%\DiscoverEgypt\ExperienceStorage\evidence
```

This keeps uploaded files out of the Git repository. The storage provider can be configured through `ExperienceStorage:Provider` (`Local` or `Azure`).

## Database and project documents

- EF Core migrations: `DiscoverEgypt/DiscoverEgypt.Persistence/Migrations/`
- Database context: `DiscoverEgypt/DiscoverEgypt.Persistence/DiscoverEgyptDbContext.cs`
- ERD source and PDF: `Team work Docs/Discover_Egypt_ERD_V2.0.md` and `Team work Docs/Discover_Egypt_ERD_V2.0.pdf`
- Project overview PDF: `Project Documentation Docs/Discover_Egypt_Project_Documentation.pdf`

## Scope limitations

- No live payment collection, escrow, or payout transfer.
- No AI/ML recommendations, chat, chatbot, loyalty system, or calendar-slot availability.
- Guide functionality is deferred beyond the MVP.
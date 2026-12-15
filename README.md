# Event Management System

![CI](https://github.com/ishadubey3010/EventManagement/actions/workflows/ci.yml/badge.svg)
![Deploy](https://github.com/ishadubey3010/EventManagement/actions/workflows/deploy.yml/badge.svg)

A full-stack event booking platform for **XYZ Events**: organisers publish events, participants book seats, and a waitlist fills freed seats automatically. Built for the Wipro COE .NET Full Stack capstone.

**Live demo:** https://eventms-api-4785.azurewebsites.net
*(Hosted on a free tier, so the first load can take up to a minute while the app and database wake up.)*

## Features

| Role | Capabilities |
|---|---|
| **Participant** | Register, log in, browse and search events, book a seat or join the waitlist, cancel, view booking history with waitlist position |
| **Organiser** | Create, edit, publish, cancel and delete own events; view the attendee list and waitlist |
| **Admin** | Everything an organiser can do on any event, plus a dashboard (users, events, bookings, capacity usage) and role management |

**Booking rules:** one active booking per user per event; a seat is `Confirmed` while capacity remains, otherwise `Waitlisted` (first come, first served); cancelling a confirmed booking promotes the oldest waitlisted booking; raising an event's capacity also promotes waitlisted users; cancelling an event cancels all its bookings. Capacity checks run inside a transaction with a row lock on the event, so two people cannot take the last seat at the same time.

## Tech stack

- **Backend:** ASP.NET Core Web API (.NET 10), Clean Architecture
- **Data:** Entity Framework Core, SQL Server (LocalDB locally, Azure SQL in the cloud)
- **Auth:** ASP.NET Core Identity, JWT bearer tokens, role-based authorization
- **Frontend:** React 19 + Vite, React Router (served by the API from `wwwroot`)
- **Tests:** xUnit (domain rules and service logic on SQLite in memory)
- **CI/CD:** GitHub Actions
- **Hosting:** Azure App Service (Linux) + Azure SQL Database

## Architecture

```mermaid
flowchart LR
    Browser["React SPA"] -->|HTTPS + JWT| API["ASP.NET Core API (Controllers)"]
    API --> App["Application: DTOs, interfaces, Result"]
    Infra["Infrastructure: EF Core, Identity, services"] --> App
    API --> Infra
    App --> Domain["Domain: entities, enums, booking rules"]
    Infra --> DB[("SQL Server / Azure SQL")]
```

| Project | Responsibility |
|---|---|
| `EventManagement.Domain` | Entities (`Event`, `Booking`, `Category`), enums, pure booking rules. No dependencies |
| `EventManagement.Application` | Service interfaces, DTOs, `Result<T>` |
| `EventManagement.Infrastructure` | `AppDbContext`, Identity, JWT, service implementations, migrations |
| `EventManagement.API` | Controllers, authentication setup, static hosting of the SPA |
| `EventManagement.Tests` | xUnit tests |
| `frontend/` | React application |

### Data model

```mermaid
erDiagram
    CATEGORY ||--o{ EVENT : has
    EVENT ||--o{ BOOKING : receives
    USER ||--o{ EVENT : organises
    USER ||--o{ BOOKING : makes
    EVENT {
        int Id
        string Title
        string Venue
        datetime StartDate
        datetime EndDate
        int Capacity
        string Status
    }
    BOOKING {
        int Id
        string UserId
        string Status
        datetime BookedAt
    }
```

Event status: `Draft -> Published -> Cancelled / Completed`. Booking status: `Confirmed`, `Waitlisted`, `Cancelled`.

## API overview

| Endpoint | Access |
|---|---|
| `POST /api/auth/register`, `POST /api/auth/login`, `GET /api/auth/me` | Public / logged in |
| `GET /api/events`, `GET /api/events/{id}`, `GET /api/categories` | Public (drafts visible to owner/admin) |
| `POST/PUT/DELETE /api/events`, `POST /api/events/{id}/publish`, `.../cancel`, `GET /api/events/mine` | Organiser, Admin |
| `GET /api/events/{id}/bookings` | Event owner, Admin |
| `POST /api/bookings`, `GET /api/bookings/my`, `POST /api/bookings/{id}/cancel` | Logged in |
| `GET /api/admin/users`, `POST /api/admin/users/role`, `GET /api/admin/reports/summary` | Admin |

## Run locally

**Prerequisites:** .NET 10 SDK, Node.js 22+, SQL Server LocalDB (or SQL Express).

```powershell
git clone https://github.com/ishadubey3010/EventManagement.git
cd EventManagement

# secrets (stored outside the repo)
dotnet user-secrets init --project src/EventManagement.API
dotnet user-secrets set "Jwt:Key" "<a-random-string-of-at-least-32-characters>" --project src/EventManagement.API
dotnet user-secrets set "SeedAdmin:Email" "admin@eventms.com" --project src/EventManagement.API
dotnet user-secrets set "SeedAdmin:Password" "<a-strong-password>" --project src/EventManagement.API

# database
dotnet tool install --global dotnet-ef
dotnet ef database update -p src/EventManagement.Infrastructure -s src/EventManagement.API

# run the API (http://localhost:5069)
dotnet run --project src/EventManagement.API

# in a second terminal: frontend dev server (http://localhost:5173)
cd frontend
npm install
npm run dev
```

To serve the built frontend from the API instead, run `npm run build` in `frontend/` and open http://localhost:5069.

## Tests

```powershell
dotnet test
```

## CI/CD

- **CI** (`.github/workflows/ci.yml`): on every push and pull request to `main` and `develop`, builds and tests the backend and builds the frontend.
- **CD** (`.github/workflows/deploy.yml`): on every push to `main`, builds the frontend, runs the tests, publishes the API (with the frontend inside `wwwroot`) and deploys to Azure App Service.
- **Branching:** `main` (released) <- `develop` <- `feature/*`, merged through pull requests.

## Azure deployment

Azure SQL Database + App Service (Linux, .NET 10). Secrets (connection string, JWT key, admin seed account) are App Service application settings and are never stored in the repository. GitHub authenticates to Azure using a publish-profile repository secret.

## Project structure

## Screenshots

### Home.png
![Home.png](docs/screenshots/01-Home.png.png)

### Events.png
![Events.png](docs/screenshots/02-Events.png.png)

### booking Waitlist.png
![booking Waitlist.png](docs/screenshots/03-booking-Waitlist.png.png)

### my bookings.png
![my bookings.png](docs/screenshots/04-my-bookings.png.png)

### manage events.png
![manage events.png](docs/screenshots/05-manage-events.png.png)

### admin dashboard.png
![admin dashboard.png](docs/screenshots/06-admin-dashboard.png.png)

### github actions.png
![github actions.png](docs/screenshots/07-github-actions.png.png)

### azure resources.png
![azure resources.png](docs/screenshots/08-azure-resources.png.png)

### azure appservice.png
![azure appservice.png](docs/screenshots/09-azure-appservice.png.png)


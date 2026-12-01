# WashBook

A car wash reservation system, built in C# and .NET.

The project has two parts: the original desktop application, which is finished, and a rebuild as a web API, which is in progress.

## 1. Original version (this branch)

A client-server desktop application that I built for a university defense.

- **Client**: Windows Forms application with separate views for users and workers (reservations, calendar view, search, schedule of workers).
- **Server**: communicates with clients over TCP sockets and runs the business logic as system operations.
- **DBBroker**: a generic database broker. It has a small set of generic methods, and all system operations use only those methods to talk to the database.
- **Database**: SQL Server (LocalDB).
- **Features**: reservations, car washes and workers with manager permissions, email confirmation with a calendar (ICS) attachment.
- **Tests**: unit tests with xUnit and Moq for the system operations.

## 2. Rebuild as a web API (in progress)

I am rebuilding WashBook as a real web API, to learn how production software is built. I write the code myself and use AI tools to guide and review it.

Work happens on the branch [`feature/1-first-api`](../../tree/feature/1-first-api).

Done so far:
- ASP.NET Core Web API project with Scalar API documentation
- Services endpoints (get all, get by id, create), registered through dependency injection
- PostgreSQL development environment with Docker Compose
- SMTP settings loaded from configuration and user-secrets

Planned next:
- Entity Framework Core with PostgreSQL, replacing the in-memory data
- Reservations, car washes, and workers from the original version
- Authentication and tests

## Running the API (on the `feature/1-first-api` branch)

```
cp .env.example .env        # set POSTGRES_PASSWORD
docker compose up -d
dotnet run --project src/WashBook.Api
```

## Tech

C#, .NET, ASP.NET Core, PostgreSQL, Docker, xUnit, Windows Forms (original version).

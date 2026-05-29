# VaultIQ

VaultIQ is a full-stack application built with Angular 18 and ASP.NET Core 8.

## Structure

- `Backend/`: ASP.NET Core 8 Web API following Clean Architecture.
- `Frontend/VaultIQ-UI`: Angular 18 application with standalone components and Signals.

## Prerequisites

- .NET 8 SDK
- Node.js & npm
- Docker (for local SQL Server)

## Running Locally

1. **Database**: Run `docker-compose up -d` from the root directory to start the SQL Server.
2. **Backend**: Navigate to `Backend/VaultIQ.API` and run `dotnet run`.
3. **Frontend**: Navigate to `Frontend/VaultIQ-UI` and run `npm start`.

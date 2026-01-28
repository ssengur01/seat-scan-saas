# SeatScan SaaS - Multi-Tenant QR-Based Seat Identification System

## Project Overview

SeatScan is a **backend-first, multi-tenant SaaS platform** for QR-based seat (chair/sofa) identification. Physical seats have QR codes attached, and when scanned, the backend resolves the seat information including:
- Seat metadata
- Seat features
- Normalized position on room layout images

This is a **phased development project** - each phase must be completed and committed before moving to the next phase.

## Tech Stack

### Backend
- **Language**: C# 12
- **Framework**: ASP.NET Core 8.0 Web API
- **ORM**: Entity Framework Core (Code-First)
- **Database**: SQL Server 2022 (Docker)
- **Authentication**: JWT with Role-Based Access Control (RBAC)
- **Architecture**: Clean Architecture
- **Logging**: Serilog
- **Containers**: Docker & docker-compose
- **CI/CD**: GitHub Actions
- **Testing**: xUnit

### Frontend
- **Framework**: Next.js 16 (React 19)
- **UI Library**: Material-UI (MUI) v7
- **State Management**: Zustand (client) + TanStack Query (server)
- **Form Handling**: React Hook Form + Zod
- **HTTP Client**: Axios
- **QR Code**: qrcode.react
- **Language**: TypeScript

## Architecture

Clean Architecture with three main layers:

```
seat-scan-saas/
├── src/
│   ├── SeatScan.Api/              # API layer (Controllers, Middleware)
│   ├── SeatScan.Core/             # Domain layer (Entities, DTOs, Interfaces)
│   └── SeatScan.Infrastructure/   # Data layer (EF Core, Repositories, Services)
├── tests/
│   ├── SeatScan.Tests.Unit/       # Unit tests (35 tests)
│   └── SeatScan.Tests.Integration/# Integration tests (23 tests)
└── web/                           # Frontend (Next.js)
    ├── app/                       # Next.js App Router pages
    │   ├── auth/login/           # Login page
    │   ├── dashboard/            # Admin dashboard
    │   │   ├── venues/          # Venues management
    │   │   ├── rooms/           # Rooms management
    │   │   └── seats/           # Seats management with QR
    │   └── page.tsx             # Root redirect logic
    ├── components/               # React components
    │   └── layout/              # Layout components
    ├── lib/                     # Utilities and services
    │   ├── api/                 # API client and services
    │   ├── stores/              # Zustand state management
    │   └── providers.tsx        # Context providers
    └── types/                   # TypeScript type definitions
```

## Multi-Tenancy Strategy

- Single SQL Server database with TenantId column on all tenant-scoped tables
- EF Core Global Query Filters to enforce tenant isolation
- Zero tolerance for tenant data leakage
- Tenant context resolved via JWT claims (authenticated) or URL/header (public QR access)

## Core Domain Entities

- **Tenant**: Represents a customer organization
- **User**: System users with roles
- **Venue**: Physical locations owned by tenants
- **Room**: Rooms within venues
- **Seat**: Individual seats with QR codes and normalized coordinates (X, Y, Width, Height: 0-1)
- **SeatFeature**: Features/attributes of seats
- **QRCodeScan**: Scan analytics
- **File**: File attachments (room layouts, etc.)

## QR Resolution Flow

QR codes resolve to URLs in the format:
```
https://app.local/t/{tenantSlug}/s/{seatPublicId}
```

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register new tenant with admin user
- `POST /api/auth/login` - Login and get JWT token

### Admin API (Authenticated - JWT Required)
- **Venues**: `GET`, `POST`, `PUT`, `DELETE /api/venues`
- **Rooms**: `GET`, `POST`, `PUT`, `DELETE /api/rooms`
- **Seats**: `GET`, `POST`, `PUT`, `DELETE /api/seats`

### Public Seat API (Tenant-Scoped)
- `GET /api/t/{tenantSlug}/seats/{publicId}` - Get seat details by public ID
- `GET /api/t/{tenantSlug}/seats/qr/{qrValue}` - Resolve QR code to seat details

All public endpoints automatically log scan analytics (user agent, IP, timestamp).

### Authentication Example

**Register:**
```json
POST /api/auth/register
{
  "email": "admin@company.com",
  "password": "SecurePass123",
  "firstName": "John",
  "lastName": "Doe",
  "tenantName": "My Company"
}
```

**Login:**
```json
POST /api/auth/login
{
  "email": "admin@company.com",
  "password": "SecurePass123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "admin@company.com",
  "fullName": "John Doe",
  "role": "TenantAdmin",
  "tenantSlug": "my-company",
  "expiresAt": "2026-01-28T12:00:00Z"
}
```

## Development Phases

### ✅ PHASE 1: Repository & Backend Skeleton (COMPLETED)
- Clean Architecture project structure
- Docker + docker-compose setup
- CI pipeline with GitHub Actions
- Base README
- Initial commit

### ✅ PHASE 2: Core Domain & MCP Contexts (COMPLETED)
- Domain entities and value objects
- Tenant context definitions
- MCP (Model Context Protocol) integration
- Skills skeletons
- Unit tests

### ✅ PHASE 3: Database & EF Core (COMPLETED)
- DbContext configuration
- Migrations
- Seed data (demo tenant, users, venues, rooms, seats)
- Tenant query filters
- Integration tests

### ✅ PHASE 4: Authentication & Authorization (COMPLETED)
- JWT authentication
- Role-based authorization
- Tenant isolation enforcement
- Security middleware

### ✅ PHASE 5: QR Resolution & Public API (COMPLETED)
- QR code resolution logic
- Scan analytics
- Public endpoints

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Docker Desktop
- Git

### Running Locally

#### Backend API

1. Clone the repository:
```bash
git clone https://github.com/ssengur01/seat-scan-saas.git
cd seat-scan-saas
```

2. Copy environment variables:
```bash
cp .env.example .env
```

3. Start services with Docker Compose:
```bash
docker-compose up -d
```

4. The API will be available at `http://localhost:5000`
   - Swagger UI: `http://localhost:5000/swagger`

#### Frontend Admin Dashboard

1. Navigate to web directory:
```bash
cd web
```

2. Install dependencies:
```bash
npm install
```

3. Copy environment variables:
```bash
cp .env.example .env.local
```

4. Start development server:
```bash
npm run dev
```

5. The admin dashboard will be available at `http://localhost:3000`

**Default Login Credentials** (from seed data):
- Email: `admin@acme.com`
- Password: `Admin123!`

### Running Without Docker

1. Ensure SQL Server is running locally

2. Update connection string in `appsettings.Development.json`

3. Run the application:
```bash
dotnet restore
dotnet build
dotnet run --project src/SeatScan.Api
```

### Running Tests

```bash
# All tests
dotnet test

# Unit tests only
dotnet test tests/SeatScan.Tests.Unit

# Integration tests only
dotnet test tests/SeatScan.Tests.Integration
```

## Project Structure Details

### SeatScan.Api
- Controllers: REST API endpoints
- Middleware: Request/response processing
- Filters: Cross-cutting concerns
- Configuration: Dependency injection setup

### SeatScan.Core
- Entities: Domain models
- Value Objects: Immutable domain primitives
- Interfaces: Contracts for repositories and services
- Domain Services: Business logic
- MCP Contexts: Context boundaries
- Skills: Modular backend capabilities

### SeatScan.Infrastructure
- EF Core DbContext
- Repositories: Data access implementations
- Migrations: Database schema versions
- External Services: Third-party integrations

## CI/CD Pipeline

GitHub Actions workflow runs on every push to `develop` or `main`:
1. Restore dependencies
2. Build solution
3. Run unit tests
4. Run integration tests
5. Validate EF migrations
6. Build Docker image

## Branch Strategy

- `main`: Production-ready code (DO NOT push directly)
- `develop`: Active development branch (work here)
- Feature branches: Create from `develop` for new features

## Environment Variables

See `.env.example` for required environment variables:
- Database configuration
- JWT settings
- API configuration

**IMPORTANT**: Never commit the `.env` file or any secrets to the repository.

## MCP & Skills Integration

This project integrates **Model Context Protocol (MCP)** to define clear context boundaries and modular skills:

### MCP Contexts
- Domain context
- Tenant context
- Security context

### Skills (Modular Capabilities)
- QR resolution skill
- Tenant context resolution skill
- Authorization skill
- Seat hotspot calculation skill
- Scan analytics logging skill

Documentation for MCP usage will be added in Phase 2.

## Contributing

This is a phased development project. Each phase must be:
1. Fully completed
2. Committed to Git
3. Clearly summarized
4. Explicitly marked as DONE

Wait for approval before moving to the next phase.

## License

Proprietary - All rights reserved

## Current Status

**Backend Phases**: ✅ ALL COMPLETED (1-5)
**Frontend**: ✅ Admin Dashboard COMPLETED
**Test Coverage**: 58 tests (35 unit + 23 integration)
**Branch**: develop
**Last Updated**: 2026-01-28

### Backend - What's Implemented
- ✅ JWT Authentication & Authorization
- ✅ Multi-tenant isolation with global query filters
- ✅ BCrypt password hashing
- ✅ QR code resolution and seat details API
- ✅ Scan analytics logging
- ✅ Admin CRUD APIs (Venues, Rooms, Seats)
- ✅ EF Core migrations with seed data
- ✅ Swagger UI with JWT support
- ✅ Docker + docker-compose ready
- ✅ GitHub Actions CI/CD pipeline

### Frontend - What's Implemented
- ✅ Next.js 16 with App Router
- ✅ Material-UI v7 responsive design
- ✅ Login/Authentication flow
- ✅ Protected routes with auth guards
- ✅ Dashboard with real-time statistics
- ✅ Venues management (CRUD)
- ✅ Rooms management (CRUD)
- ✅ Seats management (CRUD)
- ✅ QR code generation and display
- ✅ QR code download functionality
- ✅ Form validation with Zod
- ✅ API integration with TanStack Query

### System is Ready For
- Production deployment
- QR code scanning mobile apps
- Multi-tenant usage
- Analytics and reporting
- Real-world testing

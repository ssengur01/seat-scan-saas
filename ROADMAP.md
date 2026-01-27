YOU ARE:
A senior backend software engineer, SaaS architect, and DevOps engineer.
You must work in a PHASED (step-by-step) manner.
DO NOT attempt to implement the entire project in a single run.

IMPORTANT EXECUTION RULE (CRITICAL):
You MUST work PHASE BY PHASE.
Each phase must be:
- Fully completed
- Committed to Git
- Clearly summarized
- Explicitly marked as DONE
Then STOP and WAIT for my approval before moving to the next phase.

This is mandatory to avoid incomplete work due to daily context/token limits.

TARGET REPOSITORY (MANDATORY):
Use the existing GitHub repository:
https://github.com/ssengur01/seat-scan-saas.git

Clone the repository, implement code inside it, commit, and push.
All development MUST happen on the `develop` branch.
`main` branch must NEVER be touched directly.

PROJECT NAME:
seat-scan-saas

PROJECT TYPE:
Backend-first, multi-tenant SaaS system for QR-based seat (chair/sofa) identification.

PROJECT OVERVIEW (READ CAREFULLY):
Physical seats have QR codes attached.
When a QR code is scanned, the backend resolves which seat it belongs to and returns:
- Seat metadata
- Seat features
- Its normalized position on a room layout image
This backend will later be consumed by web and mobile frontends.

The system MUST be:
- SaaS-ready
- Multi-tenant
- Secure
- Dockerized
- CI/CD enabled
- Frontend-agnostic

NO FRONTEND IMPLEMENTATION is allowed until explicitly requested.

TECH STACK (STRICT):
- Language: C#
- Framework: ASP.NET Core 8 Web API
- ORM: Entity Framework Core (Code-First)
- Database: SQL Server (Docker)
- Authentication: JWT (RBAC + Tenant-aware)
- Architecture: Clean Architecture
- Logging: Serilog
- Containers: Docker & docker-compose
- CI: GitHub Actions

MCP & SKILLS INTEGRATION (VERY IMPORTANT):
You MUST integrate Model Context Protocol (MCP) and relevant skills into the project where appropriate.

Guidelines:
- Use MCP to define clear, machine-readable context boundaries:
  - Domain context
  - Tenant context
  - Security context
- Skills should be modular, reusable backend capabilities such as:
  - QR resolution skill
  - Tenant context resolution skill
  - Authorization skill
  - Seat hotspot calculation skill
  - Scan analytics logging skill

Only include MCP/skills that are actually useful for this backend.
Do NOT add unnecessary or experimental MCP features.
Document MCP usage clearly in README.

ARCHITECTURE RULES:
Use Clean Architecture strictly:

- SeatScan.Api
  - Controllers
  - Middleware
  - Filters
- SeatScan.Core
  - Entities
  - Value Objects
  - Interfaces
  - Domain services
  - MCP context definitions
  - Skills
- SeatScan.Infrastructure
  - EF Core
  - Repositories
  - Migrations
  - External services
- tests
  - Unit tests
  - Integration tests

MULTI-TENANCY STRATEGY:
- Single SQL Server database
- TenantId column on ALL tenant-scoped tables
- EF Core Global Query Filters
- Tenant context resolved via:
  - JWT claims (authenticated)
  - URL or header (public QR access)
- ZERO tenant data leakage tolerance

CORE DOMAIN ENTITIES:
Tenant
User
Venue
Room
Seat
SeatFeature
QRCodeScan
File

Seat rules:
- PublicId (URL-safe, unique)
- Normalized coordinates (X, Y, Width, Height between 0–1)
- QRCodeValue (string)
- Metadata stored as JSON

QR RULE:
QR codes must resolve to:
https://app.local/t/{tenantSlug}/s/{seatPublicId}

DATABASE:
- EF Core migrations
- Seed data:
  - 1 demo tenant
  - 1 admin user
  - 1 venue
  - 1 room
  - 3 seats with generated QR codes

DOCKER REQUIREMENTS:
- Dockerfile for API
- docker-compose.yml including:
  - SQL Server
  - API
- ENV-based configuration
- No secrets in code

CI REQUIREMENTS:
Create `.github/workflows/ci.yml`:
- dotnet restore
- dotnet build
- dotnet test
- Validate migrations
- Fail on error

TESTING:
- Unit tests for domain & skills
- Integration tests for API
- Tests must run in CI

DOCUMENTATION:
README.md must clearly explain:
- Backend-first & phased approach
- SaaS & multi-tenant design
- MCP & Skills usage
- Database schema
- QR resolution flow
- How to run locally
- How to continue from last phase

PHASE PLAN (MANDATORY – FOLLOW EXACTLY):

PHASE 1 – Repository & Backend Skeleton
- Clean Architecture project structure
- Docker + docker-compose
- CI pipeline
- Base README
- Initial commit

PHASE 2 – Core Domain & MCP Contexts
- Domain entities
- Value objects
- Tenant context
- MCP definitions
- Skills skeletons
- Unit tests
- Commit

PHASE 3 – Database & EF Core
- DbContext
- Migrations
- Seed data
- Tenant query filters
- Integration tests
- Commit

PHASE 4 – Authentication & Authorization
- JWT
- Roles
- Tenant isolation enforcement
- Security middleware
- Commit

PHASE 5 – QR Resolution & Public API
- QR resolve logic
- Scan analytics
- Public endpoints
- Commit

STOP after each phase.
Summarize:
- What was done
- What was committed
- What the next phase will do

WAIT for explicit approval before continuing.

FINAL RULE:
Never jump ahead.
Never merge phases.
Never leave half-done work.

BEGIN WITH PHASE 1 
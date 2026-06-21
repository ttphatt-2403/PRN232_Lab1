# PRN232 LMS - Learning Management System

A REST API for managing courses, semesters, students, subjects, and enrollments built with **.NET 9** and **SQL Server**.

## 📋 Overview

**PRN232.LMS** is a Learning Management System API featuring:
- Clean Architecture (API → Services → Repositories)
- Generic Repository Pattern with Unit of Work
- Entity Framework Core with SQL Server
- Swagger/OpenAPI Documentation
- Docker & Docker Compose support
- Generic API Response wrapper
- Circular reference handling

## 🏗️ Project Structure

```
PRN232.LMS/
├── PRN232.LMS.API/              # ASP.NET Core Web API
│   ├── Controllers/             # API endpoints
│   ├── Requests/                # Request DTOs
│   ├── Responses/               # Response DTOs
│   └── Program.cs               # Dependency Injection & Configuration
├── PRN232.LMS.Repositories/     # Data Access Layer
│   ├── Entities/                # EF Core entities
│   ├── GenericRepository/       # Generic CRUD operations
│   ├── Repositories/            # Specific repository implementations
│   └── UnitOfWork/              # Unit of Work pattern
├── PRN232.LMS.Services/         # Business Logic Layer
│   ├── Interfaces/              # Service contracts
│   ├── Models/                  # Business models (DTOs)
│   └── Services/                # Service implementations
└── docker-compose.yml           # Docker services configuration
```

## 🔧 Prerequisites

- **.NET 9 SDK** or **Docker Desktop**
- **Visual Studio 2022** (optional, for local development)
- **SQL Server** (or use Docker)

## 🚀 Quick Start

### Option 1: Run with Docker Compose (Recommended)

Create the local environment file first:

```bash
copy .env.example .env
```

Change both values in `.env`, then run:

```bash
docker compose up --build
```

**Services:**
- **API**: http://localhost:8080
- **Swagger**: http://localhost:8080/swagger
- **SQL Server**: localhost:1433 (User: sa, Password: Your_Strong_Passw0rd!)

### Option 2: Run Locally

1. **Setup SQL Server database:**
   - Install SQL Server
   - Execute `db_LMS.txt` script in SQL Server Management Studio

2. **Configure secrets without committing them:**

   ```bash
   cd PRN232.LMS.API
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=LMS_Database;User Id=sa;Password=Your_Password;TrustServerCertificate=True;"
   dotnet user-secrets set "Jwt:Secret" "YourJwtSecretWithAtLeast32Characters"
   ```

3. **Build & Run:**
   ```bash
   cd PRN232.LMS.API
   dotnet restore
   dotnet build
   dotnet run
   ```

4. **Access API:** http://localhost:5000 (HTTP) or https://localhost:5001 (HTTPS)

## 📚 API Endpoints

### Students
- `GET /api/v1/students` - Search, sort and page students
- `GET /api/v2/students` - Version 2 student response
- `POST /api/v1/students` - Create a student (authenticated)
- `DELETE /api/v1/students/{id}` - Delete a student (Admin)

### Courses
- `GET /api/v1/courses` - Search, sort, page, select fields and expand
- `GET /api/v1/courses/{courseId}/students` - Nested students resource
- `POST /api/v1/courses` - Create a course (Admin)

### Semesters
- `GET /api/v1/semesters` - Get all semesters
- `POST /api/v1/semesters` - Create a semester (Admin)

### Subjects
- `GET /api/v1/subjects` - Get all subjects
- `POST /api/v1/subjects` - Create a subject (Admin)

### Authentication

- `POST /api/auth/login`
- `POST /api/auth/refresh-token`

Development users are created by the API using ASP.NET Core `PasswordHasher`:

- Admin: `admin` / `Admin@123`
- User: `user1` / `User@123`

These credentials are for local Lab 2 demonstrations only.

## 🐳 Docker Compose Details

### What happens on startup:
1. SQL Server container starts first
2. `db-init` service runs the database script from `db_LMS.txt`
3. API service starts after database is ready

### Stop services:
```bash
docker compose down
```

### Reset database (fresh DB):
```bash
docker compose down -v
docker compose up --build
```

### ⚠️ Security Note
Database and JWT secrets are read from the ignored `.env` file. Never commit `.env`.

## 📦 Database Schema

**Entities:**
- `Students` - Student records
- `Courses` - Course information
- `Semesters` - Academic semesters
- `Subjects` - Subject/course content
- `Enrollments` - Student enrollments in courses
- `Users` - Authentication accounts
- `RefreshTokens` - Rotating refresh tokens
- `AuditLogs` - Optional audit records

See `db_LMS.txt` for full schema definition.

## 🔄 Architecture

```
Request → Controller → Service → Repository → Entity Framework → SQL Server
Response ← ApiResponse<T> ← Service ← Repository ← Entity Framework ← Database
```

## 📝 Development Notes

- Generic Repository Pattern for consistent CRUD operations
- Unit of Work pattern for transaction management
- Services return business models (not entities) for better API contracts
- Circular reference handling in JSON serialization
- All API responses wrapped in `ApiResponse<T>` format

## 📞 Support

For issues or contributions, please check the GitHub repository.

---
**Last Updated:** May 27, 2026

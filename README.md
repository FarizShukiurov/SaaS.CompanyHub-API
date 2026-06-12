# 🏢 SaaS CompanyHub RESTful API

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker)
![JWT](https://img.shields.io/badge/JWT-black?style=for-the-badge&logo=JSON%20web%20tokens)

A production-ready, multi-tenant backend service designed for company-wide project and task management. This project demonstrates modern SaaS engineering practices — strict tenant data isolation, role-based access control, enterprise-grade validation, and fully containerized deployment.

## 🚀 Key Features & Architectural Highlights

* **Multi-Tenant Data Isolation (EF Core Global Query Filters):** Every tenant-scoped entity is automatically filtered at the database level via `AppDbContext` global query filters. Cross-tenant data access is prevented by design — records belonging to another organization resolve to `null` and return `404 Not Found`, eliminating data leaks.
* **JWT Authentication & Role-Based Authorization:** Secure endpoint protection with JSON Web Tokens. Registration provisions a new tenant and admin user; login embeds `tenantId`, `role`, and user identity as claims. Endpoints are guarded with `[Authorize]` and role policies (`Admin`, `Employee`).
* **Enterprise Validation (FluentValidation):** Robust request validation layers intercept invalid payloads — malformed emails, weak passwords, invalid task statuses — before they reach controllers or the database.
* **Global Exception Handling Middleware:** A centralized `GlobalExceptionHandler` catches unhandled runtime errors and returns standardized JSON Problem Details (`RFC 7231`), mapping domain exceptions like `ResourceNotFoundException` to safe, predictable HTTP responses.
* **Project Task Management with Assignments:** Full CRUD for tenant-scoped project tasks with a many-to-many assignment model. Admins create and update tasks; employees retrieve only tasks assigned to them via `/api/tasks/my-tasks`.
* **Task Comments with Author Context:** Threaded collaboration on tasks with author name and email enrichment. Comment creation is restricted to admins or users assigned to the task.
* **Self-Documenting OpenAPI/Swagger:** Swagger UI integration with XML code comments (`/// <summary>`), interactive sample payloads, and custom `SecurityDefinitions` for testing JWT Bearer tokens natively in the browser.
* **Automatic Database Migrations:** EF Core migrations are applied on application startup, ensuring the schema stays in sync across local development and Docker deployments.

## 🛠 Tech Stack

* **Framework:** ASP.NET Core Web API (.NET 8)
* **Database:** Microsoft SQL Server 2022
* **ORM:** Entity Framework Core (Code-First)
* **Authentication:** JWT Bearer + BCrypt password hashing
* **Validation:** FluentValidation
* **Containerization:** Docker & Docker Compose Orchestration

## 🐳 Quick Start & Deployment (Docker Compose)

The entire infrastructure (Web API + SQL Server) is fully containerized and can be launched with a single command.

### Prerequisites

* [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed and running.

### Installation Steps

1. **Clone the repository:**
   ```bash
   git clone https://github.com/FarizShukiurov/SaaS.CompanyHub-API
   cd SaaS.CompanyHub-API
   ```

2. **Spin up the containers:**
   ```bash
   docker compose up -d --build
   ```

3. **Explore the API:**
   Once the containers are healthy, open your browser and navigate to the interactive Swagger documentation:
   👉 **`http://localhost:8080/swagger`**

### Optional Environment Variables

| Variable      | Default               | Description                     |
|---------------|-----------------------|---------------------------------|
| `SA_PASSWORD` | `CompanyHub_Dev!2024` | SQL Server SA password          |
| `API_PORT`    | `8080`                | Host port mapped to the Web API |
| `DB_PORT`     | `1433`                | Host port mapped to SQL Server  |

## 📌 Core API Endpoints

### 🔑 Authentication
* `POST /api/auth/register` — Register a new company (tenant) with an admin user.
* `POST /api/auth/login` — Authenticate credentials and receive a JWT (includes `tenantId` and `role` claims).

### 👥 User Management `[Admin Only]`
* `POST /api/users` — Register a new employee within the current tenant.
* `GET /api/users` — Retrieve all employees for the current organization.

### 📋 Project Tasks `[Protected]`
* `POST /api/tasks` — Create a new project task with optional user assignments `[Admin]`.
* `GET /api/tasks` — List all tasks for the current tenant.
* `PUT /api/tasks/{id}` — Update task title, description, status, and assignments `[Admin]`.
* `GET /api/tasks/my-tasks` — Retrieve tasks assigned to the currently authenticated employee.

### 💬 Task Comments `[Protected]`
* `POST /api/comments/task/{taskId}` — Add a comment to a task (admin or assigned users only).
* `GET /api/comments/task/{taskId}` — Retrieve all comments for a task, ordered by most recent first.

## 🏗 Architecture Overview

```
Client Request
     │
     ▼
JWT Middleware ──► Extract tenantId + role claims
     │
     ▼
Controller ──► FluentValidation ──► AppDbContext (Global Query Filters)
     │
     ▼
SQL Server (tenant-scoped data)
```

Each authenticated request carries a `tenantId` claim resolved by `HttpTenantProvider`. EF Core global query filters on `ProjectTask`, `User`, `TaskComment`, and `TaskAssignment` ensure every query is scoped to the current tenant automatically — no manual `WHERE TenantId = ...` clauses required in controllers.

---
*Maintained and developed with high-quality coding principles. Available for professional freelance opportunities and contract-based backend architecture roles.*

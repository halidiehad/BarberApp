# BarberApp - Barber Appointment System

A RESTful Web API built with ASP.NET Core (.NET 10) for managing barber appointments.

## Tech Stack

- **Backend:** ASP.NET Core Web API (.NET 10)
- **Database:** SQL Server (Docker locally, Azure SQL in production)
- **ORM:** Entity Framework Core
- **Auth:** JWT Bearer Tokens
- **Frontend:** HTML + CSS + JavaScript

## Prerequisites

- .NET 10 SDK
- Docker Desktop (for local SQL Server)

## How to Run

### 1. Start SQL Server
```bash
docker run -e 'ACCEPT_EULA=Y' -e 'SA_PASSWORD=BarberApp123!' -p 1433:1433 --name barber-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Run Migrations
```bash
cd BarberApp.API
dotnet ef database update
```

### 3. Start the API
```bash
dotnet run
```

API runs at: `http://localhost:5192`  
Swagger UI: `http://localhost:5192/swagger`  
Frontend: `http://localhost:5192/frontend/index.html`

## Folder Structure

```
BarberApp.API/
├── Controllers/        # API endpoints
├── Data/               # DbContext
├── DTOs/               # Data Transfer Objects
├── Models/             # Entity models
├── Repositories/       # Data access layer (interfaces + implementations)
├── Services/           # Business logic
├── wwwroot/frontend/   # HTML frontend
├── Program.cs          # App entry point
└── appsettings.json    # Configuration
```

## API Endpoints

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | /api/Auth/register | No | Register user |
| POST | /api/Auth/login | No | Login, returns JWT |
| GET | /api/Barbers | No | Get all barbers |
| POST | /api/Barbers | Admin | Add barber |
| DELETE | /api/Barbers/{id} | Admin | Delete barber |
| GET | /api/Appointments | Admin | Get all appointments |
| GET | /api/Appointments/my | User | Get my appointments |
| POST | /api/Appointments | User | Book appointment |
| PUT | /api/Appointments/{id} | User/Admin | Update appointment |
| DELETE | /api/Appointments/{id} | User/Admin | Delete appointment |

## Roles

- **Customer** - Can book and manage own appointments
- **Admin** - Can manage barbers and view all appointments

## Business Rules

- Appointments only between 09:00 - 18:00
- Cannot book in the past
- No double-booking for the same barber at the same time

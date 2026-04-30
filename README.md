# GroceryStore API - Clean Architecture Implementation

This is a production-ready ASP.NET Core 8 Web API project utilizing Clean Architecture, EF Core, JWT Authentication, and modern best practices.

## Features
- **Clean Architecture**: Domain, Application, Infrastructure, and API layers.
- **Repository Pattern**: Generic and specific repository implementations.
- **Dependency Injection**: Fully configured services and repositories.
- **Security**: JWT-based authentication with Role-based access control (Admin/User).
- **Validation**: FluentValidation for input safety.
- **Mapping**: AutoMapper for DTO to Entity conversions.
- **Database**: SQL Server (LocalDB) with auto-seeding.
- **Global Error Handling**: Custom middleware for consistent error responses.
- **Swagger**: Integrated JWT testing through the UI.
- **Testing**: Unit tests using xUnit and Moq.

## Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server Express / LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)

## Installation & Setup

1. **Clone or Extract** the project files.
2. **Open Terminal** in the root directory.
3. **Restore Dependencies**:
    dotnet restore

4. **Database Setup**:
   The application uses `Database.EnsureCreated()` in `Program.cs`. This will automatically create the database and seed initial categories/groceries if they don't exist using the connection string in `appsettings.json`.

   Standard Connection String used: `Server=(localdb)\mssqllocaldb;Database=GroceryStoreDb;Trusted_Connection=True;`

## Running the Application

1. **Run the API**:
    cd GroceryStore.API
    dotnet run

2. **Access Swagger UI**:
   Open your browser to `https://localhost:7124/swagger` (Check console output for exact port).

## Authentication Instructions

The API is protected. To perform write operations (POST/PUT/DELETE), you must authenticate as an Admin.

1.  **Login**:
    Send a `POST` to `/api/Auth/login` with:
    {
      "username": "admin",
      "password": "password123"
    }

2.  **Use Token**:
    Copy the returned `Token`.
    In Swagger, click **Authorize**, type `Bearer YOUR_TOKEN`, and click Authorize.

## Running Tests
Run the unit tests from the root directory:
    dotnet test

## Troubleshooting
- **Database Error**: Ensure SQL Server LocalDB is installed and running.
- **JWT Key**: Ensure the `Jwt:Key` in `appsettings.json` is at least 32 characters long for HmacSha256.
- **Port Conflict**: If port 7124 is in use, check `Properties/launchSettings.json` in the API project to change ports.

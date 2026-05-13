# GameTracker

GameTracker is an ASP.NET Core game tracking platform for browsing, managing, reviewing, and organizing video games.

The solution contains an MVC web application, a REST API, a shared business layer, a shared data layer, and a SQL Server database script. It was built as a full-stack .NET project with role-based access, admin management screens, user game libraries, ratings, review approval, and API logging.

## Repository description

ASP.NET Core game tracking platform with MVC web app, JWT Web API, SQL Server, EF Core, user libraries, ratings, review approval, and admin CRUD.

## Features

- User registration and login
- Cookie authentication for the MVC web application
- JWT authentication for the Web API
- Role-based access for Admin and User accounts
- Game browsing with search, filtering, and pagination
- Admin CRUD for games
- Admin CRUD for game types
- Admin CRUD for genres
- Admin management for game-genre relationships
- User game library with status, rating, and review text
- Review approval workflow for admin users
- User profile editing
- User list and user details for admins
- Log storage and log viewing
- Swagger UI for testing API endpoints
- SQL Server database script with sample data

## Tech stack

- C#
- .NET 8
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- AutoMapper
- JWT Bearer authentication
- Cookie authentication
- Swagger / Swashbuckle
- Bootstrap
- Razor Views

## Solution structure

```text
GameTracker/
├── Database/
│   └── Database.sql
├── GameTracker/
│   ├── GameTracker.sln
│   ├── GameTracker.Business/
│   │   ├── Dtos/
│   │   ├── Mapping/
│   │   └── Services/
│   ├── GameTracker.Data/
│   │   ├── Entities/
│   │   └── GameTrackerDbContext.cs
│   ├── WebAPI/
│   │   ├── Controllers/
│   │   ├── Models/
│   │   ├── Data/
│   │   └── Program.cs
│   └── WebApp/
│       ├── Controllers/
│       ├── Models/
│       ├── ViewModels/
│       ├── Views/
│       ├── Data/
│       └── Program.cs
└── README.md
```

## Projects

### WebApp

`WebApp` is the ASP.NET Core MVC application. It provides the browser-based interface for users and admins.

Main functionality:

- Login and registration
- Game browsing
- Search and filtering
- User game library
- Ratings and reviews
- Admin CRUD screens
- Review approval
- Log overview
- User profile editing

### WebAPI

`WebAPI` is the REST API project. It exposes API endpoints for authentication, games, genres, game types, game-genre relationships, and logs.

Main functionality:

- JWT login and registration
- Game CRUD API
- Search API
- Genre API
- Game type API
- Logs API
- Swagger documentation

### GameTracker.Business

`GameTracker.Business` contains DTOs, mapping configuration, and service logic used by the application.

### GameTracker.Data

`GameTracker.Data` contains shared Entity Framework Core entities and the database context.

## Database

The project uses SQL Server.

Main tables:

- `Game`
- `GameType`
- `Genre`
- `GameGenre`
- `User`
- `UserGame`
- `Log`

The database script is located here:

```text
Database/Database.sql
```

Before running the application, create the database in SQL Server Management Studio and execute the script.

If the database does not already exist, create it first:

```sql
CREATE DATABASE GameTrackerDB;
GO

USE GameTrackerDB;
GO
```

Then execute the rest of the SQL script.

## Configuration

Both `WebApp` and `WebAPI` use a SQL Server connection string.

Update these files before running the project locally:

```text
GameTracker/WebApp/appsettings.json
GameTracker/WebAPI/appsettings.json
```

Example connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=GameTrackerDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

The API also uses JWT settings:

```json
{
  "Jwt": {
    "Key": "CHANGE_ME_TO_A_LONG_RANDOM_DEVELOPMENT_KEY_32_CHARS_MINIMUM",
    "Issuer": "GameTracker",
    "Audience": "GameTrackerUsers",
    "ExpiresMinutes": 60
  }
}
```

Do not use a real production JWT secret in a public repository.

## How to run

### 1. Clone the repository

```bash
git clone https://github.com/j4cksparr0w/GameTracker.git
cd GameTracker
```

### 2. Open the solution

Open this file in Visual Studio:

```text
GameTracker/GameTracker.sln
```

### 3. Restore NuGet packages

Visual Studio should restore packages automatically. If needed, run:

```bash
dotnet restore GameTracker/GameTracker.sln
```

### 4. Create the database

Open SQL Server Management Studio and run:

```text
Database/Database.sql
```

Make sure the database name matches the connection string:

```text
GameTrackerDB
```

### 5. Update connection strings

Update the connection strings in:

```text
GameTracker/WebApp/appsettings.json
GameTracker/WebAPI/appsettings.json
```

### 6. Run the application

In Visual Studio, run the MVC project:

```text
WebApp
```

Optional: run the API project too:

```text
WebAPI
```

The API includes Swagger UI, usually available at:

```text
https://localhost:<port>/swagger
```

The exact port depends on your local launch settings.

## Notes for demo data

The SQL script includes sample games, game types, genres, users, and hashed passwords for demo/testing purposes.

For a real deployment, replace demo users, use strong password hashing, move secrets out of `appsettings.json`, and configure production-safe authentication settings.

## Security notes

Before publishing this project publicly:

- Do not commit real database passwords.
- Do not commit real JWT secrets.
- Do not commit `.user`, `.suo`, `.vs`, `bin`, or `obj` files.
- Replace local machine-specific connection strings with generic local examples.
- Keep production settings outside the repository.

## Author

Created by **j4cksparr0w**.

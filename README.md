# Real Estate Website

Real estate listing and management system built with **ASP.NET Core MVC**. Users can list and browse properties such as villas, offices and farms.

## Features

- Create, edit and browse property listings with multiple images
- Comments on listings and "add to favourites"
- Map integration to show each property's location
- User registration and login with **ASP.NET Core Identity** and role-based authorization
- Admin dashboard to manage users and listings

## Tech stack

| Layer | Technology |
|-------|------------|
| Backend | C#, ASP.NET Core MVC (.NET 8) |
| Data | Entity Framework Core, SQL Server |
| Auth | ASP.NET Core Identity |
| Frontend | Razor views, Bootstrap, SweetAlert2 |

## Project structure

```
Controllers/   MVC controllers (Estate, Admin, User, Home)
Models/        Domain entities (Estate, EstateImages, Comment, SaveEstate, AppUser)
Repo/          Repository layer (data access)
Services/      Application services (e.g. email)
Data/          AppDbContext
Migrations/    EF Core migrations
```

## Getting started

1. Clone the repository and open `EstateWebsite.sln`.
2. Update `ConnectionStrings:MyCon` in `appsettings.json` if you don't use LocalDB.
3. Apply migrations:
   ```bash
   dotnet ef database update
   ```
4. (Optional) Configure email sending with user secrets — never commit real credentials:
   ```bash
   dotnet user-secrets set "EmailSettings:From" "you@example.com"
   dotnet user-secrets set "EmailSettings:Password" "your-app-password"
   ```
5. Run:
   ```bash
   dotnet run
   ```

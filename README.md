# Blood Donation & Request Portal (ASP.NET Core 8 MVC, SQLite)

A minimal, clean starter to manage blood donors and requests with simple matching by city and blood group.

## Features
- Donor registration and management (CRUD)
- Post blood requests and list them by urgency
- One-click **Match** to find available donors in the same city with the same blood group
- SQLite database (no setup required), automatic create + seed on first run
- Razor views with a modern, dark UI
- .NET 8, EF Core, MVC

## Prerequisites
- [.NET SDK 8+](https://dotnet.microsoft.com/download) installed

## How to Run
1. Open a terminal in the project folder.
2. Restore packages:
   ```bash
   dotnet restore
   ```
3. Run the app:
   ```bash
   dotnet run
   ```
4. Open the URL shown in the console (typically `https://localhost:7185` or similar).

> The SQLite DB (`app.db`) is created automatically on first run with some sample data.

## Project Structure
```
Controllers/      // MVC Controllers (Home, Donors, Requests)
Data/             // DbContext + Seed
Models/           // Donor, BloodRequest, BloodGroup enum
Views/            // Razor views (CRUD + match)
wwwroot/          // Static files (CSS/JS)
Program.cs        // App bootstrap
appsettings.json  // Connection strings
```

## Notes
- This is a starter template to help you demo quickly. You can easily add authentication (Identity), authorization (roles for Admin/Staff), and richer matching logic (compatible groups, distance radius) as next steps.
- To switch to SQL Server, change the `UseSqlite` call to `UseSqlServer` and update the connection string in `appsettings.json`. Then replace `EnsureCreated()` with migrations.

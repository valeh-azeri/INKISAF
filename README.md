# Özünü İnkişaf

[![Build Android APK](https://github.com/valeh-azeri/INKISAF/actions/workflows/build-android.yml/badge.svg)](https://github.com/valeh-azeri/INKISAF/actions/workflows/build-android.yml)
[![Deploy Web](https://github.com/valeh-azeri/INKISAF/actions/workflows/deploy-web.yml/badge.svg)](https://github.com/valeh-azeri/INKISAF/actions/workflows/deploy-web.yml)

A religious reading tracker for groups: a PDF library, shared Quran completion cycles (khatim), duas, weekly checklists and admin reports. One ASP.NET Core API serves a mobile app and an installable web app (PWA).

## Features

- **Library** – admins upload PDF books. The app remembers each reader's last page.
- **Khatim** – a 30-part Quran cycle shared by the group. Members claim and complete parts, and a new cycle opens automatically when all 30 are done.
- **Duas** – Arabic text, translation and transliteration, with an optional PDF.
- **Weekly checklist** – admins publish weekly goals and members mark their progress day by day.
- **Reports** – rankings by week, month, year or custom range, based on an append-only points log.
- **User management** – admin and member roles with JWT authentication.

## Tech stack

| Part | Technology |
|---|---|
| API | ASP.NET Core Web API (.NET 8), JWT, Swagger |
| Data | Entity Framework Core 8 (Code First), SQL Server |
| Mobile / desktop | .NET MAUI Blazor Hybrid (.NET 8) |
| Web | Blazor WebAssembly PWA (.NET 10) |
| CI/CD | GitHub Actions: Android APK release and GitHub Pages deployment |

## Architecture

The solution follows Clean Architecture:

```
src/
  OzunuInkisaf.Domain          Entities and enums, no dependencies
  OzunuInkisaf.Contracts       DTOs shared by the API and the clients
  OzunuInkisaf.Application     Business rules and services
  OzunuInkisaf.Infrastructure  EF Core, migrations, JWT, password hashing, file storage
  OzunuInkisaf.WebApi          Controllers and startup
clients/
  OzunuInkisaf.Maui            Mobile and desktop app
  OzunuInkisaf.Web             Web app (PWA)
```

## Run the API locally

Requirements: the .NET 10 SDK, the .NET 8 runtime, and SQL Server or LocalDB.

1. Check `ConnectionStrings:DefaultConnection` in `src/OzunuInkisaf.WebApi/appsettings.json`. It points to LocalDB by default.
2. Choose a password (at least 8 characters) for the first admin account:

   ```
   dotnet user-secrets set "Seed:AdminPassword" "<your password>" --project src/OzunuInkisaf.WebApi
   ```

3. Start the API:

   ```
   dotnet run --project src/OzunuInkisaf.WebApi
   ```

Migrations are applied at startup, so the database is created on the first run. Swagger UI is available at `https://localhost:7001/swagger`.

If the database has no admin, the first run creates the user `admin` with that password. Without the setting, no admin is created and the log explains why.

## Run the clients

Both clients use the hosted API by default. To use a local API, change the address in:

- **Web:** `clients/OzunuInkisaf.Web/Program.cs`
- **MAUI:** `clients/OzunuInkisaf.Maui/Services/ApiSettings.cs` (the Android emulator reaches the host machine at `10.0.2.2`)

Start the web app:

```
dotnet run --project clients/OzunuInkisaf.Web
```

The MAUI app needs the .NET MAUI workload, and iOS builds also need a Mac with Xcode. A ready-made APK is on the [Releases](https://github.com/valeh-azeri/INKISAF/releases) page.

## Before deploying

- Set `Seed__AdminPassword` as an environment variable for the first start. You can remove it once the admin exists.
- Set your own `Jwt__Secret` as an environment variable. Do not use the development value.
- Keep the production connection string in the server's configuration, not in the repository.

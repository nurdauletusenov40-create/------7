# CampusConnect

CampusConnect is an ASP.NET Core MVC application for managing university student profiles. It uses Razor views, Entity Framework Core, SQLite, ASP.NET Core Identity, role authorization, search, pagination, and secure profile-image uploads.

## Technologies

- .NET 10 / ASP.NET Core MVC
- C#
- Entity Framework Core 10
- SQLite
- ASP.NET Core Identity
- Razor Views
- xUnit and WebApplicationFactory tests

## Requirements

- .NET 10 SDK
- EF Core CLI 10
- Windows, Linux, or macOS
- Optional: IIS and the .NET Hosting Bundle on Windows

## Project structure

- `Controllers/` - MVC controllers
- `Models/` - student and Identity user models
- `ViewModels/` - forms and list state
- `Views/` - Razor pages
- `Data/AppDbContext.cs` - EF Core and Identity database context
- `Services/ProfileImageStorage.cs` - validated image storage
- `Migrations/` - EF Core migration history
- `Tests/` - automated test project
- `Documentation/` - test, bug-fix, presentation, and demo documents
- `publish/` - Release publish output

## Installation

```powershell
dotnet restore CampusConnect.slnx
dotnet tool install --global dotnet-ef --version 10.0.15
```

## Database configuration

Development uses `Data Source=campusconnect.db` in `appsettings.json`. No credentials are stored. Production must use an environment variable:

```powershell
$env:ConnectionStrings__DefaultConnection = "Data Source=C:\inetpub\campusconnect\campusconnect.db"
```

SQLite database files and upload directories must be writable by the application pool identity.

## Database backup and migration

Create a backup before deployment:

```powershell
Copy-Item campusconnect.db campusconnect.db.backup
```

Check migrations:

```powershell
dotnet ef migrations list --context AppDbContext
```

Apply migrations explicitly:

```powershell
dotnet ef database update --context AppDbContext
```

The application does not migrate the database automatically. For deployment rollback, stop the application and restore the SQLite backup with `Copy-Item`.

## Development startup

```powershell
dotnet run --project CampusConnect.csproj
```

Open the HTTP or HTTPS URL printed by .NET. Student registration and login are available from the account menu.

## Release and production startup

```powershell
dotnet restore CampusConnect.slnx
dotnet build CampusConnect.slnx -c Release
dotnet test Tests/CampusConnect.Tests.csproj -c Release
dotnet publish CampusConnect.csproj -c Release -o ./publish
```

Run the published application:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:ASPNETCORE_URLS = "http://127.0.0.1:5211"
dotnet .\publish\CampusConnect.dll
```

## Identity roles and test accounts

The application creates `Admin` and `Student` roles when it starts. A new registration automatically receives the `Student` role.

To create an administrator explicitly and securely, set environment variables before starting the application:

```powershell
$env:ADMIN_EMAIL = "admin@example.local"
$env:ADMIN_PASSWORD = "<a strong temporary password>"
dotnet run --project CampusConnect.csproj
```

Remove the environment variables after startup, or store them using the platform secret manager. Do not place real passwords in source control or `appsettings.json`.

## Security

- Student CRUD access requires authentication.
- Create, edit, and delete operations require the `Admin` role.
- Forms use antiforgery tokens.
- Login URLs are validated as local redirects.
- Images accept only JPEG/PNG signatures, matching MIME types, and a 2 MB limit.
- Production uses the exception handler and HSTS.
- The developer exception page is enabled only in Development.

## Testing

```powershell
dotnet test Tests/CampusConnect.Tests.csproj -c Release
```

The test project currently checks model validation, authorization redirects, Production error handling, search/pagination data, image-upload validation, and Identity schema creation. The current Release suite contains 12 test scenarios.

## IIS deployment

1. Install the matching .NET 10 Hosting Bundle and restart IIS.
2. Publish with `dotnet publish`.
3. Create a website or application in IIS.
4. Set Application Pool `.NET CLR version` to `No Managed Code`.
5. Set the physical path to the publish directory.
6. Grant Modify permissions to `IIS_IUSRS` or the configured application pool identity for `App_Data` and the SQLite database directory.
7. Configure the HTTPS binding and a valid certificate.
8. Set `ASPNETCORE_ENVIRONMENT=Production`.
9. Set `ConnectionStrings__DefaultConnection` and any optional `ADMIN_*` variables in IIS environment settings.
10. Apply migrations from an authorized deployment workstation or the server, then start the IIS site.

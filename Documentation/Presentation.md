# CampusConnect Final Presentation

## Slide 1 – Project Introduction
- CampusConnect is a university student-management system.
- It supports student profiles and account-based access.
- The project is prepared for academic demonstration.

## Slide 2 – Technologies and Architecture
- ASP.NET Core MVC with Razor Views.
- .NET 10, C#, Entity Framework Core, and SQLite.
- ASP.NET Core Identity provides users and roles.
- MVC controllers, models, view models, views, and services form the architecture.

## Slide 3 – Main Application Functionality
- Dashboard and student listing.
- Create, details, edit, and delete operations.
- Search by name or specialty.
- Pagination preserving search criteria.
- Secure JPEG/PNG profile uploads.
- Registration, login, logout, Admin role, and Student role.

## Slide 4 – Functional Testing Results
- 12 automated tests passed.
- Anonymous access to `/Students` redirects to login.
- Validation, search/pagination, Identity tables, and Production error behavior were tested.
- Registration, browser CRUD, uploads, and role-based deletion require manual verification.

## Slide 5 – Debugging and Error Correction
- Fixed EF Core Identity model configuration for passkey metadata.
- Added authentication and role authorization to previously open CRUD operations.
- Removed automatic migration startup behavior.
- Corrected test-project separation and clean-publish database setup.

## Slide 6 – Production Security and Publishing
- Developer exception page is enabled only in Development.
- Production uses exception handling, HTTPS redirection, and HSTS.
- No credentials or private secrets are stored in source configuration.
- Release build and publish completed successfully.
- IIS requires Hosting Bundle, HTTPS, No Managed Code pool, folder permissions, and environment variables.

## Slide 7 – Conclusion
- CampusConnect contains working MVC, database, Identity, search, pagination, and upload features.
- Automated tests and a Release publish verify major behavior.
- Remaining browser interactions are clearly identified for manual demonstration.

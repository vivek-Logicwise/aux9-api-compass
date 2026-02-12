# aux9-api-compass

Enterprise backend API built on .NET 9.0 with the layered pattern:
Controller => Manager => Repository => Mapper

## Projects
- aux9-compass.API: ASP.NET Core Web API
- aux9-compass.DAL: Data access layer (EF Core)
- aux9-compass.Domain.Objects: DTOs and domain models

## Local setup
1. Update connection string in appsettings.json.
2. Configure Firebase settings under Authentication:Firebase.
3. Build the solution.

## Run
Use your preferred launch profile in the API project.

## Notes
- Swagger is gated by the ShowSwagger flag.
- Authorization uses Firebase JWT plus ActiveAuth checks via AuthorizationEntries table.

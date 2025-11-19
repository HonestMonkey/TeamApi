# TeamApi
.NET 8 Web API sample for IT3045C final project.

## Quick start
1. Install .NET 8 SDK.
2. From the project folder run:
   - `dotnet restore`
   - `dotnet tool restore` (optional)
   - `dotnet ef migrations add InitialCreate`
   - `dotnet ef database update`
   - `dotnet run`
3. Open the NSwag UI: `http://localhost:5000/swagger` or check the console output for the exact URL.

## Project structure
- Controllers/ : CRUD controllers for TeamMembers, Hobbies, Breakfasts, Books
- Data/ : AppDbContext
- Models/ : Entity classes

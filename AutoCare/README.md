# AutoCare
Domain (Entities, Enums) <- Application (Interfaces, Mappings, Models) <- Infrastructure (Data, Services) <- API (Controllers). Tests cover the booking rule.

## Run (Mac)
1. Database: `docker start autocare-sql`
2. In this folder, in the Mac Terminal app:
       dotnet tool restore
       dotnet ef migrations add Initial -p AutoCare.Infrastructure -s AutoCare.API   (first time only)
       dotnet run --project AutoCare.API
3. Second terminal: `cd web && npm install && npm run dev`, then open http://localhost:5173

Tests: `dotnet test AutoCare.Tests`
Solution file (optional): `dotnet new sln -n AutoCare && dotnet sln add */*.csproj`
Swagger: http://localhost:5080/swagger
Promote a user: `UPDATE Users SET Role=1 WHERE Email='x@y.com'` (1 = ServiceAdvisor)

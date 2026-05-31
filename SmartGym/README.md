**SmartGym - Backend API**

SmartGym is a scalable gym management system built with .NET Core using Clean Architecture. It focuses on essential modules such as authentication, trainer and member management, and session booking. The backend demonstrates best practices in modular design, secure authentication, and role-based access control.

**Demo Video**

- **Smartgym** - [Smartgym Demo]()

**Project Structure**

- **SmartGym.API** – Entry point (controllers, middleware, startup)
- **SmartGym.Application** – Business logic, services, DTOs
- **SmartGym.Domain** – Core models and enums
- **SmartGym.Infrastructure** – EF Core, DB context, data access
- **SmartGym.Tests** – Unit tests using xUnit

**Stakeholders and Roles**

- **Admin** – Full control over users, trainers, members, and session bookings
- **Trainer** – View assigned sessions and member information
- **Member** – Register, login, and manage session bookings

**Implemented Features**

**Authentication**

- JWT-based login and registration
- Password hashing with BCrypt
- Role-based access using `[Authorize]` attributes

**Trainer Module**

- Full Create, Read, Update, Delete (CRUD) operations
- PATCH support for status updates
- Soft delete functionality using an `IsActive` flag
- AutoMapper integration for clean DTO mapping

**User Module**

- Secure Admin-only access to manage users
- Role-based authorization for user-related endpoints

**Session Booking Module**

- Create, update, and delete session bookings
- Retrieve bookings by ID, status, or assigned trainer
- Role-based access for Admin and Members
- Enum support for session status (e.g., Scheduled, Completed)
- Includes navigation properties for Trainer and Member

**EF Core Integration**

- MySQL database configured through `SmartClinicDbContext`
- Entity Framework Core migrations for schema creation and updates
- Reliable and tested database connectivity

**Testing**

- All endpoints tested using Postman and Swagger UI
- Protected routes return appropriate 401 responses for unauthorized access

**Security and JWT**

- Uses a secure 32+ character secret key for JWT
- JWT configuration set up in `appsettings.json`
- Authentication middleware registered in `Program.cs`
- Role-based endpoint protection using standard ASP.NET Core authorization

**Getting Started**

**Prerequisites**

- .NET 8 SDK
- MySQL Server
- Visual Studio or Visual Studio Code

**Setup Instructions**

1. Clone the repository
2. Navigate to the project folder:  
   `cd SmartGym`
3. Update the MySQL connection string in `appsettings.json`
4. Apply the EF Core migrations:  
   `dotnet ef database update --project SmartGym.Infrastructure --startup-project SmartGym.API`
5. Run the API:  
   `dotnet run --project SmartGym.API`
6. Open Swagger UI to test endpoints:  
   `https://localhost:{port}/swagger`

**Tech Stack**

- **Backend:** ASP.NET Core (.NET 8)
- **Architecture:** Clean Architecture
- **Database:** MySQL, Entity Framework Core
- **Authentication:** JWT, BCrypt
- **Testing:** Swagger, Postman, xUnit
- **DevOps:** Azure Pipelines, GitHub Actions
- **Version Control:** Git and GitHub

**Project Status**

- Authentication, User, Trainer, Member, and Session Booking modules are complete
- JWT-based authentication and role protection implemented
- API functionality tested and stable
- Upcoming: Membership plans, Payment module, Azure deployment

**Author**

**Hariram Subramanian**  

.NET Backend Developer (2 years experience)  

**Email:** hariramsubramanian10@gmail.com
**GitHub:** [https://github.com/Hariram47](https://github.com/Hariram47)  
**LinkedIn:** [https://www.linkedin.com/in/hariram/](https://www.linkedin.com/in/hariram-s-88586a1a6/)
# AutoCare – Automobile Service Management System

AutoCare is a full-stack automobile service management application built using ASP.NET Core Web API and React.js with Clean Architecture. It simplifies workshop operations by managing customers, vehicles, mechanics, service appointments, repair records and invoices.

The application demonstrates modular backend development, secure JWT authentication, role-based access control, Entity Framework Core integration and a responsive React dashboard.

## Project Structure

- **AutoCare.API** – Entry point, REST API controllers, middleware and application configuration.
- **AutoCare.Application** – Business rules, service interfaces, DTOs and AutoMapper configurations.
- **AutoCare.Domain** – Core entities, enums and domain models.
- **AutoCare.Infrastructure** – Entity Framework Core, SQL Server DbContext and service implementations.
- **AutoCare.Tests** – Unit tests using xUnit for appointment booking rules.
- **web** – React.js frontend with dashboard and management modules.

## Stakeholders and Roles

- **Admin** – Manage users, customers, vehicles, mechanics, appointments, repairs and invoices.
- **Service Advisor** – Manage workshop operations, customers, vehicles and service appointments.
- **Mechanic** – Access workshop management functionality according to assigned permissions.

## Implemented Features

### Authentication & User Management

- JWT-based user registration and login.
- Password hashing using BCrypt.
- Role-based access control using ASP.NET Core `[Authorize]` attributes.
- Secure authentication middleware.
- Admin, Service Advisor and Mechanic roles.

### Customer Management

- Create, retrieve, update and delete customer records.
- Manage customer names, phone numbers and email addresses.
- Customer information linked to registered vehicles.

### Vehicle Management

- Register and manage customer vehicles.
- Store vehicle registration numbers, brand, model and manufacturing year.
- Maintain vehicle-to-customer relationships.
- Store optional Vehicle Identification Numbers (VIN).

### Mechanic Management

- Create, update and delete mechanic records.
- Manage mechanic specializations.
- Track mechanic availability using status enums.

### Appointment Management

- Create, update and delete service appointments.
- Assign vehicles and mechanics to appointments.
- Track appointment status (Booked, InProgress, Completed, Cancelled).
- Implement booking conflict validation.
- Prevent overlapping jobs for the same mechanic within a one-hour booking window.

### Repair Management

- Create and manage vehicle repair records.
- Assign mechanics to repair jobs.
- Maintain repair descriptions and spare parts information.
- Track repair status (Pending, InProgress, Completed).

### Invoice & Billing Management

- Generate invoices for completed or ongoing repair records.
- Calculate labour and spare parts costs.
- Automatically calculate total invoice amounts.
- Track payment status (Paid / Unpaid).

## React Frontend & Dashboard

- Built using React.js and JavaScript.
- Integrated backend APIs using Axios.
- Implemented React Router for navigation.
- JWT token storage and automatic authorization headers.
- Responsive dashboard with sidebar navigation.
- Dashboard statistics for customers, vehicles, appointments, repairs and revenue.
- Six-month paid revenue overview.
- Today's workshop appointment schedule.
- Search, sorting and pagination for management tables.
- Add and edit forms with related entity selection.
- Delete operations with confirmation.
- Login and registration screens.

## EF Core Integration

- SQL Server database configured through `Db` (DbContext).
- Entity Framework Core for database operations.
- Code-First database migrations.
- Entity relationships configured using Fluent API.
- Unique email constraint for users.
- Restricted delete behavior for related records.
- Automatic database migration during application startup when migrations are available.

## Testing

- Unit testing using xUnit.
- Tested appointment booking conflict validation.
- Verified different booking scenarios, including overlapping appointments, separate mechanics and booking time intervals.
- API endpoints can be explored using Swagger UI.
- Additional API testing can be performed using Postman.

## Security & Authorization

- JWT-based authentication.
- BCrypt password hashing.
- Role-based endpoint protection.
- Admin-only delete operations for management resources.
- Admin and Service Advisor permissions for creating and updating workshop records.
- Eight-hour JWT token expiration.
- Centralized API exception handling.

## Getting Started

### Prerequisites

- .NET 8 SDK
- Node.js and npm
- Microsoft SQL Server
- Docker Desktop (if running SQL Server through Docker)
- Visual Studio Code or Visual Studio

### Setup Instructions

**1. Clone the repository**

```bash
git clone https://github.com/Hariram47/AutoCare.git
cd AutoCare
```

**2. Configure SQL Server**

Make sure SQL Server is running and update the connection string in `AutoCare.API/appsettings.json`.

**3. Restore .NET tools and dependencies**

```bash
dotnet tool restore
dotnet restore
```

**4. Create the initial database migration**

If the project does not already contain an initial migration:

```bash
dotnet ef migrations add Initial --project AutoCare.Infrastructure --startup-project AutoCare.API
```

**5. Apply database migrations**

```bash
dotnet ef database update --project AutoCare.Infrastructure --startup-project AutoCare.API
```

**6. Run the backend API**

```bash
dotnet run --project AutoCare.API
```

Swagger UI:

```text
http://localhost:5080/swagger
```

**7. Run the React frontend**

Open a second terminal:

```bash
cd web
npm install
npm run dev
```

Open the application:

```text
http://localhost:5173
```

**8. Run unit tests**

From the root project folder:

```bash
dotnet test AutoCare.Tests
```

**Note:** The first registered user automatically receives the Admin role. Subsequent registrations receive the Mechanic role by default. A Service Advisor role can be assigned through the database.

## Tech Stack

- **Frontend:** React.js, JavaScript, HTML5, CSS3, Axios, React Router, Vite
- **Backend:** C#, ASP.NET Core Web API (.NET 8)
- **Architecture:** Clean Architecture, Dependency Injection, SOLID principles
- **Database:** Microsoft SQL Server, Entity Framework Core
- **Authentication:** JWT, BCrypt, Role-Based Access Control
- **Object Mapping:** AutoMapper
- **Testing:** xUnit
- **API Documentation:** Swagger / OpenAPI, Postman
- **Version Control:** Git and GitHub

## Project Status

- Authentication and role-based authorization implemented.
- Customer, Vehicle and Mechanic modules implemented.
- Appointment scheduling with booking conflict validation implemented.
- Repair management implemented.
- Invoice and billing management implemented.
- React frontend integrated with backend APIs.
- Dashboard and management screens implemented.
- Unit tests for appointment booking rules implemented.
- Upcoming: Enhanced reporting, expanded integration testing and Azure deployment.

## Author

**Hariram Subramanian**

.NET Backend Developer (3 Years of Experience) | MSc Data Science, University of Trier

- **Email:** hariram.subramanian19@gmail.com
- **GitHub:** https://github.com/Hariram47
- **LinkedIn:** https://www.linkedin.com/in/hariram-subramanian-aa1699452/

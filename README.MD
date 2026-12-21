# Motor Vehicle Administration System

An ASP.NET Core Web API project for learning and implementing authentication, authorization, and secure administrative operations in a government Motor Vehicle Administration system.

## Technologies

- ASP.NET Core 10
- C#
- Entity Framework Core
- ASP.NET Core Identity
- PostgreSQL
- JWT (JSON Web Tokens)
- Postman

## Features

### Authentication
- User registration
- User login
- Secure password hashing through ASP.NET Core Identity
- JWT access token generation
- Token validation

### Authorization
- Role-based authorization
- Policy-based authorization
- Resource-based authorization
- Department-level access control
- Protected API endpoints

### Vehicle Management
- Register vehicles
- View vehicles
- Update vehicle information
- Delete vehicles
- Department-based vehicle filtering

### Audit Logging
- Record vehicle creation
- Record vehicle updates
- Track the user performing an action
- View audit history

## User Roles

| Role | Description |
|---|---|
| SuperAdministrator | Full system access |
| DepartmentAdministrator | Manages records within their department |
| MonitoringOfficer | Accesses authorized monitoring operations |
| Driver | Accesses permitted driver services |

## Project Structure

```text
MotorVehicleAdministration/
│
├── Authorization/
│   ├── SameDepartmentRequirement.cs
│   └── SameDepartmentHandler.cs
│
├── Controllers/
|   ├── AuditLogsController.cs
│   ├── AuthController.cs
│   └── VehiclesController.cs
│
├── Data/
│   ├── ApplicationDbContext.cs
│   └── RoleSeeder.cs
│
├── DTOs/
│   ├── RegisterDto.cs
│   ├── LoginDto.cs
│   ├── CreateVehicleDto.cs
│   └── UpdateVehicleDto.cs
│
├── Models/
│   ├── ApplicationUser.cs
│   ├── Vehicle.cs
│   └── AuditLog.cs
│
├── Migrations/
│
├── Program.cs
├── appsettings.json
└── README.md
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- PostgreSQL
- Visual Studio or Visual Studio Code
- Postman

### 1. Clone the repository

```bash
git clone YOUR_REPOSITORY_URL
cd MotorVehicleAdministration
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Configure the database

Configure your PostgreSQL connection string in your development configuration.

### 4. Configure JWT secrets

Initialize User Secrets:

```bash
dotnet user-secrets init
```

Add your JWT signing key:

```bash
dotnet user-secrets set "Jwt:Key" "YOUR_DEVELOPMENT_SIGNING_KEY"
```

Configure the JWT issuer, audience, and expiry settings in your application configuration.

### 5. Apply database migrations

```bash
dotnet ef database update
```

### 6. Run the application

```bash
dotnet run
```

The API will be available at the local address displayed in your terminal.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a user |
| POST | `/api/auth/login` | Authenticate a user |
| GET | `/api/vehicles` | Retrieve authorized vehicles |
| GET | `/api/vehicles/{id}` | Retrieve a vehicle |
| POST | `/api/vehicles` | Register a vehicle |
| PUT | `/api/vehicles/{id}` | Update a vehicle |
| DELETE | `/api/vehicles/{id}` | Delete a vehicle |
| GET | `/api/vehicles/audit-logs` | Retrieve audit history |

## Testing

Use Postman to test the API.

For protected endpoints:

1. Log in using `/api/auth/login`.
2. Copy the returned JWT access token.
3. Open the Authorization tab in Postman.
4. Select Bearer Token.
5. Paste your access token.
6. Send the request.

## HTTP Response Codes

| Status | Meaning |
|---|---|
| 200 | OK |
| 201 | Created |
| 204 | No Content |
| 400 | Bad Request |
| 401 | Unauthorized |
| 403 | Forbidden |
| 404 | Not Found |
| 409 | Conflict |

## Security Notes

- Passwords are managed and hashed by ASP.NET Core Identity.
- JWT signing keys must remain secret.
- Role assignment must be restricted to authorized administrators.
- Department access must be validated on the server.
- Audit records should be protected against unauthorized modification.
- Production deployments must use HTTPS and secure secret management.

## Project Status

**Learning and development project.**

Features are being implemented incrementally. Some functionality may still require further development, testing, and security hardening before production use.

## License

To be determined.
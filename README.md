# Minimal API

## Project overview

The main goal of this project is to apply the fundamentals of back-end
development with .NET. It is a hands-on project for practicing .NET
architecture, C# programming basics, API development, middleware, serialization,
and OpenAPI integration.

## Folder structure

```text
MinimalApi/
├── Endpoints/
├── Middleware/
├── Models/
├── Services/
├── Program.cs
├── MinimalApi.http
└── MinimalApi.csproj
```

- **Endpoints** groups the HTTP routes by feature. `UserEndpoints` contains user
  CRUD operations, while `AuthEndpoints` exposes the development token endpoint.
- **Middleware** contains request-pipeline components and shared HTTP behavior,
  including audit logging, exception handling, request validation, and the
  standard error response.
- **Models** defines the user data and request/response types used by the API,
  including login and token payloads.
- **Services** holds the application logic behind the endpoints. Interfaces
  define the service contracts; implementations handle user storage and
  development mock authentication.
- **Program.cs** configures dependency injection, JWT authentication, OpenAPI,
  and middleware order, then maps the API endpoints.
- **MinimalApi.http** contains example HTTP requests for manually exercising
  authentication and user operations.

## Run the project

From the project directory, run:

```powershell
dotnet run
```

With the default HTTP launch profile, the API is available at
`http://localhost:5091`. In Development, open
[`http://localhost:5091/scalar`](http://localhost:5091/scalar) to explore and
call the API using the Scalar interface.

## User storage

The application stores users in an in-memory dictionary keyed by user ID. User
data is temporary: all changes are lost when the application restarts.

## Local mock authentication

The Development profile reads the mock login and JWT settings from
[`appsettings.Development.json`](./appsettings.Development.json). To change the
mock credentials, edit the values under `Authentication:MockUser` in that file:

```json
"MockUser": {
  "Email": "mock.user@example.com",
  "Password": "MockPassword123!"
}
```

The mock login reads these two values directly from this file, so environment
variables or .NET User Secrets do not replace the documented test credentials.

These are local testing values only. Do not use them or the development signing
key in production.

## Test the API

Run the API using the Development profile:

```powershell
dotnet run
```

The sample HTTP requests in [`MinimalApi.http`](./MinimalApi.http) use these
credentials to request a token from `POST http://localhost:5091/auth/token`.
The subsequent user CRUD requests reuse that token.

JWT settings follow the normal .NET configuration providers. For ordinary local
testing, the included values in `appsettings.Development.json` are sufficient.

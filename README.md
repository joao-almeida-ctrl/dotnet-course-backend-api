# Minimal API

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

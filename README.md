# SmartDocREST

REST API service for **SmartDoc**, built with ASP.NET Core 3.1.

> **Status:** early scaffold. The project currently contains the default ASP.NET Core Web API template, with a single sample `WeatherForecast` endpoint. No SmartDoc-specific endpoints exist yet.

## Tech stack

- .NET Core 3.1 (`netcoreapp3.1`), ASP.NET Core Web API (controllers)
- Docker (Linux container) with Visual Studio container tooling support

> **Note:** .NET Core 3.1 reached end of support in December 2022. Consider upgrading to a current LTS release of .NET.

## Project structure

```
SmartDocREST/
├── SmartDocREST.sln                  # Visual Studio solution
├── .dockerignore
└── SmartDoc/                         # Web API project
    ├── Controllers/
    │   └── WeatherForecastController.cs   # Sample controller (GET /weatherforecast)
    ├── Properties/
    │   └── launchSettings.json       # Launch profiles: IIS Express, SmartDoc (Kestrel), Docker
    ├── Dockerfile                    # Multi-stage build (SDK 3.1 -> ASP.NET runtime 3.1)
    ├── Program.cs                    # Host builder / entry point
    ├── Startup.cs                    # Service registration and HTTP pipeline
    ├── WeatherForecast.cs            # Sample model
    ├── SmartDoc.csproj
    ├── appsettings.json
    └── appsettings.Development.json
```

## Prerequisites

- [.NET Core 3.1 SDK](https://dotnet.microsoft.com/download/dotnet/3.1)
- Optional: Visual Studio 2019 or later (with the ASP.NET and web development workload)
- Optional: [Docker](https://www.docker.com/) for running in a container

## Getting started

### Run with the .NET CLI

From the repository root:

```bash
dotnet restore
dotnet run --project SmartDoc
```

With the `SmartDoc` launch profile the API listens on:

- `https://localhost:5001`
- `http://localhost:5000` (redirects to HTTPS)

Try it:

```bash
curl -k https://localhost:5001/weatherforecast
```

If the browser or `curl` complains about the certificate, trust the ASP.NET Core development certificate:

```bash
dotnet dev-certs https --trust
```

### Run from Visual Studio

Open `SmartDocREST.sln` and choose a launch profile:

| Profile       | URL                                                     |
|---------------|---------------------------------------------------------|
| `SmartDoc`    | `https://localhost:5001`, `http://localhost:5000`       |
| `IIS Express` | `https://localhost:44379`, `http://localhost:49673`     |
| `Docker`      | Ports assigned by Docker (`publishAllPorts`)            |

Each profile opens the browser at `/weatherforecast`.

### Run with Docker

The Dockerfile expects the **repository root** as the build context:

```bash
docker build -f SmartDoc/Dockerfile -t smartdoc .
docker run --rm -p 8080:80 smartdoc
```

Then open `http://localhost:8080/weatherforecast`.

The container exposes ports 80 and 443. HTTPS inside the container needs a certificate to be configured; the command above uses plain HTTP only.

## API

| Method | Route             | Description                                  |
|--------|-------------------|----------------------------------------------|
| GET    | `/weatherforecast` | Returns five random sample forecasts (template endpoint) |

Example response:

```json
[
  {
    "date": "2026-12-14T10:00:00+01:00",
    "temperatureC": 21,
    "temperatureF": 69,
    "summary": "Mild"
  }
]
```

## Configuration

Settings are read from `appsettings.json`, `appsettings.{Environment}.json`, environment variables, and command-line arguments (standard `Host.CreateDefaultBuilder` behavior).

- `ASPNETCORE_ENVIRONMENT` selects the environment (`Development` in all local launch profiles).
- [User secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) are enabled for local development (`UserSecretsId` is set in `SmartDoc.csproj`). Use them for sensitive values instead of committing them to `appsettings.json`:

  ```bash
  dotnet user-secrets set "SomeKey" "some-value" --project SmartDoc
  ```

## Next steps

- Replace the `WeatherForecast` sample controller and model with SmartDoc endpoints.
- Upgrade to a supported .NET version.
- Add tests, API documentation (e.g. Swagger/OpenAPI), and a license.

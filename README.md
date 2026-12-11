# Healthcare System

A clinic management application built incrementally with C# and ASP.NET Core.
The first increment provides a runnable .NET 10 API and a liveness endpoint.
Patient management, scheduling, staff access, and the Blazor interface are planned.

## Run locally

Install the .NET 10 SDK, then run from the repository root:

```powershell
dotnet build Healthcare.slnx --configuration Release
dotnet run --project src/Healthcare.Api --launch-profile http
```

Open http://localhost:5080 for the API information response.
GET http://localhost:5080/health returns HTTP 200 with `Healthy` while the
application is running. This is a liveness check, not a database readiness check.

If the SDK was installed locally during setup, use `.tools/dotnet/dotnet.exe`
instead of `dotnet`.

## Verify

With the application running, execute:

```powershell
pwsh -File scripts/smoke-test.ps1
```

The smoke check verifies the API metadata, health response, and an unknown route.

## Project scope

This is a learning and portfolio project. Use synthetic data only. No patient
storage or authentication exists in the foundation increment. Local development
binds to localhost; deployment, HTTPS, and access controls are later increments.

See [the delivery roadmap](docs/ROADMAP.md) for the 24 planned pull requests.

## Contribution attribution

Each pull request should deliver a useful, independently reviewable change and
pass its relevant checks. Attribute AI assistance accurately in commit messages
and pull requests. Do not credit an unrelated account or tool.

Pair Extraordinaire eligibility for Codex attribution is unverified. A merged
pull request does not guarantee an achievement update.

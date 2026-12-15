# Restful-Booker Platform API tests (C# / NUnit)

Practice project from `API-practice-from-open-sites.md`, section A. Typed `HttpClient` tests against the public
practice site `https://automationintesting.online` (rooms, bookings, auth). Status: **scaffold plus first slice**.
See [docs/progress-report.md](docs/progress-report.md).

## Run
```powershell
dotnet test                       # public and read-only tests; admin tests are skipped with a message
$env:RBP_ADMINUSERNAME = "<published admin user>"   # taken from the site's own notice; never commit
$env:RBP_ADMINPASSWORD = "<published admin password>"
dotnet test                       # adds login and write tests
dotnet test --filter "Category=Rooms"
```
Alternative to environment variables: copy `appsettings.Local.example.json` to `appsettings.Local.json` (gitignored)
and fill in the credentials. Order of precedence, last wins: `appsettings.json`, `appsettings.Local.json`, `RBP_` environment variables.

Build treats warnings as errors; nullable and analyzers are on. Target: .NET 10 (SDK 10 installed locally).

## Layout
`Config/` layered settings · `Clients/` typed clients returning `HttpResponseMessage` · `Models/` contract records ·
`Builders/` valid-by-default data · `Tests/` fixtures, `ApiTestBase` handles setup and cleanup.

## Rules this suite follows
Own data in, own data out (unique names, teardown deletes) · assert status, content type and side effects, not just 200 ·
no sleeps · no secrets in the repo · shared public site, so never assert on global counts or ordering.

## AI use
Scaffolded with Claude Code. Behaviours listed as "observed" in the progress report were checked by running requests on
2026-12-15; everything else is marked as assumption.

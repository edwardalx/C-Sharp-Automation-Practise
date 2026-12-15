# Slice 1 Study Notes

## What this slice adds

- An `TodoApi.Tests` xUnit project.
- Three integration tests that run the real ASP.NET Core app in memory.
- An isolated in-process app host for each test factory.
- A public `Program` entry point and public `TodoDb` context for test hosting.

## Tests

1. `CreateTodo_ThenGetTodo_PersistsTheNewTodo`
   - POSTs a todo.
   - Checks `201 Created`, location, and response data.
   - GETs the created ID and verifies the saved state.

2. `GetCompleteTodos_ReturnsOnlyCompletedTodos`
   - Creates one complete and one open todo.
   - Checks that the complete-item endpoint returns only the complete one.

3. `UpdateTodo_ThenDeleteTodo_ChangesAndRemovesSavedState`
   - Creates a todo.
   - PUTs updated values.
   - GETs it and confirms the changes.
   - DELETEs it and confirms the later GET returns `404 Not Found`.

## Key concepts

- **Unit test:** A small test of one class or method without the full HTTP pipeline.
- **Integration test:** A test of the app as a real HTTP server and dependency graph.
- **WebApplicationFactory:** Starts the ASP.NET Core app in process and gives it a test HTTP client.
- **Test isolation:** Each test factory starts an independent app host/provider, so test requests do not share saved state between factory instances.
- **Arrange/Act/Assert:** Set up inputs and services, call the API, then assert observable outcomes.
- **Status codes:** `201` means created, `204` means success with no body, `404` means no matching resource, and `200` means success.
- **Side-effect assertion:** Verifying the API state after create, update, and delete is more valuable than only checking the first response.

## Run it

From the `TodoApi` folder:

```powershell
dotnet restore
dotnet build .\TodoApi.sln
dotnet test .\TodoApi.sln
```

## How to explain the trade-offs

- In-memory databases avoid a real database, credentials, and slow external setup.
- `WebApplicationFactory` checks real routing and serialization, but it does not prove behavior against SQL Server or another production provider.
- The tests are independent but share the app code and framework; failures can indicate routing, binding, serialization, or EF state issues.
- The current suite intentionally covers successful CRUD paths and a meaningful filter. It does not yet cover validation, malformed JSON, concurrent updates, or real database persistence.

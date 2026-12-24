# 03 - Library API

ASP.NET Core Web API that returns fictional books from an in-memory repository with simulated I/O.

## Requirements

| Request | Expected response |
| --- | --- |
| `GET /api/books/1` | 200, `id` 1 and `name` The Hobbit |
| `GET /api/books/2` | 200, `id` 2 and `name` Dune |
| `GET /api/books/99` | 404 |
| `GET /api/books/0` | 400 |
| `GET /api/books/-1` | 400 |

- Return only `id` and `name`.
- Separate the controller, application logic, and data access using dependency injection.
- Support request cancellation, without blocking on `.Result` or `.Wait()`.
- Test the success, not found, and invalid ID cases.

## Run

From the repository root:

```powershell
dotnet run --project aspnet-core/03-library-api/LibraryApi.csproj
```

## Design decisions

_To be completed._

## Test results

_To be completed._

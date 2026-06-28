# Ashley.Results

[![NuGet](https://img.shields.io/nuget/v/Ashley.Results.svg)](https://www.nuget.org/packages/Ashley.Results)
[![CI](https://github.com/Richard-Ashley/Ashley.Results/actions/workflows/ci.yml/badge.svg)](https://github.com/Richard-Ashley/Ashley.Results/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)

A small, focused Result pattern library for .NET — async-first, with a strongly-typed `Error` record and HTTP-friendly error categories. Replaces exception-based control flow for expected failures.

```bash
dotnet add package Ashley.Results
```

## Why another Result library?

This one is intentionally small (five source files), async-first (every operator has async variants), and uses a strongly-typed `Error` record with a category enum for clean HTTP status mapping. If you need a feature-rich library with paged results and FluentValidation integration, look at [Ardalis.Result](https://github.com/ardalis/Result) or [FluentResults](https://github.com/altmann/FluentResults) — both excellent and more mature.

## Quick start

### Returning a Result

Use implicit conversions to keep call sites clean:

```csharp
using Ashley.Results;

public Result<Member> GetMember(int id)
{
    var member = _db.Members.Find(id);

    if (member is null)
        return Error.NotFound("MEMBER_NOT_FOUND", $"Member {id} does not exist.");

    return member; // implicit conversion to Result<Member>.Success
}
```

### Consuming a Result

```csharp
var result = GetMember(42);

if (result.IsSuccess)
    Console.WriteLine(result.Value.FullName);
else
    Console.WriteLine($"[{result.Error.Type}] {result.Error.Message}");
```

### Chaining operations

This is where the library shines. Each step runs only if the previous succeeded — the first failure short-circuits the chain.

```csharp
public async Task<Result<Booking>> CreateBookingAsync(int memberId, int venueId, int slotId)
{
    return await GetMemberAsync(memberId)
        .BindAsync(member  => GetVenueAsync(venueId)
            .BindAsync(venue => GetSlotAsync(slotId)
                .BindAsync(slot => CheckAvailabilityAsync(venue, slot))
                .BindAsync(slot => SaveBookingAsync(member, venue, slot))))
        .ThenAsync(booking => _logger.LogInformation("Booking {Id} created", booking.Id));
}
```

If `GetMemberAsync` fails with a `MEMBER_NOT_FOUND` error, none of the subsequent steps run — the same error flows all the way to the caller.

### Mapping errors to HTTP responses

The `Error.Type` enum maps cleanly to HTTP status codes. Combine with `Match` to keep controllers thin:

```csharp
[HttpPost]
public async Task<IActionResult> Create(CreateBookingRequest request)
{
    var result = await _service.CreateBookingAsync(request.MemberId, request.VenueId, request.SlotId);

    return result.Match<Booking, IActionResult>(
        onSuccess: booking => CreatedAtAction(nameof(Get), new { id = booking.Id }, booking),
        onFailure: error   => Problem(
            title:      error.Code,
            detail:     error.Message,
            statusCode: error.Type switch
            {
                ErrorType.Validation   => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden    => StatusCodes.Status403Forbidden,
                ErrorType.NotFound     => StatusCodes.Status404NotFound,
                ErrorType.Conflict     => StatusCodes.Status409Conflict,
                ErrorType.Unavailable  => StatusCodes.Status503ServiceUnavailable,
                _                      => StatusCodes.Status500InternalServerError,
            }));
}
```

## API reference

### Types

| Type | Purpose |
|---|---|
| `Result` | Outcome of an operation that has no return value (succeed or fail). |
| `Result<T>` | Outcome that carries a value of `T` on success. |
| `Error` | A failure: `Code` (machine), `Message` (human), `Type` (category). |
| `ErrorType` | Enum: `Failure`, `Validation`, `NotFound`, `Conflict`, `Unauthorized`, `Forbidden`, `Unavailable`. |

### Creating errors

```csharp
Error.NotFound("MEMBER_NOT_FOUND", "Member 42 not found.")
Error.Validation("INVALID_EMAIL", "Email format is invalid.")
Error.Conflict("SLOT_TAKEN", "This slot is already booked.")
Error.Unauthorized("LOGIN_REQUIRED", "You must be signed in.")
Error.Forbidden("ADMIN_ONLY", "Admin role required.")
Error.Unavailable("SERVICE_DOWN", "Temporarily unavailable.")
Error.Failure("UNKNOWN", "Something went wrong.")
```

### Operators

Each operator has sync and async overloads — mix freely in a single chain.

| Operator | If success... | If failure... | Returns |
|---|---|---|---|
| `Map(v => u)` | transforms the value | passes error through | `Result<U>` |
| `Bind(v => Result<U>)` | runs another Result-returning step | passes error through | `Result<U>` |
| `Match(success, failure)` | runs success branch | runs failure branch | `TOut` (chosen type) |
| `Then(action)` | runs side effect (logging, audit) | skips | `Result<T>` (unchanged) |
| `ThenError(action)` | skips | runs side effect on the error | `Result<T>` (unchanged) |

Async variants: `MapAsync`, `BindAsync`, `MatchAsync`, `ThenAsync`. Each accepts any combination of sync/async source and sync/async continuation.

## Design choices

- **Strongly-typed `Error`, not string.** Errors carry a stable `Code` for matching, a human `Message`, and a `Type` enum so callers can map to HTTP without parsing strings.
- **Async-first.** Every operator has async variants that accept both `Task<Result<T>>` and `Result<T>` continuations, so chains naturally span sync and async code.
- **Implicit conversions.** `return member;` and `return Error.NotFound(...);` both work — the compiler handles the wrapping.
- **`Result<T>` is a `readonly struct`.** No heap allocation per call. Operators are extension methods, not instance methods, to keep the struct surface small and tree-shakeable.
- **Small surface area.** Five source files. The whole library is readable in a single sitting.

## Requirements

- .NET 8.0 or later, or any framework supporting .NET Standard 2.1

## License

MIT

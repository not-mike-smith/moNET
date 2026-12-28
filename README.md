# moNET

Monad pattern for .NET.

`Outcome` is a return type for operations that can fail, without relying on exceptions or `null`. Each failure has a category, so callers can handle different failures differently.

## Install

```sh
dotnet add package moNet.Outcome
```

The namespace is `MoNet`.

## What's here

| Type | Kind | Role |
| --- | --- | --- |
| `Outcome<TValue>` | abstract record | Result of fallible operation.  Base class for `Succeeded<TValue>` and `Failed<TValue>`. |
| `Succeeded<TValue>` | sealed record | Subclass of `Outcome` that has a `Value`. |
| `Failed<TValue>` | sealed record | Subclass of `Outcome` that has a `Failure`. |
| `Failure` | record | A `FailureCategory` and a descriptive message. Does not include type param from `Failed` or `Outcome`. |
| `FailureCategory` | enum | Category of failure.  Distinct from (though analogous to) HTTP response code |
| `Failure<TDetail>` | sealed record | A failure with structured findings attached. |

## Start here

```csharp
using MoNet;

// Both conversions are implicit, so returning either reads like returning the value.
static Outcome<int> Parse(string text) =>
    int.TryParse(text, out var n) ? n : new Failure(FailureCategory.Invalid, $"'{text}' is not a number");

static Outcome<int> Halve(int n) =>
    n % 2 == 0 ? n / 2 : new Failure(FailureCategory.Unprocessable, $"{n} is odd");

static string HalfPlusOne(string message) =>
    Parse(message)
        .Then(Halve)                // chains an operation that can itself fail
        .Map(halved => halved + 1)  // transforms a value; a failure passes through
        .Match(v => $"got {v}", f => $"failed: {f}");

HalfPlusOne("8"); // -> "got 5"
HalfPlusOne("9"); // -> "failed: Unprocessable: 9 is odd"
HalfPlusOne("Z"); // -> "failed: Invalid: 'Z' is not a number"
```

## Giving up early, without writing in a functional style

```csharp
var attempt = _dependency.DoSomething(parameters);

// exit early with a dependency's failure; the implicit conversion retypes it
if (attempt.TryGetFailure(out var earlyFailure))
    return earlyFailure;

// early exit or retrieve and use the value — no cast on either path
if (! attempt.TryGetValue(out var value, out var failure))
    return failure;
Use(value);

// Use a specified fallback value on failure
return attempt.ValueOr(DEFAULT_VALUE);
```

## Attaching detail to a failure

```csharp
Outcome<int> result = new Failure<string[]>(
    FailureCategory.Invalid, "2 problems", ["name is missing", "age is negative"]);

// test for the detailed type to read the detail
if (result.TryGetFailure(out var failure) && failure is Failure<string[]> detailed)
    Console.WriteLine(string.Join(", ", detailed.Detail)); // -> name is missing, age is negative
```

## Guarantees

- **A failure never produces a value and never throws.** The value lives on `Succeeded<TValue>` and the
  failure on `Failed<TValue>`, so a caller holding `Outcome<TValue>` cannot read either without first
  establishing which case it has.
- **`Then` short-circuits.** The first failure skips every later step, and nothing in between tests for one.
- **A failure propagates without being rebuilt.** `Failure` has no type parameter, so relaying one upward through a caller of a different value type uses the same instance.
- **Cases compare by value** not by object address since they are records.
- **No `FailureCategory` is zero**, so one deserialized without a category is detectably absent.

## Potential Surprises

- **The class hierarchy is closed by convention, not by the compiler.** Only `Succeeded` and `Failed` are meant to inherit from `Outcome`, but the compiler doesn't fully enforce it.
- **Failure Detail is a subtype, not a second type parameter.** `Failure<TDetail>` carries structured findings (e.g. the
  list of problems behind a failed validation) and everything that takes a `Failure` takes one of these, so a
  caller that only relays or reports a failure needs to know nothing about them.
- **`Map` on a transform returning null** gives a `Succeeded` wrapping null rather than a failure. `Outcome`
  says whether an operation worked, not whether its answer was non-null.

## Is it a monad?

`Outcome<TValue>` with the implicit conversion from a value as *return* and `Then` as *bind* satisfies the
monad laws: wrapping a value and then binding is the same as applying the function, binding with the wrapping
conversion changes nothing, and chained `Then`s associate. `Map` is the functor's map. There is no LINQ query
syntax (`Select` / `SelectMany`); `Then` and `Map` are the same operations under their own names.

## Building

Targets .NET 10.

```sh
dotnet build moNET.slnx
dotnet test moNET.slnx
```

## License

MIT — see [License](https://raw.githubusercontent.com/not-mike-smith/moNET/refs/heads/main/LICENSE).

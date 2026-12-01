# Collatz Sequence

A Windows application that investigates the [Collatz sequence](https://en.wikipedia.org/wiki/Collatz_conjecture)
for a starting number of arbitrary length, without using `BigInteger` or similar library types.

## What it calculates

Starting with a natural number `n`, an even value is halved and an odd value becomes `3k + 1`,
until the sequence reaches 1. The application reports:

| Output | Meaning |
|---|---|
| Number of 3k+1 operations | Odd members of the sequence, excluding the final 1 |
| Number of 2k operations | Even members of the sequence |
| Maximum member | Largest value in the sequence, including `n` |

Example for `n = 7` (7, 22, 11, 34, 17, 52, 26, 13, 40, 20, 10, 5, 16, 8, 4, 2, 1):

```
Number of 3k+1 operations: 5
Number of 2k operations:   11
Maximum member:            52
```

## Usage

1. Enter a positive whole number.
2. Click **Calculate** or press Enter.
3. Click **Clear**, or overwrite the input, to calculate another number.

Spaces and line breaks around the number are ignored, as are leading zeros.
Empty input, zero and any other characters (including signs, separators and
line breaks inside the number) are rejected with a message.

## Build and run

Requires Windows and the .NET 10 SDK (or Visual Studio 2026).
Open `CollatzSequence.slnx` in Visual Studio, or use the command line from the solution folder:

```powershell
dotnet build CollatzSequence.slnx
dotnet run --project CollatzSequence.UI
```

## Project structure

| Project | Contents |
|---|---|
| `CollatzSequence.Core` | Calculation logic |
| `CollatzSequence.UI` | Windows Forms dialog |

## Reusing the calculation logic

Reference `CollatzSequence.Core` from any .NET 10 application:

```csharp
using CollatzSequence.Core;

CollatzResult result = CollatzCalculator.Calculate("7");

Console.WriteLine(result.Operations3k1);   // 5
Console.WriteLine(result.Operations2k);    // 11
Console.WriteLine(result.MaximumMember);   // 52
```

`Calculate` throws `ArgumentException` for invalid input. It is synchronous, so a UI should
run it on a background thread, for example with `Task.Run`.

## Limitations

- A running calculation cannot be cancelled.
- If a number never reached 1 (disproving the conjecture), the calculation would not finish.

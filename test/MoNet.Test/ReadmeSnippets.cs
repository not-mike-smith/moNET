using MoNet;
using FluentAssertions;
using Xunit;

/* The code examples in README.md, compiled and run. These are copies, so change both together. */
namespace MoNet.Test;

public class ReadmeSnippets
{
    [Fact]
    public void StartHere()
    {
        static Outcome<int> Parse(string text) =>
            int.TryParse(text, out var n) ? n : new Failure(FailureCategory.Invalid, $"'{text}' is not a number");

        static Outcome<int> Halve(int n) =>
            n % 2 == 0 ? n / 2 : new Failure(FailureCategory.Unprocessable, $"{n} is odd");

        static string HalfPlusOne(string message) =>
            Parse(message)
                .Then(Halve)
                .Map(halved => halved + 1)
                .Match(v => $"got {v}", f => $"failed: {f}");

        HalfPlusOne("8").Should().Be("got 5");
        HalfPlusOne("9").Should().Be("failed: Unprocessable: 9 is odd");
        HalfPlusOne("Z").Should().Be("failed: Invalid: 'Z' is not a number");
    }

    /* The README shows three alternatives in one block. Each is its own function here, so each one runs. */
    [Fact]
    public void GivingUpEarly()
    {
        static Outcome<string> RelayFailure(Outcome<int> attempt)
        {
            if (attempt.TryGetFailure(out var earlyFailure))
                return earlyFailure;

            return "succeeded";
        }

        static Outcome<string> UseValue(Outcome<int> attempt)
        {
            if (!attempt.TryGetValue(out var value, out var failure))
                return failure;

            return $"used {value}";
        }

        static int UseFallback(Outcome<int> attempt) => attempt.ValueOr(-1);

        Outcome<int> success = 7;
        Outcome<int> failed = new Failure(FailureCategory.NotFound, "nope");
        Outcome<string> relayed = new Failure(FailureCategory.NotFound, "nope");

        RelayFailure(success).Should().Be((Outcome<string>)"succeeded");
        RelayFailure(failed).Should().Be(relayed);
        UseValue(success).Should().Be((Outcome<string>)"used 7");
        UseValue(failed).Should().Be(relayed);
        UseFallback(success).Should().Be(7);
        UseFallback(failed).Should().Be(-1);
    }

    [Fact]
    public void AttachingDetail()
    {
        Outcome<int> result = new Failure<string[]>(
            FailureCategory.Invalid, "2 problems", ["name is missing", "age is negative"]);

        string? printed = null;
        if (result.TryGetFailure(out var failure) && failure is Failure<string[]> detailed)
            printed = string.Join(", ", detailed.Detail);

        printed.Should().Be("name is missing, age is negative");
    }
}

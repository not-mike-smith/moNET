using System.Diagnostics.CodeAnalysis;

namespace MoNet;

/// <summary>The result of a fallible operation: either a value or a <see cref="Failure"/>.</summary>
/// <remarks>
/// Return a value or a failure directly. Both convert implicitly.
/// <br/><br/>
/// Get the value with <see cref="Match{TOut}"/>, <see cref="TryGetValue"/> or <see cref="ValueOr"/>.
/// </remarks>
/// <typeparam name="TValue">The type of the value on success.</typeparam>
public abstract record Outcome<TValue>
{
    // Private protected: only Succeeded and Failed are meant to inherit from Outcome.
    private protected Outcome() { }

    /// <summary>True if this holds a <see cref="Failure"/>, false if it holds a value.</summary>
    public abstract bool DidFail { get; }

    /// <summary>Calls the matching function and returns its result.</summary>
    /// <typeparam name="TOut">The return type of both functions.</typeparam>
    /// <param name="ifSucceeded">Receives the value.</param>
    /// <param name="ifFailed">Receives the failure.</param>
    public abstract TOut Match<TOut>(Func<TValue, TOut> ifSucceeded, Func<Failure, TOut> ifFailed);

    /// <summary>Calls the matching action. Returns nothing.</summary>
    /// <param name="ifSucceeded">Receives the value.</param>
    /// <param name="ifFailed">Receives the failure.</param>
    public void Switch(Action<TValue> ifSucceeded, Action<Failure> ifFailed) =>
        Match<object?>(
            value => { ifSucceeded(value); return null; },
            failure => { ifFailed(failure); return null; });

    /// <summary>Transforms the value. A failure passes through unchanged.</summary>
    /// <typeparam name="TOut">The type of the transformed value.</typeparam>
    /// <param name="transform">Receives the value. Not called on a failure.</param>
    /// <remarks>For a fallible transform, use <see cref="Then{TOut}"/>.</remarks>
    public Outcome<TOut> Map<TOut>(Func<TValue, TOut> transform) =>
        Match(value => (Outcome<TOut>)transform(value)!, failure => failure.AsType<TOut>());

    /// <summary>Chains another fallible operation. An existing failure passes through unchanged.</summary>
    /// <typeparam name="TOut">The type of the next operation's value.</typeparam>
    /// <param name="next">Receives the value. Not called on a failure.</param>
    /// <remarks>For an infallible operation, use <see cref="Map{TOut}"/>.</remarks>
    public Outcome<TOut> Then<TOut>(Func<TValue, Outcome<TOut>> next) =>
        Match(next, failure => failure.AsType<TOut>());

    /// <summary>Returns the value, or <paramref name="fallback"/> on a failure.</summary>
    /// <param name="fallback">Returned on a failure.</param>
    public TValue ValueOr(TValue fallback) => Match(value => value, _ => fallback);

    /// <summary>Gets the failure, if any.</summary>
    /// <param name="failure">The failure, or null on success.</param>
    /// <returns>True if this failed.</returns>
    public bool TryGetFailure([NotNullWhen(true)] out Failure? failure)
    {
        failure = Match<Failure?>(_ => null, f => f);
        return failure is not null;
    }

    /// <summary>Gets the value on success, or the failure otherwise.</summary>
    /// <param name="value">The value, or <c>default</c> on a failure.</param>
    /// <param name="failure">The failure, or null on success.</param>
    /// <returns>True if this succeeded.</returns>
    public bool TryGetValue([NotNullWhen(true)] out TValue? value, [NotNullWhen(false)] out Failure? failure)
    {
        var (heldValue, heldFailure) = Match<(TValue?, Failure?)>(v => (v, null), f => (default, f));
        value = heldValue;
        failure = heldFailure;
        return failure is null;
    }

    /// <summary>Allows implicit cast from a value to a succeeded <see cref="Outcome{TValue}"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator Outcome<TValue>(TValue value) => new Succeeded<TValue>(value);

    /// <summary>Allows implicit cast from a failure to a failed <see cref="Outcome{TValue}"/>.</summary>
    /// <param name="failure">The failure.</param>
    public static implicit operator Outcome<TValue>(Failure failure) => new Failed<TValue>(failure);
}

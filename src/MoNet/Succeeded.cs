namespace MoNet;

/// <summary>A successful <see cref="Outcome{TValue}"/>. Holds the value.</summary>
/// <param name="Value">The value.</param>
/// <typeparam name="TValue">The type of the value.</typeparam>
public sealed record Succeeded<TValue>(TValue Value) : Outcome<TValue>
{
    public override bool DidFail => false;

    /// <inheritdoc/>
    public override TOut Match<TOut>(Func<TValue, TOut> ifSucceeded, Func<Failure, TOut> ifFailed) =>
        ifSucceeded(Value);

    public override string ToString() => $"Succeeded: {Value}";
}

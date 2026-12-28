namespace MoNet;

/// <summary>A failed <see cref="Outcome{TValue}"/>. Holds the <see cref="MoNet.Failure"/>.</summary>
/// <param name="Failure">The failure.</param>
/// <typeparam name="TValue">The type of the value on success.</typeparam>
public sealed record Failed<TValue>(Failure Failure) : Outcome<TValue>
{
    public override bool DidFail => true;

    /// <inheritdoc/>
    public override TOut Match<TOut>(Func<TValue, TOut> ifSucceeded, Func<Failure, TOut> ifFailed) =>
        ifFailed(Failure);

    public override string ToString() => $"Failed: {Failure}";
}

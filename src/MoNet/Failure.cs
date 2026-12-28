namespace MoNet;

/// <summary>A category and a message for a failed operation.</summary>
/// <remarks>To attach structured detail, use <see cref="Failure{TDetail}"/>.</remarks>
/// <param name="Category">The category of failure, for code to branch on.</param>
/// <param name="Message">A description of the failure, for people to read.</param>
public record Failure(FailureCategory Category, string Message)
{
    /// <summary>Converts this to a failed <see cref="Outcome{TValue}"/>.</summary>
    /// <typeparam name="TValue">The type of the value on success.</typeparam>
    /// <remarks>Useful in ternaries and lambdas without a declared type.</remarks>
    public Outcome<TValue> AsType<TValue>() => new Failed<TValue>(this);

    public override string ToString() => $"{Category}: {Message}";
}

/// <summary>A <see cref="Failure"/> with structured detail attached.</summary>
/// <remarks>To read the detail from a <see cref="Failure"/>, test for this type.</remarks>
/// <param name="Category">The category of failure, for code to branch on.</param>
/// <param name="Message">A description of the failure, for people to read.</param>
/// <param name="Detail">The structured detail.</param>
/// <typeparam name="TDetail">The type of the detail.</typeparam>
public sealed record Failure<TDetail>(FailureCategory Category, string Message, TDetail Detail)
    : Failure(Category, Message)
{
    public override string ToString() => $"{Category}: {Message} ({Detail})";
}

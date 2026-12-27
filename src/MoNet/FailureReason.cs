namespace MoNet;

/// <summary>The category of a <see cref="Failure"/>.</summary>
public enum FailureReason
{
    /// <summary>The requested item does not exist.</summary>
    NotFound = 1,

    /// <summary>The request is malformed or incomplete.</summary>
    Invalid,

    /// <summary>The request is well formed, but its subject does not support it.</summary>
    Unprocessable,

    /// <summary>The request conflicts with the subject's current state.</summary>
    Conflict,

    /// <summary>The operation is not implemented for this subject.</summary>
    Unsupported,

    /// <summary>The caller is not expected to be able to correct this failure.</summary>
    Unexpected,
}

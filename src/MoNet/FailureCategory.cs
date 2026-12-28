namespace MoNet;

/// <summary>The category of a <see cref="Failure"/>.</summary>
public enum FailureCategory
{
    /// <summary>The requested item does not exist.</summary>
    /// <remarks>HTTP: 404 Not Found.</remarks>
    NotFound = 1,

    /// <summary>The request is malformed or incomplete.</summary>
    /// <remarks>HTTP: 400 Bad Request.</remarks>
    Invalid = 2,

    /// <summary>The request is well formed, but its subject does not support it.</summary>
    /// <remarks>HTTP: 422 Unprocessable Content.</remarks>
    Unprocessable = 3,

    /// <summary>The request conflicts with the subject's current state.</summary>
    /// <remarks>HTTP: 409 Conflict.</remarks>
    Conflict = 4,

    /// <summary>The operation is not implemented for this subject.</summary>
    /// <remarks>HTTP: 501 Not Implemented, or 405 Method Not Allowed.</remarks>
    Unsupported = 5,

    /// <summary>The caller is not expected to be able to correct this failure.</summary>
    /// <remarks>HTTP: 500 Internal Server Error.</remarks>
    Unexpected = 6,
}

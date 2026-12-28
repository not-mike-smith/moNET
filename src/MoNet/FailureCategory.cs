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
    /// <remarks>HTTP: 409 Conflict, or 412 Precondition Failed.</remarks>
    Conflict = 4,

    /// <summary>The operation is not implemented for this subject.</summary>
    /// <remarks>HTTP: 501 Not Implemented, or 405 Method Not Allowed.</remarks>
    Unsupported = 5,

    /// <summary>The caller is not expected to be able to correct this failure.</summary>
    /// <remarks>HTTP: 500 Internal Server Error.</remarks>
    Unexpected = 6,

    /// <summary>The caller's identity is missing or not verified.</summary>
    /// <remarks>HTTP: 401 Unauthorized.</remarks>
    Unauthenticated = 7,

    /// <summary>The caller does not have permission.</summary>
    /// <remarks>HTTP: 403 Forbidden.</remarks>
    Forbidden = 8,

    /// <summary>The service is temporarily unable to respond.</summary>
    /// <remarks>HTTP: 503 Service Unavailable.</remarks>
    Unavailable = 9,

    /// <summary>No response arrived in time. The operation may still have completed.</summary>
    /// <remarks>HTTP: 504 Gateway Timeout, or 408 Request Timeout.</remarks>
    TimedOut = 10,

    /// <summary>The caller sent too many requests.</summary>
    /// <remarks>HTTP: 429 Too Many Requests.</remarks>
    RateLimited = 11,

    /// <summary>A dependency returned an invalid response.</summary>
    /// <remarks>HTTP: 502 Bad Gateway.</remarks>
    DependencyFailed = 12,
}

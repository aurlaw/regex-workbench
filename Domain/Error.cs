using System;

namespace RegexWorkbench.Domain;

/// <summary>
/// Base error type for the application. All domain errors derive from this.
/// </summary>
/// <param name="Message">A human-readable description of the error.</param>
public abstract record Error(string Message)
{
    /// <summary>
    /// An error caused by invalid user input or business rule violation.
    /// </summary>
    /// <param name="Message">Description of the validation failure.</param>
    /// <param name="Field">The field or input that failed validation, if applicable.</param>
    public sealed record ValidationError(string Message, string? Field = null) : Error(Message);

    /// <summary>
    /// An error caused by an unexpected exception during processing.
    /// </summary>
    /// <param name="Message">Description of the exception.</param>
    /// <param name="Exception">The underlying exception, if available.</param>
    public sealed record ExceptionError(string Message, Exception? Exception = null) : Error(Message);
}

using System;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using RegexWorkbench.Domain;
using RegexWorkbench.Models;

namespace RegexWorkbench.Services;

/// <summary>
/// Provides regex validation and matching operations, returning results
/// using the <see cref="Result{T,E}"/> pattern for safe error handling.
/// </summary>
public class RegexService
{
    /// <summary>
    /// Validates whether the given pattern is a well-formed regular expression.
    /// </summary>
    /// <param name="pattern">The regex pattern to validate.</param>
    /// <param name="options">Optional regex options to apply during validation.</param>
    /// <returns>
    /// <see cref="Result{T,E}.Success"/> with <c>true</c> if the pattern is valid;
    /// <see cref="Result{T,E}.Failure"/> with a <see cref="Error.ValidationError"/> otherwise.
    /// </returns>
    public Result<bool, Error> ValidatePattern(string pattern, RegexOptions options = RegexOptions.None)
    {
        if (string.IsNullOrEmpty(pattern))
            return Result.Fail<bool, Error>(
                new Error.ValidationError("Pattern cannot be empty.", "Pattern"));

        try
        {
            _ = new Regex(pattern, options);
            return Result.Ok<bool, Error>(true);
        }
        catch (ArgumentException ex)
        {
            return Result.Fail<bool, Error>(
                new Error.ValidationError($"Invalid regex pattern: {ex.Message}", "Pattern"));
        }
    }

    /// <summary>
    /// Finds all matches of the given pattern in the input text, including capture group details.
    /// </summary>
    /// <param name="pattern">The regex pattern to match.</param>
    /// <param name="text">The input text to search.</param>
    /// <param name="options">Optional regex options to apply.</param>
    /// <returns>
    /// <see cref="Result{T,E}.Success"/> with the list of matches;
    /// <see cref="Result{T,E}.Failure"/> with an appropriate error if the pattern is invalid
    /// or an unexpected error occurs.
    /// </returns>
    public Result<ImmutableList<RegexMatch>, Error> FindMatches(
        string pattern, string text, RegexOptions options = RegexOptions.None)
    {
        return ValidatePattern(pattern, options)
            .Then(_ => ExecuteMatches(pattern, text, options));
    }

    private static Result<ImmutableList<RegexMatch>, Error> ExecuteMatches(
        string pattern, string text, RegexOptions options)
    {
        try
        {
            var regex = new Regex(pattern, options);
            var matches = regex.Matches(text);
            var groupNames = regex.GetGroupNames();

            var results = matches.Select(m => ToRegexMatch(m, groupNames)).ToImmutableList();
            return Result.Ok<ImmutableList<RegexMatch>, Error>(results);
        }
        catch (RegexMatchTimeoutException)
        {
            return Result.Fail<ImmutableList<RegexMatch>, Error>(
                new Error.ValidationError(
                    "Pattern matching timed out. The pattern may be too complex for the input.", "Pattern"));
        }
        catch (Exception ex)
        {
            return Result.Fail<ImmutableList<RegexMatch>, Error>(
                new Error.ExceptionError($"Unexpected error during matching: {ex.Message}", ex));
        }
    }

    private static RegexMatch ToRegexMatch(Match match, string[] groupNames)
    {
        // Skip group 0 (the full match) — it's already represented by the RegexMatch itself.
        var groups = groupNames
            .Skip(1)
            .Select(name => match.Groups[name])
            .Where(g => g.Success)
            .Select(g => new RegexGroupMatch(g.Name, g.Index, g.Length, g.Value))
            .ToImmutableList();

        return new RegexMatch(match.Index, match.Length, match.Value, groups);
    }
}

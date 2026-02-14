using System.Collections.Immutable;

namespace RegexWorkbench.Models;

/// <summary>
/// Represents a single regex match within the input text.
/// </summary>
/// <param name="Index">The zero-based starting position of the match in the input string.</param>
/// <param name="Length">The number of characters captured by the match.</param>
/// <param name="Value">The captured substring.</param>
/// <param name="Groups">The named and numbered capture groups within this match.</param>
public record RegexMatch(
    int Index,
    int Length,
    string Value,
    ImmutableList<RegexGroupMatch> Groups);

/// <summary>
/// Represents a single capture group within a regex match.
/// </summary>
/// <param name="Name">The group name, or the numeric index as a string for unnamed groups.</param>
/// <param name="Index">The zero-based starting position of the group capture.</param>
/// <param name="Length">The number of characters captured by the group.</param>
/// <param name="Value">The captured substring for this group.</param>
public record RegexGroupMatch(
    string Name,
    int Index,
    int Length,
    string Value);

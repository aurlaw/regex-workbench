using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using RegexWorkbench.Domain;
using RegexWorkbench.Models;
using RegexWorkbench.Services;

namespace RegexWorkbench.ViewModels;

/// <summary>
/// Main view model for the regex workbench. Automatically re-evaluates matches
/// whenever <see cref="Pattern"/> or <see cref="TestText"/> changes.
/// </summary>
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly RegexService _regexService = new();

    /// <summary>
    /// The regex pattern to evaluate.
    /// </summary>
    [ObservableProperty]
    private string _pattern = string.Empty;

    /// <summary>
    /// The input text to match against.
    /// </summary>
    [ObservableProperty]
    private string _testText = string.Empty;

    /// <summary>
    /// Whether the current pattern is a valid regular expression.
    /// </summary>
    [ObservableProperty]
    private bool _isValidPattern;

    /// <summary>
    /// The current error message, or empty if there is no error.
    /// </summary>
    [ObservableProperty]
    private string _errorMessage = string.Empty;

    /// <summary>
    /// The currently selected match in the matches list.
    /// When changed, the groups DataGrid updates to show its capture groups.
    /// </summary>
    [ObservableProperty]
    private RegexMatch? _selectedMatch;

    /// <summary>
    /// The collection of matches found in the test text.
    /// </summary>
    public ObservableCollection<RegexMatch> Matches { get; } = new();

    partial void OnPatternChanged(string value) => Evaluate();

    partial void OnTestTextChanged(string value) => Evaluate();

    private void Evaluate()
    {
        Matches.Clear();
        ErrorMessage = string.Empty;

        if (string.IsNullOrEmpty(Pattern))
        {
            IsValidPattern = false;
            return;
        }

        _regexService.ValidatePattern(Pattern)
            .Match(
                onSuccess: _ =>
                {
                    IsValidPattern = true;
                    return true;
                },
                onFailure: error =>
                {
                    IsValidPattern = false;
                    ErrorMessage = error.Message;
                    return false;
                });

        if (!IsValidPattern || string.IsNullOrEmpty(TestText))
            return;

        _regexService.FindMatches(Pattern, TestText)
            .Match(
                onSuccess: matches =>
                {
                    foreach (var match in matches)
                        Matches.Add(match);
                    return true;
                },
                onFailure: error =>
                {
                    ErrorMessage = error.Message;
                    return false;
                });
    }
}

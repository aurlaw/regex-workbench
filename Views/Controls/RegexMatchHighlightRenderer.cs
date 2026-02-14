using System;
using System.Collections.Generic;
using Avalonia.Media;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;
using RegexWorkbench.Models;

namespace RegexWorkbench.Views.Controls;

public class RegexMatchHighlightRenderer : DocumentColorizingTransformer
{
    private static readonly SolidColorBrush MatchBrush = new(Colors.Green);

    private IReadOnlyList<RegexMatch> _matches = Array.Empty<RegexMatch>();
    private TextView? _textView;

    public void SetMatches(IReadOnlyList<RegexMatch> matches, TextView textView)
    {
        _matches = matches;
        _textView = textView;
        textView.Redraw();
    }

    protected override void ColorizeLine(DocumentLine line)
    {
        if (_matches.Count == 0)
            return;

        int lineStart = line.Offset;
        int lineEnd = line.EndOffset;

        foreach (var match in _matches)
        {
            int matchStart = match.Index;
            int matchEnd = match.Index + match.Length;

            // Check if this match overlaps the current line
            if (matchEnd <= lineStart || matchStart >= lineEnd)
                continue;

            int start = Math.Max(matchStart, lineStart);
            int end = Math.Min(matchEnd, lineEnd);

            if (start < end)
            {
                ChangeLinePart(start, end, element =>
                {
                    element.TextRunProperties.SetForegroundBrush(MatchBrush);
                });
            }
        }
    }
}

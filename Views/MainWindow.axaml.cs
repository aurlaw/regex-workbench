using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using AvaloniaEdit;
using RegexWorkbench.ViewModels;
using RegexWorkbench.Views.Controls;

namespace RegexWorkbench.Views;

public partial class MainWindow : Window
{
    private readonly RegexMatchHighlightRenderer _renderer = new();
    private readonly TextEditor _editor;
    private bool _suppressSync;

    public MainWindow()
    {
        InitializeComponent();

        // Create TextEditor in code-behind for full control
        _editor = new TextEditor
        {
            FontFamily = new FontFamily("Cascadia Code,Consolas,Menlo,monospace"),
            FontSize = 14,
            WordWrap = true,
            ShowLineNumbers = false,
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
        };

        // Place editor into the host border
        var host = this.FindControl<Border>("TestTextEditorHost")!;
        host.Child = _editor;

        // Disable built-in URL/email link detection and syntax highlighting
        _editor.SyntaxHighlighting = null;
        _editor.TextArea.TextView.ElementGenerators.Clear();
        _editor.TextArea.TextView.LineTransformers.Clear();
        _editor.TextArea.TextView.LineTransformers.Add(_renderer);

        // Editor text → ViewModel
        _editor.TextArea.TextView.Document.TextChanged += (_, _) =>
        {
            if (_suppressSync) return;
            if (DataContext is MainWindowViewModel vm)
            {
                _suppressSync = true;
                vm.TestText = _editor.Text;
                _suppressSync = false;
            }
        };

        // ViewModel → Editor text (e.g. programmatic changes)
        DataContextChanged += (_, _) =>
        {
            if (DataContext is MainWindowViewModel vm)
            {
                vm.PropertyChanged += OnViewModelPropertyChanged;
                vm.Matches.CollectionChanged += OnMatchesChanged;
            }
        };
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(MainWindowViewModel.TestText)) return;
        if (_suppressSync) return;

        var vm = (MainWindowViewModel)sender!;

        if (_editor.Text != vm.TestText)
        {
            _suppressSync = true;
            var caretOffset = _editor.CaretOffset;
            _editor.Text = vm.TestText;
            if (caretOffset <= _editor.Text.Length)
                _editor.CaretOffset = caretOffset;
            _suppressSync = false;
        }
    }

    private void OnMatchesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm) return;
        _renderer.SetMatches(vm.Matches.ToList(), _editor.TextArea.TextView);
    }
}

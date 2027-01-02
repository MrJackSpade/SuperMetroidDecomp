using Godot;

namespace MapEditor;

/// <summary>
/// A file of the mod's code, to be read and changed: its words, what is wrong with them, and a button that opens it in a window of its
/// own. What is typed is taken as the pane is left or its window closed; what was changed elsewhere meanwhile is shown where nothing was
/// typed here.
/// </summary>
internal sealed partial class CodePane : VBoxContainer
{
    /// <summary>What the window shares.</summary>
    private readonly Editor _editor;

    /// <summary>The words of the code.</summary>
    private readonly CodeEdit _code = new()
    {
        GuttersDrawLineNumbers = true, IndentUseSpaces = false, IndentSize = 4, IndentAutomatic = true, AutoBraceCompletionEnabled = true, DrawTabs = false,
    };

    /// <summary>What is wrong with the code.</summary>
    private readonly Label _wrong = Look.Label("", Look.Wrong);

    /// <summary>The file shown, and the words it had as they were last shown or taken; empty while none is.</summary>
    private (string File, string Text) _shown = ("", "");

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public CodePane() => _editor = null!;

    /// <summary>A pane of an editor's window.</summary>
    /// <param name="editor">What the window shares.</param>
    /// <param name="window">The window, in which the button opens the code in a window of its own; null for a pane in that window already.</param>
    /// <param name="tellsWrong">Whether it tells what is wrong with the code under it, where nothing beside it does.</param>
    public CodePane(Editor editor, EditorWindow? window, bool tellsWrong = true)
    {
        _editor = editor;
        _code.AddThemeFontOverride("font", new SystemFont { FontNames = ["Consolas", "monospace"] });
        _code.SyntaxHighlighter = Highlighter();
        _code.FocusExited += Take;
        _code.CustomMinimumSize = new Vector2(0, 240);
        _wrong.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        this.Tall().Holding(_code.Wide().Tall());
        if (tellsWrong)
            AddChild(_wrong);
        if (window is not null)
            AddChild(Look.Button(Words.Of("code_in_window"), () => window.OpenCode(_shown.File)));
    }

    /// <summary>Shows a file of the mod's code, taking what was typed in the one shown before.</summary>
    /// <param name="file">The file's path in the mod.</param>
    public void Show(string file)
    {
        if (file != _shown.File)
            Take();
        string text = _editor.Project.State.TextOf(_editor.Project, file) ?? "";
        if (file != _shown.File || _code.Text == _shown.Text)
        {
            if (_code.Text != text)
                _code.Text = text;
            _shown = (file, text);
        }

        _wrong.Text = MadeThings.WrongWith(_editor.Project, file, _code.Text) ?? "";
    }

    /// <summary>Takes what was typed into the mod, where anything was.</summary>
    public void Take()
    {
        (string file, string shown) = _shown;
        string text = _code.Text;
        if (file.Length == 0 || text == shown || _editor.Project.State.TextOf(_editor.Project, file) is null)
            return;
        _shown = (file, text);
        _editor.Project.Edit(state => state.WithText(file, text));
        _wrong.Text = MadeThings.WrongWith(_editor.Project, file, text) ?? "";
    }

    /// <summary>The colours of the words of code.</summary>
    private static CodeHighlighter Highlighter()
    {
        var colours = new CodeHighlighter { NumberColor = new Color("ffd75e"), SymbolColor = Look.Quiet, FunctionColor = Look.Link, MemberVariableColor = Look.Text };
        foreach (string word in new[] { "and", "break", "continue", "do", "else", "elseif", "end", "false", "for", "function", "if", "in", "local", "nil", "not", "or", "repeat", "return", "self", "then", "true", "until", "while" })
            colours.AddKeywordColor(word, new Color("b79cff"));
        colours.AddColorRegion("--", "", new Color("7f8b96"), lineOnly: true);
        colours.AddColorRegion("\"", "\"", new Color("7fd1b0"));
        return colours;
    }
}

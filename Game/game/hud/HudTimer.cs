using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Engine.Values;
using Godot;

namespace Game;

/// <summary>
/// The escape's countdown as the HUD shows it: its label, the words written over it, and its three pairs of figures, placed
/// where the countdown stands and written with the time left. It shows; it counts nothing.
/// </summary>
/// <remarks>
/// The HUD's data gives it ("timer", <see cref="HudTimerData"/>): its "label", the words written over it ("label_words"), the
/// lettering of its "figures", and where each lies from the countdown's place. Its words and figures are text nodes (#4829)
/// under one node, "Timer", made when first shown and laid with the HUD's pictures; its label is drawn with them.
/// </remarks>
internal sealed class HudTimer
{
    /// <summary>The words written over the countdown's label, each where it goes on it.</summary>
    private List<PlacedWordsData> _labelWords = [];

    /// <summary>The file of the lettering the countdown's figures are written in.</summary>
    private string _figures = "";

    /// <summary>What holds the countdown's words and figures and is moved as one; null until it is first shown, and once the data is read again.</summary>
    private Node2D? _node;

    /// <summary>The countdown's three pairs of figures, written anew each time the HUD is shown; null until it is made.</summary>
    private PixelText? _minutes, _seconds, _hundredths;

    /// <summary>The picture of the countdown's label, which its words are written over.</summary>
    private string _label = "";

    /// <summary>Where the countdown's label and each pair of its figures lie, from the countdown's own place.</summary>
    private Vector2I _labelAt, _minutesAt, _secondsAt, _hundredthsAt;

    /// <summary>The update the countdown was first shown on, since it last was not; none while it is not.</summary>
    private long? _from;

    /// <summary>What holds the countdown's words and figures, for the HUD to lay with its pictures; none until it is first shown, and once the data is read again.</summary>
    public Node2D? Words => _node;

    /// <summary>Takes what it shows from the HUD's values, and lets go of the words and figures made from the values before.</summary>
    /// <param name="timer">The countdown's part of the HUD's values.</param>
    public void Read(HudTimerData timer)
    {
        ArgumentNullException.ThrowIfNull(timer);
        (_label, _labelWords, _figures, _labelAt) = (timer.Label, timer.LabelWords, timer.Figures, Place(timer.LabelAt));
        if (_node is not null)
        {
            _node.GetParent()?.RemoveChild(_node);
            _node.QueueFree();
            _node = null;
        }

        (_minutesAt, _secondsAt, _hundredthsAt) = (Place(timer.MinutesAt), Place(timer.SecondsAt), Place(timer.HundredthsAt));

        static Vector2I Place(Point at) => new(at.X, at.Y);
    }

    /// <summary>
    /// Shows the countdown: its label drawn and its words and figures placed where it stands now, written with the time
    /// left. Gives the area it covers on the display.
    /// </summary>
    /// <param name="session">The game, whose clock says since when it shows, whose display it is placed on, and whose text gives its words.</param>
    /// <param name="content">The game's content the label's picture is loaded from.</param>
    /// <param name="escape">The countdown itself, whose place on the standard screen and time left are shown.</param>
    /// <param name="stands">Where a mod's style has it stand, from the top's place; null where the style says nothing of it, and it goes where the cartridge's does.</param>
    /// <param name="top">Where a mod's style shows things at the display's top.</param>
    /// <param name="readout">Whether the weapon readout is shown, so that the top is the display's middle and not under the map.</param>
    /// <param name="right">What the map's part of the strip is moved by, to the display's right edge.</param>
    /// <param name="bright">How many times as bright as it is it shows.</param>
    /// <param name="drawing">What the label is added to.</param>
    /// <param name="styles">What the styles other than CLASSIC draw, which give the area it covers.</param>
    /// <param name="laidIn">What the HUD's pictures are laid in, where its words and figures are laid as they are made.</param>
    public Rect2I Show(
        GameSession session, ContentLibrary content, Escape escape, LookHudCountdownData? stands, Vector2I top, bool readout, Vector2I right, float bright,
        HudDrawing drawing, HudStylesData styles, Node laidIn)
    {
        ShownView display = session.Shown;
        Vector2I at;
        if (stands is not null)
        {
            at = top + new Vector2I(0, readout ? stands.Top : stands.UnderMap);
        }
        else
        {
            // On a display larger than the standard screen it waits in the display's middle and settles under the map,
            // which keeps to the display's right edge: each way, it moves as far on the display as it moves between the
            // two on the standard screen.
            (int x, int y) = escape.ScreenPlace;
            at = new Vector2I(
                x + right.X * (x - Escape.CentreX) / (Escape.SettledX - Escape.CentreX),
                y + display.Margin.Y * (y - Escape.SettledY) / (Escape.CentreY - Escape.SettledY));
        }

        _from ??= session.Clock.Updates;
        drawing.Picture(content.LoadTexture(_label), at + _labelAt, bright: bright);
        Node2D timer = NodeIn(session, laidIn);
        (timer.Position, timer.Modulate) = (at, new Color(bright, bright, bright));
        int hundredths = escape.Remaining;
        Write(_minutes, hundredths / 6000);
        Write(_seconds, hundredths / 100 % 60);
        Write(_hundredths, hundredths % 100);
        timer.Visible = true;
        return new Rect2I(at + new Vector2I(styles.Countdown.Corner.X, styles.Countdown.Corner.Y), new Vector2I(styles.Countdown.Width, styles.Countdown.Height));

        static void Write(PixelText? figures, int value) =>
            (figures ?? throw new InvalidOperationException("The countdown has not been made.")).Text = value.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Shows no countdown: its words and figures are hidden, and the next showing is its first.</summary>
    public void Hide()
    {
        _from = null;
        if (_node is not null)
            _node.Visible = false;
    }

    /// <summary>How many updates it has been shown for, since it last was not. Asked only while it shows.</summary>
    /// <param name="session">The game, by whose clock it is counted.</param>
    public long ShownFor(GameSession session) => session.Clock.Updates - _from!.Value;

    /// <summary>
    /// The countdown's words and figures, written in text nodes over the HUD (#4829): TIME and the marks of its minutes
    /// and seconds over its label, and its figures in their lettering. Made when first shown.
    /// </summary>
    /// <param name="session">The game, whose content gives the lettering and whose text gives the words in the player's language.</param>
    /// <param name="laidIn">What the HUD's pictures are laid in, which it is laid in as it is made.</param>
    private Node2D NodeIn(GameSession session, Node laidIn)
    {
        if (_node is not null)
            return _node;
        _node = new Node2D { Name = "Timer" };
        var label = new Node2D { Name = "Label", Position = _labelAt };
        PlacedWords.Lay(label, _labelWords, session.Content, session.Text);
        _node.AddChild(label);
        LetterFont figures = LetterFont.Read(session.Content, _figures);
        PixelText Figures(string name, Vector2I at)
        {
            var written = new PixelText { Name = name, Font = figures, Position = at };
            _node!.AddChild(written);
            return written;
        }

        (_minutes, _seconds, _hundredths) = (Figures("Minutes", _minutesAt), Figures("Seconds", _secondsAt), Figures("Hundredths", _hundredthsAt));
        // The countdown lies with the pictures, wherever they are laid, so its words and its label move together.
        laidIn.AddChild(_node);
        return _node;
    }
}

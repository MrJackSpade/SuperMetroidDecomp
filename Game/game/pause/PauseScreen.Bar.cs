using Engine.Configuration;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>
/// The bar along the bottom: its buttons lit for the page, the shoulder buttons drawn pressed, and the pointer's presses on its sides.
/// </content>
public partial class PauseScreen
{
    /// <summary>The letters CONFIG is written in on its plate, and OBJ on the objectives page's, the same plate (#5068).</summary>
    private LabelSettings OptionsButtonLetters => (_optionsButtonLetters ??= LetterFont.Read(Session.Content, "pause/config_letters.json")).Layers[^1];

    /// <summary>What <see cref="OptionsButtonLetters"/> read; null until it is first asked for.</summary>
    private LetterFont? _optionsButtonLetters;

    /// <summary>Where CONFIG's word begins on its plate.</summary>
    private Vector2 OptionsButtonWords => PauseDrawing.At(ScreenData().OptionsButtonWords);

    /// <summary>The sides of the bar the pointer turns the pages by (#4627): the bar's on this screen's pages, and the options page's.</summary>
    private (Control Left, Control Exit, Control Right)? _sides, _optionsSides;

    /// <summary>
    /// Shows the shoulder button of the side of the bar pressed sunk and lit (<see cref="PressedShoulder"/>), until the
    /// bar is drawn again with the page turned to. The screen is held to slide away only once it has been drawn so, an update later.
    /// </summary>
    /// <param name="side">The side of the bar; where it is null, or no button could be drawn pressed for it, nothing changes.</param>
    private static void ShowPressed(Control? side)
    {
        if (side?.GetNodeOrNull<Sprite2D>("Pressed") is { } pressed)
            pressed.Visible = true;
    }

    /// <summary>
    /// The colours a shoulder button lights to as it is pressed, its body and its lower edge: the orange and dark orange
    /// of the bar's lit page names. The cartridge shows no press.
    /// </summary>
    private Color PressedLit => new(ScreenData().PressedLit);

    /// <inheritdoc cref="PressedLit"/>
    private Color PressedLitEdge => new(ScreenData().PressedLitEdge);

    /// <summary>
    /// Whether the pointer was pressed on <paramref name="side"/> of the bar, where it shows one; a tap there flashes it
    /// (#4838), on what the bar stands on, as the bar is shown anew as the page turns.
    /// </summary>
    /// <param name="input">What the player did on this update, asked for the pointer alone.</param>
    /// <param name="side">The part of the bar, whose whole rectangle takes the press; null, or out of sight, it takes none.</param>
    private static bool PressedOn(GameInput input, Control? side)
    {
        if (!input.Pointer.Pressed || side is not { } shown || !shown.IsVisibleInTree() || !input.Pointer.IsOver(shown, new Rect2(Vector2.Zero, shown.Size)))
            return false;
        if (input.Pointer.Tapped && shown.GetParent() is Node2D bar)
            TapFlash.Over(bar.GetParent(), new Rect2(bar.Position + shown.Position, shown.Size));
        return true;
    }

    /// <inheritdoc/>
    public Node2D OptionsBar()
    {
        int top = Data().Frame.Min(picture => picture.Y);
        var bar = new Node2D { Name = "Bar", Position = new Vector2(0, top) };
        (Named? left, Named? right) = Sides(Named.Options);
        _optionsSides = ShowBar(bar, new Vector2(0, -top), left, right);
        return bar;
    }

    /// <inheritdoc/>
    public Menus.OptionsDress OptionsDress => DressOf(Data());

    /// <summary>
    /// Shows the bar in <paramref name="parent"/>, moved by <paramref name="offset"/>: the way out lit, and at the
    /// side of L and of R the page each turns to, lit, or its button dim where it turns to none; and says where its three parts lie, which the pointer presses
    /// (#4627, #4848): its left, L and the page beside it, up to that page's button's end; its right, from the other
    /// side's button to R; and its middle between them, EXIT and START.
    /// </summary>
    /// <param name="parent">What it is drawn in: this screen's frame, or the options page's own bar.</param>
    /// <param name="offset">How far it is drawn from where the data places it, in pixels.</param>
    /// <param name="left">The page L turns to, whose button stands at the left.</param>
    /// <param name="right">The page R turns to, whose button stands at the right.</param>
    private (Control Left, Control Exit, Control Right) ShowBar(Node2D parent, Vector2 offset, Named? left, Named? right)
    {
        PauseData data = Data();
        foreach (PlacedPictureData picture in data.Frame)
        {
            Place(parent, picture.Picture, PauseDrawing.At(picture) + offset);
            ShowWords(parent, PauseDrawing.At(picture) + offset, picture.Words);
        }

        Place(parent, Button("exit").Lit, PauseDrawing.At(Button("exit")) + offset);
        ShowWords(parent, PauseDrawing.At(Button("exit")) + offset, Button("exit").LitWords);
        ShowSide(parent, Button("map"), offset, left);
        ShowSide(parent, Button("samus"), offset - new Vector2(Widened, 0), right);

        Rect2 bar = data.Frame.Select(picture => new Rect2(PauseDrawing.At(picture), Session.Content.LoadTexture(picture.Picture).GetSize()))
            .Aggregate((all, picture) => all.Merge(picture));
        float leftEnd = Button("map").X + Session.Content.LoadTexture(Button("map").Lit).GetWidth() + Widened, rightStart = Button("samus").X - Widened;
        Control Part(string name, float from, float to)
        {
            var part = new Control
            {
                Name = name, Position = new Vector2(from, bar.Position.Y) + offset, Size = new Vector2(to - from, bar.Size.Y),
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            parent.AddChild(part);
            return part;
        }

        float rightButtonEnd = Button("samus").X + Session.Content.LoadTexture(Button("samus").Lit).GetWidth();
        Control leftSide = Part($"{left?.ToString() ?? "Left"}Side", bar.Position.X, leftEnd), rightSide = Part($"{right?.ToString() ?? "Right"}Side", rightStart, bar.End.X);
        AddPressed(leftSide, new Rect2(bar.Position.X, bar.Position.Y, Button("map").X - bar.Position.X, bar.Size.Y), ScreenData().PressedLeft, offset);
        AddPressed(rightSide, new Rect2(rightButtonEnd, bar.Position.Y, bar.End.X - rightButtonEnd, bar.Size.Y), ScreenData().PressedRight, offset);
        return (leftSide, Part("ExitSide", leftEnd, rightStart), rightSide);
    }

    /// <summary>
    /// Puts in <paramref name="side"/>, hidden, its shoulder button drawn pressed (<see cref="PressedShoulder"/>): the part of the
    /// bar's picture <paramref name="shoulder"/> names, drawn sunk and lit (the bar drawn moved by <paramref name="offset"/>),
    /// with the bar's letter that lies in <paramref name="area"/> written on it, to be shown as the button is pressed.
    /// </summary>
    /// <param name="side">The part of the bar it is put in, as a child named "Pressed"; none is put where no picture of the bar holds the button.</param>
    /// <param name="area">The side's end of the bar, in the screen's pixels as the data places the bar: the bar's words that lie in it are the button's.</param>
    /// <param name="shoulder">Where the button and the part of its edge that lights lie, in the same pixels.</param>
    /// <param name="offset">How far the bar is drawn from where the data places it, in pixels.</param>
    private void AddPressed(Control side, Rect2 area, PressedShoulderData shoulder, Vector2 offset)
    {
        PauseScreenData screen = ScreenData();
        var button = new Rect2(shoulder.Button.Left, shoulder.Button.Top, shoulder.Button.Width, shoulder.Button.Height);
        var edge = new Rect2(shoulder.Edge.Left, shoulder.Edge.Top, shoulder.Edge.Width, shoulder.Edge.Height);
        foreach (PlacedPictureData picture in Data().Frame)
        {
            Vector2 at = PauseDrawing.At(picture);
            Texture2D bar = Session.Content.LoadPicture(picture.Picture);
            if (!new Rect2(at, bar.GetSize()).Encloses(button))
                continue;
            Sprite2D pressed = PressedShoulder.Of(bar, new Rect2(button.Position - at, button.Size), new Rect2(edge.Position - at, edge.Size),
                new ColourSwap(new Color(screen.PressedBody), PressedLit), new ColourSwap(new Color(screen.PressedEdge), PressedLitEdge));
            pressed.Position = button.Position + new Vector2(0, PressedShoulder.Sinks) + offset - side.Position;
            ShowWords(pressed, at - button.Position, [.. picture.Words.Where(word => area.HasPoint(at + PauseDrawing.At(word)))]);
            side.AddChild(pressed);
            return;
        }
    }

    /// <summary>
    /// Shows in the place of <paramref name="side"/>, a side of the bar, the lit button of the page <paramref name="named"/>: the
    /// map's, the equipment's, or the options page's CONFIG, SETTINGS where L is their own, or the objectives' OBJ on their plate
    /// (<see cref="OptionsButton"/>); or, for none, the side's own dim.
    /// </summary>
    /// <param name="parent">What the button is drawn in.</param>
    /// <param name="side">Where the side's button stands, and its own dim.</param>
    /// <param name="offset">How far it is drawn from where the data places it, in pixels.</param>
    /// <param name="named">The page whose button it is; null for the side's own dim.</param>
    private void ShowSide(Node2D parent, PauseButtonData side, Vector2 offset, Named? named)
    {
        Vector2 at = PauseDrawing.At(side) + offset;
        if (named is null)
        {
            PlacePlate(parent, Session.Content.LoadTexture(side.Dim), at);
            return;
        }

        if (named == Named.Options && BarNow.ShowsOptionsPlate(parent, at))
            return;

        if (named is Named.Options or Named.Objectives)
        {
            PlacePlate(parent, OptionsButton, at);
            string words = Session.Text.Get(named == Named.Options ? "pause_config" : "pause_objectives_button");
            float spare = OptionsButton.GetWidth() - 2 * OptionsButtonWords.X - OptionsButtonLetters.Font.GetStringSize(words, fontSize: OptionsButtonLetters.FontSize).X;
            parent.AddChild(new Label
            {
                Name = $"{named}", Text = words, LabelSettings = OptionsButtonLetters,
                Position = at + OptionsButtonWords + (named == Named.Options ? Vector2.Zero : new Vector2(Mathf.Floor((spare + Widened) / 2), 0)),
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
            });
        }
        else if (named == Named.Log)
        {
            // In the letters of the settings' button, on the plate of the pages', in its middle.
            Texture2D plate = Session.Content.LoadTexture(Button("samus").Lit);
            PlacePlate(parent, plate, at);
            LetterFont letters = _settingsLetters ??= LetterFont.Read(Session.Content, "pause/settings_letters.json");
            string words = Session.Text.Get("pause_log_button");
            parent.AddChild(new Label
            {
                Name = $"{named}", Text = words, LabelSettings = letters.Layers[^1],
                Position = at + new Vector2(((int)plate.GetWidth() + Widened - letters.WidthOf(words)) / 2, OptionsButtonWords.Y),
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
            });
        }
        else
        {
            PauseButtonData button = Button(named == Named.Map ? "map" : "samus");
            PlacePlate(parent, Session.Content.LoadTexture(button.Lit), at);
            ShowWords(parent, at + new Vector2(Widened / 2, 0), button.LitWords);
        }
    }

    /// <summary>The bar's button named <paramref name="name"/>.</summary>
    /// <param name="name">"map", "exit" or "samus"; one the data does not give throws.</param>
    private PauseButtonData Button(string name) => Data().Buttons.TryGetValue(name, out PauseButtonData? button)
        ? button
        : throw new ContentException(PauseFile.Name, $"gives its bar no button \"{name}\".");
}

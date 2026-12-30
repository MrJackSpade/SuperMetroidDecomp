using Engine.Content;
using Engine.Core;
using Engine.Ui;
using Engine.World;
using Godot;

namespace Game;

/// <summary>
/// What stays lit through a door's passage, drawn over the passage's black cover: the tiles of the room in play in the
/// few colours the passage keeps, its fixtures with them, and the screen of the room left, which slides off as the next
/// room scrolls in. The passage (<see cref="DoorTransitionMode"/>) says when each is shown and how far the scroll has
/// gone; how they are drawn is here.
/// </summary>
internal sealed class LitThroughDoor
{
    /// <summary>The session the passage is made in, whose display, view and light what is lit is placed by.</summary>
    private readonly GameSession _session;

    /// <summary>The black cover the rooms fade under, which the lit copy of the tiles comes in with.</summary>
    private readonly ScreenFade _fade;

    /// <summary>Whether tiles show through the scroll: both doors, the one entered and the one arrived at, show theirs.</summary>
    private readonly bool _showsTilesThrough;

    /// <summary>The way Samus travels through the door, which the scroll goes too.</summary>
    private readonly Door.Way _way;

    /// <summary>What everything lit is drawn in, over the cover: the display below the HUD's strip.</summary>
    private readonly Control _litArea;

    /// <summary>The lit copy of the tiles of the room in play; null while there is none.</summary>
    private LitTiles? _litTiles;

    /// <summary>The lit copy of that room's fixtures, beneath the copy of its tiles; null while there is none.</summary>
    private LitFixtures? _litFixtures;

    /// <summary>The window onto the terrain of the room left, which slides off with the scroll; null before the scroll, or where no tiles show.</summary>
    private Control? _leftScreen;

    /// <summary>
    /// Where the screen of the room left begins against its view, across and down: the display's edge, or for a door
    /// leading that way the view's own, as the room left is not shown past the door.
    /// </summary>
    private Vector2I _leftScreenFrom;

    /// <summary>
    /// What stays lit through a passage, on a layer of its own over the passage's cover, in the part of the display
    /// below the HUD's strip, where it has one. Nothing is lit until a room's tiles are shown (<see cref="ShowTilesOf"/>).
    /// </summary>
    /// <param name="passage">The passage, which the layer is made a child of.</param>
    /// <param name="fade">The passage's black cover, which the layer lies over.</param>
    /// <param name="session">The session the passage is made in.</param>
    /// <param name="strip">How many rows at the top of the display the HUD's strip covers.</param>
    /// <param name="showsTilesThrough">Whether tiles show through the scroll.</param>
    /// <param name="way">The way Samus travels through the door.</param>
    public LitThroughDoor(Node passage, ScreenFade fade, GameSession session, int strip, bool showsTilesThrough, Door.Way way)
    {
        (_fade, _session, _showsTilesThrough, _way) = (fade, session, showsTilesThrough, way);
        ShownView shown = session.Shown;
        var lit = new ScreenLayer { Name = "Lit", Layer = fade.Layer + 1 };
        passage.AddChild(lit);
        _litArea = new Control
        {
            Name = "Play", Position = new Vector2(-shown.Margin.X, strip - shown.Margin.Y), Size = new Vector2(shown.Size.X, shown.Size.Y - strip),
            ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        lit.AddChild(_litArea);
    }

    /// <summary>The colours a room's tiles keep lit through this door, as its set of graphics has them.</summary>
    /// <param name="room">The room left or the one arrived in, whose set of graphics names the file.</param>
    private LitColours LitOf(Room room)
    {
        string file = room.Content.Named("tiles/{graphics}/door_lit.json");
        Rebirth.Values.Game.DoorLitData lit = room.Content.Data<Rebirth.Values.Game.DoorLitData>(file);
        return ContentLibrary.Made(file, () => LitColours.From(_showsTilesThrough ? lit.LitBetweenCommonRooms : lit.Lit));
    }

    /// <summary>Draws the lit colours of a room's tiles and fixtures over the cover, in place of those of the room before it.</summary>
    /// <param name="room">The room whose terrain is copied: the one left at first, then the one arrived in.</param>
    public void ShowTilesOf(Room room)
    {
        DropTiles();
        _litTiles = new LitTiles { Name = "Tiles", Of = room.Terrain, Material = LitOf(room).Material() };
        _litArea.AddChild(_litTiles);
        _litFixtures = new LitFixtures(room) { Name = "Fixtures", UseParentMaterial = true };
        _litTiles.AddChild(_litFixtures);
    }

    /// <summary>Does away at once with the lit copy of a room's tiles, whose terrain is about to go or to be handed on, and of its fixtures where they are still beneath it.</summary>
    private void DropTiles()
    {
        if (_litTiles is null)
            return;
        _litTiles.GetParent().RemoveChild(_litTiles);
        _litTiles.Free();
        (_litTiles, _litFixtures) = (null, null);
    }

    /// <summary>
    /// Keeps the screen of the room being left in sight: the room gives up its terrain, which is drawn, with the fixtures as
    /// they were last shown, in its lit colours over black in a window the size of the play area, where the screen was. Called before the next room
    /// is loaded.
    /// </summary>
    /// <param name="left">The room being left, which has no terrain from here on.</param>
    /// <param name="fromShift">How far the display was moved from the camera's view in the room left (<see cref="ShownView.Shift"/>).</param>
    public void KeepScreenOf(Room left, Vector2I fromShift)
    {
        ShaderMaterial lit = LitOf(left).Material();
        var view = new Vector2(_session.Camera.Left, _session.Camera.Top);
        LitFixtures fixtures = _litFixtures ?? throw new InvalidOperationException("The door's passage draws no fixtures of the room being left.");
        fixtures.GetParent().RemoveChild(fixtures);
        DropTiles();
        Terrain terrain = left.ReleaseTerrain();
        terrain.AddChild(fixtures);
        fixtures.ShowOnlyInFront();

        // The window is the whole display, the rows under the status bar with it: they were never seen in the room
        // left, and slide into sight under the play area's top edge as a door leads up. On the side the door leads
        // to it ends with the view, so the next room is seen beside it as the scroll brings it in.
        ShownView shown = _session.Shown;
        Vector2I displayFrom = fromShift - shown.Margin, displayTo = displayFrom + shown.Size;
        _leftScreenFrom = new Vector2I(_way == Door.Way.Left ? 0 : displayFrom.X, _way == Door.Way.Up ? 0 : displayFrom.Y);
        var leftScreenTo = new Vector2I(_way == Door.Way.Right ? shown.Standard.X : displayTo.X, _way == Door.Way.Down ? shown.Standard.Y : displayTo.Y);
        Vector2 whole = leftScreenTo - _leftScreenFrom;
        _leftScreen = new Control
        {
            Name = "LeftScreen", Size = whole, ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore, ZIndex = 1,
        };
        var black = new ColorRect { Name = "Black", Color = Colors.Black, Size = whole, MouseFilter = Control.MouseFilterEnum.Ignore };
        _leftScreen.AddChild(black);
        _leftScreen.AddChild(terrain);

        // Its tiles lie in the window where they lay on the screen: where the terrain lies in its room, against the
        // view the room was left with and the top of the screen.
        terrain.Position = terrain.Position - view - _leftScreenFrom;
        terrain.Material = lit;
        _litArea.AddChild(_leftScreen);
    }

    /// <summary>
    /// Puts what is lit where it is now: the tiles of the room in play where its terrain is, as strongly as the cover
    /// covers, and the screen of the room left as far from where it was as the view has scrolled.
    /// </summary>
    /// <param name="scrolling">Whether the passage is between its fade out and its fade in, when only a passage that shows tiles through shows what is lit.</param>
    /// <param name="fadingIn">Whether the next room is fading in, when the screen of the room left is no longer shown.</param>
    /// <param name="scrolledBack">How far back from the view the scroll began at: where it began, less where the view is now.</param>
    public void Place(bool scrolling, bool fadingIn, Vector2I scrolledBack)
    {
        _litArea.Visible = _showsTilesThrough || !scrolling;

        // What stays lit is drawn on a layer of its own, over the cover, where the world's dark does not reach: it is
        // dimmed as the world is (#3999), so the doors' frames stay as dark as they were in the room.
        _litArea.Modulate = _session.Light.Dimming;
        if (_litTiles is not null)
        {
            _litTiles.Follow();
            _litFixtures!.Follow();

            // Under a cover that is not yet whole the room's own tiles still show: the lit copy comes in with the cover.
            _litTiles.Modulate = new Color(1, 1, 1, (float)_fade.Covered / _fade.Steps);
        }

        if (_leftScreen is not null)
        {
            Vector2I shift = _session.Shown.Shift;
            _leftScreen.Position = _leftScreenFrom + scrolledBack - shift - _litArea.Position;
            _leftScreen.Visible = !fadingIn;
        }
    }
}

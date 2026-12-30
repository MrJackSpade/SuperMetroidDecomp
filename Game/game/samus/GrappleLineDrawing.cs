using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The drawing of Samus's grapple beam's line (<see cref="SamusGrapple"/>): the line says whether it shows, where its
/// end is, and its angle and length; which pictures show, where each lies and how each is turned is here.
/// </summary>
/// <remarks>
/// It is shown by the cartridge's own pictures, in her colours, in front of every tile of the room: a chain of the line's
/// pictures from where it leaves her toward its end, one for every so many pixels of its counted length and at least
/// one, each showing the picture before its neighbour's in a pattern that steps on as one; and its end's picture at its
/// end, stepping through its own. The line's pictures are of a straight line and of a diagonal one, and which of the two
/// shows, and how it is turned, is by the line's angle (#5506). What draws them are children of the line's own node,
/// named "Link1" and on from her outward, and "End".
/// </remarks>
/// <param name="grapple">The line it draws, whose node what draws its pictures is put under.</param>
internal sealed class GrappleLineDrawing(SamusGrapple grapple)
{
    /// <summary>
    /// The line's pictures: how many pixels of its length each stands for, the updates each picture of its pattern
    /// shows and its first, the ways it is shown with the way each angle step shows, its end's pictures and the
    /// updates each shows, and where a picture's corner lies from its middle.
    /// </summary>
    /// <param name="Spacing">How many pixels lie from one of the line's pictures to the next.</param>
    /// <param name="PictureUpdates">How many updates each picture of the line's pattern shows.</param>
    /// <param name="FirstPictureUpdates">How many updates the first shows as a line is fired.</param>
    /// <param name="Rope">The ways the line is shown, by how it may run.</param>
    /// <param name="RopeOfAngle">Which of those ways each of the 256 angle steps shows, clockwise from straight up.</param>
    /// <param name="End">The pictures of the line's end, by their paths, gone through round and round.</param>
    /// <param name="EndUpdates">How many updates each of those shows.</param>
    /// <param name="Offset">Where the corner of any of them lies from its middle, in pixels.</param>
    private sealed record LinePictures(
        int Spacing, int PictureUpdates, int FirstPictureUpdates, IReadOnlyList<RopeWay> Rope, IReadOnlyList<int> RopeOfAngle,
        IReadOnlyList<string> End, int EndUpdates, Vector2I Offset);

    /// <summary>One way the line is shown: its pictures and how they are turned about their middles.</summary>
    /// <param name="Pictures">The pictures of the line's pattern, by their paths, which other ways may show turned otherwise.</param>
    /// <param name="Turn">The turn they are shown by.</param>
    private sealed record RopeWay(IReadOnlyList<string> Pictures, PictureTurn Turn);

    /// <summary>The line's pictures, read with her values; null before.</summary>
    private LinePictures? _line;

    /// <summary>What draws the line's pictures, from her outward, made as a longer line needs them and kept.</summary>
    private readonly List<ActorVisual> _links = [];

    /// <summary>What draws the line's end; null until a line is first shown.</summary>
    private ActorVisual? _end;

    /// <summary>Where the line's pattern and its end's pictures stand, and the updates each has left.</summary>
    private int _ropePicture;

    /// <summary>How many more updates the line's pattern stands where it is.</summary>
    private int _ropeLeft;

    /// <summary>Which of its pictures the line's end shows, from 0.</summary>
    private int _endPicture;

    /// <summary>How many more updates the line's end shows that picture.</summary>
    private int _endLeft;

    /// <summary>The line's angle step as whoever holds her by it last gave it, for its pictures.</summary>
    private int _lineAngle;

    /// <summary>The length the line is drawn at, in pixels: as it is counted reaching out, then as the swing has it.</summary>
    public int Length { get; set; }

    /// <summary>
    /// The line as it shows now, from where it leaves her to its end, in the room's pixels; null while none shows.
    /// </summary>
    public (PixelPosition From, PixelPosition To)? Shown { get; private set; }

    /// <summary>Takes the line's pictures from Samus's data.</summary>
    /// <param name="line">The line's pictures, as her data gives them.</param>
    /// <exception cref="InvalidDataException">A way the line is shown is turned by what is no turn of a picture.</exception>
    public void ReadPictures(GrappleLineData line)
    {
        _line = new LinePictures(
            line.Spacing, line.PictureUpdates, line.FirstPictureUpdates,
            [.. line.Rope.Select(way => new RopeWay([.. way.Pictures], TurnOf(way.Turn)))],
            [.. line.RopeOfAngle],
            [.. line.End], line.EndUpdates,
            new Vector2I(line.Offset.X, line.Offset.Y));

        static PictureTurn TurnOf(int written) => ((PictureTurn)written & ~PictureTurns.Every) == 0
            ? (PictureTurn)written
            : throw new InvalidDataException($"Samus's grapple beam turns its line's pictures by {written}, which is no turn of a picture.");
    }

    /// <summary>
    /// Starts the line's pictures over, as a line is fired: the pattern's first holds an update longer than the rest, as
    /// the first drawing of a line only takes the pattern up.
    /// </summary>
    public void StartOver()
    {
        if (_line is { } line)
            (_ropePicture, _ropeLeft, _endPicture, _endLeft) = (0, line.FirstPictureUpdates, 0, line.EndUpdates);
    }

    /// <summary>The line's angle step and its length, which its pictures go by (<see cref="SamusGrapple.ShowLineAs"/>).</summary>
    /// <param name="angleStep">The angle in 256ths of a turn; one past a whole turn is brought within it.</param>
    /// <param name="length">The length in pixels; with none only the line's end is shown.</param>
    public void ShowAs(int angleStep, int length) => (_lineAngle, Length) = (Turns.Wrap(angleStep), length);

    /// <summary>
    /// Shows the line as it stands once its update is played. Reaching out or holding, its end's pictures step on;
    /// and with any length the line's pattern steps on and its pictures are laid from where it leaves her toward its
    /// end, a spacing apart along the way from the one to the other, the part of a pixel kept from one to the next.
    /// Given up or let go, nothing of it shows.
    /// </summary>
    /// <param name="samus">Samus where she now is, by where the line leaves her and by her colours.</param>
    public void Show(Samus samus)
    {
        if (_line is not { } line)
            return;
        int links = 0;
        Shown = null;
        bool shown = grapple.ShowsFlare;
        if (shown)
        {
            if (--_endLeft == 0)
                (_endPicture, _endLeft) = ((_endPicture + 1) % line.End.Count, line.EndUpdates);
            shown = Length > 0;
        }

        if (shown)
        {
            (IReadOnlyList<string> pictures, PictureTurn turn) = line.Rope[line.RopeOfAngle[_lineAngle]];
            if (--_ropeLeft == 0)
                (_ropePicture, _ropeLeft) = ((_ropePicture + 1) % pictures.Count, line.PictureUpdates);
            // The line is laid from where its flare lies: swinging, the point her body hangs from; held in place and
            // reaching out, the place her data gives the flare at her arm.
            PixelPosition from = samus.GrappleFlarePoint;
            PixelPosition end = grapple.LineEnd;
            int toward = CartridgeAngles.AngleClockwiseFromUp(end.X.Whole - from.X.Whole, end.Y.Whole - from.Y.Whole);
            long across = (long)CartridgeAngles.SignedSine(toward) * line.Spacing * 256;
            long down = (long)CartridgeAngles.SignedSine(toward - Turns.PerTurn / 4) * line.Spacing * 256;
            long x = (long)from.X.Whole * Pixels.FractionsPerPixel, y = (long)from.Y.Whole * Pixels.FractionsPerPixel;
            links = Math.Max(1, Length / line.Spacing);
            for (int link = 0; link < links; link++)
            {
                // Each link beyond the one by her shows the picture before its neighbour's.
                int picture = ((_ropePicture - link) % pictures.Count + pictures.Count) % pictures.Count;
                ActorVisual visual = LinkAt(samus, link, line);
                visual.Turned = turn;
                Place(samus, visual, pictures[picture], (int)Math.Floor((double)x / Pixels.FractionsPerPixel), (int)Math.Floor((double)y / Pixels.FractionsPerPixel));
                x += across;
                y += down;
            }

            Place(samus, _end ??= NewPicture(samus, "End", line), line.End[_endPicture], end.X.Whole, end.Y.Whole);
            Shown = (from, end);
        }
        else
        {
            _end?.Show("");
        }

        for (int link = links; link < _links.Count; link++)
            _links[link].Show("");
    }

    /// <summary>The picture of the line's link of a number, made the first time it is wanted.</summary>
    /// <param name="samus">Samus, from whose room's content a new one loads its pictures.</param>
    /// <param name="link">The link's number, from 0 at her end of the line.</param>
    /// <param name="line">The line's pictures, for where a new one's corner lies.</param>
    private ActorVisual LinkAt(Samus samus, int link, LinePictures line)
    {
        while (_links.Count <= link)
            _links.Add(NewPicture(samus, $"Link{_links.Count + 1}", line));
        return _links[link];
    }

    /// <summary>Makes what draws one picture of the line, a link or its end, in front of every tile of the room.</summary>
    /// <param name="samus">Samus, from whose room's content it loads its pictures.</param>
    /// <param name="name">What the node is named.</param>
    /// <param name="line">The line's pictures, for where a picture's corner lies from its middle.</param>
    private ActorVisual NewPicture(Samus samus, string name, LinePictures line)
    {
        // The cartridge draws the line and its end in front of every tile of the room, the block it holds too (#3753).
        var picture = new ActorVisual { Name = name, PictureOffset = line.Offset, ZAsRelative = false, ZIndex = RoomDepth.InFrontOfRoom };
        grapple.AddChild(picture);
        picture.Bind(samus.Room.Content);
        return picture;
    }

    /// <summary>Shows a picture of the line with its middle at a place in the room, in her colours.</summary>
    /// <param name="samus">Samus, from whose place the picture is put and whose colours it takes.</param>
    /// <param name="picture">What draws it.</param>
    /// <param name="path">The picture's path in the assets.</param>
    /// <param name="x">How far across the room its middle goes, in pixels.</param>
    /// <param name="y">How far down the room its middle goes, in pixels.</param>
    private static void Place(Samus samus, ActorVisual picture, string path, int x, int y)
    {
        picture.Show(path);
        picture.GlobalPosition = samus.GlobalPosition + new Vector2(x - samus.Position.X.Whole, y - samus.Position.Y.Whole);
        samus.Colours.ShowOn(picture);
    }
}

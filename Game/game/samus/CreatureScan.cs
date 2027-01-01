using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// What the scanner does (<see cref="Equipment.Scanner"/>), looked through as the X-ray scope is or by the scope itself: the creature its
/// cone rests on is read, and one held there long enough is scanned, for good. So is what is left of one, which stands in the room as a thing of its. The map's own marker stands about it, its corners closing in as it is
/// read and closed on one scanned; and a creature scanned is told of as an item is.
/// </summary>
public partial class CreatureScan : Node2D
{
    /// <summary>The data file of which creatures are read, and of what the scan log has of each.</summary>
    internal const string DataFile = "samus/scanned_creatures.json";

    /// <summary>What the name of a creature's message begins with, its entry's name after it: the words of that name are the creature's.</summary>
    public const string MessagePrefix = "scan_name_";

    /// <summary>The map's marker, whose four corners are drawn, and how much of it each is, across and down.</summary>
    private const string Marker = "pause/map_indicator_large.png";
    private const int Corner = 10;

    /// <summary>How many updates a creature is held in the cone to be scanned.</summary>
    private const int ReadUpdates = 48;

    /// <summary>How many updates the message of one scanned stays up: the scope is held all the while, and a button held puts a message away.</summary>
    private const int MessageUpdates = 90;

    /// <summary>How far from the creature's body the marker's corners stand, how much farther they begin, and by how much at a time they close in.</summary>
    private const int Clear = 4, Apart = 16, CloseStep = 2;

    /// <summary>The scope's cone as it is looked through.</summary>
    /// <param name="Eye">Where it looks from, from Samus's middle, in pixels.</param>
    /// <param name="FacesLeft">Whether it looks left.</param>
    /// <param name="Swing">How far its middle has swung from level, in 256ths of a turn, less than nothing for up.</param>
    /// <param name="HalfWidth">How far it opens to each side of that, in the same.</param>
    /// <param name="Reach">How far it reaches, in pixels.</param>
    public readonly record struct Cone(Vector2 Eye, bool FacesLeft, int Swing, int HalfWidth, int Reach);

    /// <summary>The creature being read, and for how many updates it has been; none while the cone rests on none.</summary>
    private Node2D? _target;
    private int _read;

    /// <summary>Where the marker is drawn, from Samus's middle: about the creature's body, as far out as its reading has it; none while nothing is read.</summary>
    private Rect2? _about;

    /// <summary>The marker, read as the first creature is.</summary>
    private Texture2D? _marker;

    /// <inheritdoc/>
    public CreatureScan() => TextureFilter = TextureFilterEnum.Nearest;

    /// <summary>The fact that a creature has been scanned.</summary>
    /// <param name="entry">The name of its entry.</param>
    public static string FactOf(string entry) => $"scanned_{entry}";

    /// <summary>
    /// Reads the creature <paramref name="cone"/> rests on for an update: the one being read for as long as it is there, else the nearest that is
    /// not scanned, else the nearest. One read long enough is scanned.
    /// </summary>
    /// <param name="samus">Samus, who looks.</param>
    /// <param name="cone">The scope's cone.</param>
    public void Read(Samus samus, Cone cone)
    {
        ArgumentNullException.ThrowIfNull(samus);
        Room room = samus.Room;
        ScannedCreaturesData data = room.Content.Data<ScannedCreaturesData>(DataFile);
        IReadOnlyDictionary<string, string> entries = data.Creatures;
        var at = new Vector2(samus.Position.X.Whole, samus.Position.Y.Whole);
        (Node2D Creature, string Entry, Rect2 Body, bool Scanned, float Far)? found = null;
        foreach (Enemy enemy in room.Enemies)
        {
            if (!enemy.IsDead && entries.TryGetValue(enemy.DataFile, out string? entry) && enemy.OwnRect is { } own)
                Consider(enemy, entry, new Rect2(own.Left, own.Top, own.Width, own.Height));
        }

        // What is left of a creature is a thing of the room's, and lies where its picture does.
        foreach (RoomObject thing in room.Objects)
        {
            if (thing.Visible && entries.TryGetValue(thing.DataFile, out string? entry))
                Consider(thing, entry, new Rect2(new Vector2(thing.Position.X.Whole, thing.Position.Y.Whole) - PlaceIn(data.Entries[entry]), new Vector2(data.Entries[entry].Width, data.Entries[entry].Height)));
        }

        if (found is not { } on)
        {
            LetGo();
            return;
        }

        if (on.Creature != _target)
            (_target, _read) = (on.Creature, 0);
        _read++;
        int left = on.Scanned ? 0 : Math.Max(0, ReadUpdates - _read);
        _about = on.Body.Grow(Clear + (Apart * left + ReadUpdates * CloseStep - 1) / (ReadUpdates * CloseStep) * CloseStep);
        _marker ??= room.Content.LoadTexture(Marker);
        QueueRedraw();
        if (on.Scanned || left > 0)
            return;
        room.Progress.Record(FactOf(on.Entry));
        room.Sounds.Request(Sounds.MenuConfirm);
        room.RequestMessage(MessagePrefix + on.Entry, holdUpdates: MessageUpdates);

        // Takes a creature whose body the cone falls on, where it is nearer than the one found before it.
        void Consider(Node2D creature, string entry, Rect2 inRoom)
        {
            var body = new Rect2(inRoom.Position - at, inRoom.Size);
            if (!FallsOn(cone, body))
                return;
            bool scanned = room.Progress.Has(FactOf(entry));
            float far = creature == _target && !scanned ? -1 : (body.GetCenter() - cone.Eye).Length() + (scanned ? 2 * cone.Reach : 0);
            if (found is not { } nearest || far < nearest.Far)
                found = (creature, entry, body, scanned, far);
        }
    }

    /// <summary>Where a thing's picture has its own corner in what the log shows of it, which is as much of the picture as is drawn on.</summary>
    /// <param name="entry">The thing's entry, of one picture.</param>
    private static Vector2 PlaceIn(ScanEntryData entry) => new(entry.Pieces[0].X ?? 0, entry.Pieces[0].Y ?? 0);

    /// <summary>Reads nothing any more, and shows no marker.</summary>
    public void LetGo()
    {
        (_target, _read, _about) = (null, 0, null);
        QueueRedraw();
    }

    /// <summary>Whether the middle of a body lies in the cone, or the middle of the cone runs through the body, as through one wider than the cone.</summary>
    /// <param name="cone">The scope's cone.</param>
    /// <param name="body">The body, from Samus's middle, in pixels.</param>
    private static bool FallsOn(Cone cone, Rect2 body)
    {
        const double turn = 2 * Math.PI / 256;
        Vector2 middle = body.GetCenter() - cone.Eye;
        double ahead = cone.FacesLeft ? -middle.X : middle.X, below = middle.Y;
        if (ahead <= 0 || Math.Sqrt(ahead * ahead + below * below) > cone.Reach)
            return false;
        double way = cone.Swing * turn;
        if (Math.Abs(Math.Atan2(below, ahead) - way) <= cone.HalfWidth * turn)
            return true;
        double along = ahead * Math.Cos(way) + below * Math.Sin(way);
        return Math.Abs(Math.Cos(way) * along - ahead) <= body.Size.X / 2 && Math.Abs(Math.Sin(way) * along - below) <= body.Size.Y / 2;
    }

    /// <summary>Draws the marker's four corners about the creature.</summary>
    public override void _Draw()
    {
        if (_about is not { } about || _marker is not { } marker)
            return;
        var corner = new Vector2(Corner, Corner);
        foreach ((int across, int down) in new[] { (0, 0), (1, 0), (0, 1), (1, 1) })
        {
            var which = new Vector2(across, down);
            DrawTextureRectRegion(marker, new Rect2((about.Position + which * (about.Size - corner)).Floor(), corner), new Rect2(which * corner, corner));
        }
    }
}

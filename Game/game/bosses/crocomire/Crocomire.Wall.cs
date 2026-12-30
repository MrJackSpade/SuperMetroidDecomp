using Engine.Mods;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The wall its skeleton hides behind: its rattling, and the pieces its spikes break into.
/// </content>
public partial class Crocomire
{
    /// <summary>
    /// The rattles of the wall it hides behind, in order: the heights it goes between, in pixels from where it stands; how
    /// many times over; and how many pixels it moves each update.
    /// </summary>
    private readonly List<(int Return, int Extreme, int Repeats, int Speed)> _rumbles = [];

    /// <summary>The pieces the spike wall breaks into, from its top down.</summary>
    private readonly List<SpikePiece> _spikePieces = [];

    /// <summary>The top of the spike wall, which its pieces start below.</summary>
    private PixelPosition _spikeWallTop;

    /// <summary>The speed down the spike wall's pieces start with; up, where less than nothing.</summary>
    private Pixels _pieceLaunchSpeed;

    /// <summary>The speed down the spike wall's pieces gain each update.</summary>
    private Pixels _pieceGravity;

    /// <summary>The height in the room the spike wall's pieces land at, in pixels.</summary>
    private int _pieceLandingY;

    /// <summary>The number of the rattle of <see cref="_rumbles"/> the wall is in.</summary>
    private int _rumble;

    /// <summary>How many more times the wall goes through the rattle it is in.</summary>
    private int _rumbleRepeats;

    /// <summary>How far the wall stands from its own place now, in pixels, down positive.</summary>
    private int _rumbleOffset;

    /// <summary>Whether the wall is on its way to its rattle's extreme, or back.</summary>
    private bool _rumbleToExtreme;

    /// <summary>How far the wall it hides behind is rattled up or down this update, in pixels; zero when it is not.</summary>
    public virtual int WallRumble => _dying.Current is Rumbling ? _rumbleOffset : 0;

    /// <summary>Shakes the hidden wall up and down, harder and then easing, until its skeleton is ready to break out.</summary>
    protected virtual void Rumble()
    {
        if (_rumble >= _rumbles.Count)
        {
            _wait = Values.SpikedWallUpdates;
            _dying.ChangeTo(new BaringSkeleton());
            return;
        }

        (int back, int extreme, _, int speed) = _rumbles[_rumble];
        int target = _rumbleToExtreme ? extreme : back;
        if (_rumbleOffset != target)
        {
            _rumbleOffset += _rumbleOffset >= target ? -speed : speed;
            return;
        }

        if (!_rumbleToExtreme)
        {
            _rumbleToExtreme = true;
            return;
        }

        _rumbleToExtreme = false;
        if (_rumbleRepeats > 0)
        {
            _rumbleRepeats--;
            Sound(Values.RumbleSound);
            return;
        }

        if (++_rumble < _rumbles.Count)
            _rumbleRepeats = _rumbles[_rumble].Repeats;
    }
}

using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// What his stages have him do: his eye's shutting and tracking, his figure of eight, the flames he drops, his rains and his swoops.
/// </content>
public partial class Phantoon
{
    /// <summary>The number in <see cref="_path"/> of the step it takes next.</summary>
    private int _pathPlace;

    /// <summary>Whether it takes its figure of eight backward.</summary>
    private bool _pathBackward;

    /// <summary>How many steps of its figure of eight it takes an update, the whole of them alone taken; less than nothing going backward.</summary>
    private Pixels _pathSpeed;

    /// <summary>How its drifting stands: 0 easing in, 1 surging, 2 settling.</summary>
    private int _pathStage;

    /// <summary>The burst of flames it is dropping, one of <see cref="PhantoonValues.FlameBursts"/>; empty before its first.</summary>
    private List<int> _burst = [];

    /// <summary>The number in the burst of the flame that falls next; -1 before its first burst.</summary>
    private int _burstAt = -1;

    /// <summary>How many more updates until that flame falls, or another burst is picked.</summary>
    private int _burstWait;

    /// <summary>How far across the room the spot is that its swoop is pulled after, in pixels, sweeping to and fro.</summary>
    private int _swoopTargetX;

    /// <summary>Whether that spot is on its way back to the left.</summary>
    private bool _swoopTargetReturning;

    /// <summary>Shuts its eye after it has taken enough; whoever asked sends it off by its way out.</summary>
    protected virtual void CloseAfterDamage()
    {
        _swoopAfterWindow = false;
        _roundDamage = 0;
        SetHurtAreas(eye: false, body: false, touch: false);
        PlayPart("Eye", "eye_close");
        ResumeFade();
    }

    /// <summary>
    /// Begins to track Samus, for a time picked by chance. Its eye opens to harm on its next turn; on the update
    /// between, as on the cartridge, the one pixel at its middle is all of it a shot can meet.
    /// </summary>
    protected virtual void BeginTracking()
    {
        _swoopAfterWindow = false;
        (Centre.Enabled, _turningSolid) = (true, true);
        _wait = Values.VulnerableWindows[Random.Draw().Part(0, 3)];
        _phase.ChangeTo(new EyeTracks());
        PlayPart("Eye", "eyeball_centred");
    }

    /// <summary>Sets up its next round: how long its eye stays shut, and which way round its figure of eight goes.</summary>
    /// <param name="clock">The session's count of updates: on an odd one it goes backward.</param>
    protected virtual void SecondRoundSettings(long clock)
    {
        _wait = Values.RoundWaitUpdates;
        _eyeClosedWait = Values.EyeClosedWaits[Random.Draw().Part(0, 3)];
        _pathStage = 0;
        if (clock % 2 == 1)
        {
            if (!_pathBackward)
                _pathPlace = (_pathPlace + _path.Count - 1) % _path.Count;
            _pathSpeed = Pixels.Zero;
            _pathBackward = true;
        }
        else
        {
            if (_pathBackward)
                _pathPlace = (_pathPlace + 1) % _path.Count;
            _pathSpeed = Pixels.FromWhole(1);
            _pathBackward = false;
        }
    }

    /// <summary>Moves it one update along its figure of eight: easing in, surging, and settling, over and over.</summary>
    protected virtual void StepFigureEight()
    {
        Pixels slow = Values.DriftEasing, fast = Values.DriftSurge;
        int sign = _pathBackward ? -1 : 1;
        if (_pathStage == 0)
        {
            _pathSpeed += slow * sign;
            if (_pathSpeed.Whole * sign >= Values.DriftSurgesAt)
            {
                _pathSpeed = Pixels.FromWhole(_pathBackward ? 0 : 1);
                _pathStage = 1;
            }
        }
        else if (_pathStage == 1)
        {
            _pathSpeed += fast * sign;
            if (_pathSpeed.Whole * sign >= Values.DriftSettlesAt)
            {
                _pathSpeed = Pixels.FromWhole(_pathBackward ? Values.DriftMostBackward : Values.DriftMostForward);
                _pathStage = 2;
            }
        }
        else
        {
            _pathSpeed -= fast * sign;
            if (_pathBackward ? _pathSpeed.Whole >= 0 : _pathSpeed.Whole <= 0)
            {
                _pathSpeed = Pixels.FromWhole(_pathBackward ? 0 : 1);
                _pathStage = 0;
            }
        }

        // Only whole places are taken, and only along the way it is going.
        for (int step = _pathBackward ? -_pathSpeed.Whole : _pathSpeed.Whole; step > 0; step--)
        {
            (int x, int y) = _path[_pathPlace];
            if (_pathBackward)
            {
                Position -= PixelOffset.FromWhole(x, y);
                _pathPlace = (_pathPlace + _path.Count - 1) % _path.Count;
            }
            else
            {
                Position += PixelOffset.FromWhole(x, y);
                _pathPlace = (_pathPlace + 1) % _path.Count;
            }
        }
    }

    /// <summary>Moves on the bursts of flames it drops as it drifts: a burst picked by chance, then a long pause.</summary>
    protected virtual void StepFlameBursts()
    {
        if (--_burstWait > 0)
            return;
        if (_burstAt >= 0 && _burstAt < _burst.Count)
        {
            _burstAt++;
            _burstWait = _burstAt < _burst.Count ? _burst[_burstAt] : Values.BurstPauseUpdates;

            // Its mouth opens afresh for each flame of the burst: the cartridge starts the mouth's list over each
            // time, and it is the list's end that lets the flame fall.
            PlayPart("Mouth", "mouth_spawn_flame", restart: true);
            return;
        }

        _burst = Values.FlameBursts[Random.Draw().Part(0, 2)];
        _burstAt = 0;
        _burstWait = _burst[0];
    }

    /// <summary>Lets the flames of a rain hang in a row across the room, to fall one after another, for it at <paramref name="across"/>.</summary>
    /// <param name="across">How far across the room it is taken to be, in pixels, which says the column that falls first.</param>
    protected virtual void Rain(int across)
    {
        // The row starts one column on from the column it is over, and wraps round.
        int column = (across - Values.RainLeft) / Values.RainColumnWidth + 1;
        for (int flame = 0; flame < Values.RainFlames; flame++)
        {
            int x = Values.RainLeft + Values.RainColumnWidth * ((column + flame) % Values.RainColumns);
            ((PhantoonFlame)Fire("flame", PixelPosition.FromWhole(x, Values.RainHeight), PixelVelocity.Zero)).Rain(Values.RainHangStep * (flame + 1));
        }
    }

    /// <summary>Starts a swoop.</summary>
    protected virtual void BeginSwoop()
    {
        Velocity = new PixelVelocity(Values.SwoopStartAcross, Values.SwoopStartDown);
        _swoopTargetX = 0;
        _swoopTargetReturning = false;
        _phase.ChangeTo(new Swooping());
        _wait = Values.SwoopUpdates;
    }

    /// <summary>Moves it one update of a swoop: pulled back and forth across the room after a spot that sweeps it, and toward a height.</summary>
    /// <param name="targetY">The height in the room it is pulled toward, in pixels.</param>
    protected virtual void Swoop(int targetY)
    {
        if (_swoopTargetReturning)
        {
            _swoopTargetX -= Values.SwoopSpotStep;
            if (_swoopTargetX == 0)
                _swoopTargetReturning = false;
        }
        else
        {
            _swoopTargetX += Values.SwoopSpotStep;
            if (_swoopTargetX >= Values.SwoopSpotMost)
                _swoopTargetReturning = true;
        }

        Pixels across = Velocity.X, down = Velocity.Y;
        if (_swoopTargetX < Position.X.Whole)
        {
            if (across >= Values.SwoopMostLeft)
                across -= Values.SwoopGainAcross;
        }
        else if (across < Values.SwoopMostRight)
        {
            across += Values.SwoopGainAcross;
        }

        if (targetY < Position.Y.Whole)
        {
            if (down >= Values.SwoopMostUp)
                down -= Values.SwoopGainDown;
        }
        else if (down < Values.SwoopMostDown)
        {
            down += Values.SwoopGainDown;
        }

        Velocity = new PixelVelocity(across, down);
        Position += new PixelOffset(across, down);
        EdgesData bounds = Values.SwoopBounds;
        Position = new PixelPosition(
            Position.X.Whole < bounds.Left ? Position.X.WithWhole(bounds.Left) : Position.X.Whole >= bounds.Right ? Position.X.WithWhole(bounds.Right) : Position.X,
            Position.Y.Whole < bounds.Top ? Position.Y.WithWhole(bounds.Top) : Position.Y.Whole >= bounds.Bottom ? Position.Y.WithWhole(bounds.Bottom) : Position.Y);
    }

    /// <summary>Turns its eye to Samus: straight across or up and down when she is nearly level or nearly above, and slantwise otherwise.</summary>
    protected virtual void LookAtSamus()
    {
        PixelOffset to = Target - Position;
        int across = to.X.Whole, down = to.Y.Whole;
        string way = Math.Abs(down) < Values.LookLevelWithin ? (across < 0 ? "left" : "right")
            : Math.Abs(across) < Values.LookAboveWithin ? (down < 0 ? "up" : "down")
            : $"{(down < 0 ? "up" : "down")}_{(across < 0 ? "left" : "right")}";
        PlayPart("Eye", $"eye_looking_{way}");
    }
}

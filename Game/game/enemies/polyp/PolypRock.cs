using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A rock lobbed by a Polyp: it rises, slowing, from the place on the speed curve the Polyp gave it, and falls back
/// faster and faster, drifting across all the while. Its settings carry it across and let it through terrain.
/// </summary>
[ModOverridable]
public partial class PolypRock : ValuedProjectile<PolypRockValues>
{
    /// <summary>The curve its flight up and down follows; null until it is launched.</summary>
    private SpeedCurve? _curve;

    /// <summary>Where on its curve it is, in 256ths of a mark: back toward the start as it rises, and on again as it falls.</summary>
    private int _place;

    /// <summary>Whether it has reached the top of its arc.</summary>
    private bool _falling;

    /// <summary>Its speed across, kept while it hangs at the top of its arc.</summary>
    private Pixels _across;

    /// <summary>Whether its speed across is being kept from it, for the one update it hangs.</summary>
    private bool _acrossHeld;

    /// <summary>Sets the mark of the curve its rise starts from: the further on, the higher it goes.</summary>
    /// <param name="mark">The mark, counted from the curve's start.</param>
    public virtual void StartAt(int mark) => _place = mark * SpeedCurve.PartsPerMark;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        _curve = SpeedCurve.Read(room.Content, Values.SpeedCurveFile);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        SpeedCurve curve = _curve ?? throw new InvalidOperationException("The Polyp rock is not in a room.");
        int step = Values.CurveMarks * SpeedCurve.PartsPerMark;
        // Each update it moves by two neighbouring speeds of the curve, one after the other.
        if (!_falling)
        {
            _place -= step;
            if (_place < 0)
            {
                // At the top of its arc it hangs for one update, not even drifting.
                _place = 0;
                _falling = true;
                _across = Velocity.X;
                Velocity = Velocity.WithX(Pixels.Zero);
                _acrossHeld = true;
                return;
            }

            Position -= new PixelOffset(Pixels.Zero, curve.SpeedAt(_place + SpeedCurve.PartsPerMark) + curve.SpeedAt(_place));
            return;
        }

        if (_acrossHeld)
        {
            Velocity = Velocity.WithX(_across);
            _acrossHeld = false;
        }

        _place = Math.Min(_place + step, Values.FastestFallMark * SpeedCurve.PartsPerMark);
        Position += new PixelOffset(Pixels.Zero, curve.SpeedAt(_place - SpeedCurve.PartsPerMark) + curve.SpeedAt(_place));
    }
}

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
/// What it does in the acid: sinking and rising, melting, and the acid's sound and smoke.
/// </content>
public partial class Crocomire
{
    // What it does in the acid, a step at a time.
    /// <summary>The kinds of step its data's script of the acid is made of.</summary>
    protected internal enum Acid
    {
        /// <summary>It sinks until it is as far down as it goes.</summary>
        Sink,

        /// <summary>It rests under the acid.</summary>
        Pause,

        /// <summary>It rises until it is as high as it comes.</summary>
        Rise,

        /// <summary>It stays where it is for a number of updates.</summary>
        Wait,

        /// <summary>It melts where it is, shaking from side to side.</summary>
        Melt,

        /// <summary>It makes a sound, which takes no update.</summary>
        Sound,

        /// <summary>It shows another body, further melted, which takes no update.</summary>
        Body,
    }

    /// <summary>One step of what it does in the acid. What a step's kind has no use for is nothing.</summary>
    /// <param name="Does">The kind of step.</param>
    /// <param name="Count">How many updates a wait or a melt lasts.</param>
    /// <param name="Shake">How far right a melt shakes it, in pixels.</param>
    /// <param name="ShakeHalfPeriod">How many updates a melt keeps it to one side before it shakes to the other.</param>
    /// <param name="Name">The name of the sound it makes, or of the body it shows: "whole", or one of its melting ones.</param>
    protected internal sealed record AcidStep(Acid Does, int Count, int Shake, int ShakeHalfPeriod, string Name);

    /// <summary>What it does in the acid, in order.</summary>
    private readonly List<AcidStep> _acidScript = [];

    /// <summary>For each melting body by name, the timeline it shows from each height in the room down, looked through in order.</summary>
    private readonly Dictionary<string, List<(int FromY, string Timeline)>> _meltLooks = new(StringComparer.Ordinal);

    /// <summary>The number of the step of <see cref="_acidScript"/> it is on.</summary>
    private int _acidStep;

    /// <summary>How fast it moves up or down in the acid, whichever it is doing.</summary>
    private Pixels _downSpeed;

    /// <summary>How much that speed changes by each update, which itself grows.</summary>
    private Pixels _downQuickening;

    /// <summary>How many updates until the acid is next heard burning it.</summary>
    private int _acidSoundIn = 1;

    /// <summary>How many updates until the acid next smokes about it.</summary>
    private int _acidSmokeIn = 1;

    /// <summary>The body it shows in the acid: "whole", or the name in <see cref="_meltLooks"/> of a melting one.</summary>
    private string _acidBody = "whole";

    /// <summary>How far across the room it was as the melt under way began, in pixels, which its shake is about.</summary>
    private int _meltBaseX;

    /// <summary>How many updates it has spent melting, all its melts together: its shake goes on from one to the next.</summary>
    private int _meltedFor;

    /// <summary>A quickening as a speed takes it: its whole 256ths of a pixel, with what is finer left out.</summary>
    /// <param name="quickening">The quickening, as finely as it is kept.</param>
    /// <returns>The quickening in whole 256ths of a pixel.</returns>
    protected virtual Pixels Whole256ths(Pixels quickening) => Pixels.FromParts(quickening.Whole, quickening.Fraction / 256 * 256);

    /// <summary>Moves one update of what it does in the acid.</summary>
    protected virtual void StepInAcid()
    {
        // The pieces of the bridge fall after it, one an update, each a little faster or slower by the number last drawn.
        if (_fragmentsFallen < _fragmentXs.Count)
        {
            Fire("bridge_fragment", PixelPosition.FromWhole(_fragmentXs[_fragmentsFallen++], _fragmentY),
                new PixelVelocity(Pixels.Zero, _fragmentSlowestFall + Pixels.FromNumber(Random.Last.Part(0, 6) / 256.0)));
        }

        // A sound, or a change of the body it shows, takes no update of its own.
        while (_acidScript[_acidStep].Does is Acid.Sound or Acid.Body)
        {
            AcidStep told = _acidScript[_acidStep];
            if (told.Does == Acid.Sound)
            {
                Sound(told.Name);
            }
            else
            {
                if (_acidBody == "whole" && told.Name != "whole" && _tongue is not null)
                    _tongue = new TimelinePlayer(Timelines.Get("tongue_melting"));
                _acidBody = told.Name;
            }

            if (!NextAcidStep())
                return;
        }

        AcidStep step = _acidScript[_acidStep];
        // While it is whole the acid is heard burning it as it sinks, rests under it and rises, and not as it waits.
        if (_acidBody == "whole" && step.Does is Acid.Sink or Acid.Pause or Acid.Rise && --_acidSoundIn <= 0)
        {
            _acidSoundIn = Values.AcidSoundUpdates;
            Sound(Values.AcidSound);
        }

        // The acid smokes about it as it sinks, rises and melts, by where it is before it moves.
        if (step.Does is Acid.Sink or Acid.Rise or Acid.Melt)
            SmokeAcid();
        switch (step.Does)
        {
            case Acid.Sink:
                _hitPending = false;
                if (Position.Y.Whole >= Values.SunkenY)
                {
                    NextAcidStep();
                    _downQuickening = Pixels.Zero;
                    break;
                }

                Pixels quicker = _downQuickening + Values.SinkQuickeningGrowth, most = Values.MostSinkQuickening;
                _downQuickening = quicker < most ? quicker : most;
                // Its speed takes only the whole 256ths of what quickens it, and past its fastest keeps the fastest's
                // whole pixels with its own part of a pixel, so at its fastest it climbs through that pixel and starts over.
                Pixels speed = _downSpeed + Whole256ths(_downQuickening);
                _downSpeed = speed.Whole > Values.FastestSink ? speed.WithWhole(Values.FastestSink) : speed;
                Position += new PixelOffset(Pixels.Zero, _downSpeed);
                break;

            case Acid.Pause:
                if (--_wait > 0)
                    break;
                NextAcidStep();
                _downSpeed = Pixels.FromWhole(Values.RiseStartSpeed);
                break;

            case Acid.Rise:
                // Risen, it goes on to what it does next with the speed and the quickening the rise left it: it sinks
                // again as fast as it was rising.
                if (Position.Y.Whole < Values.RisenY)
                {
                    NextAcidStep();
                    break;
                }

                Pixels slower = _downQuickening + Values.RiseSlowingGrowth, least = Values.MostRiseSlowing;
                _downQuickening = slower < least ? slower : least;
                Pixels rise = _downSpeed - Whole256ths(_downQuickening);
                _downSpeed = rise.IsNegative ? Values.RiseSpeedOnceSpent : rise;
                Position -= new PixelOffset(Pixels.Zero, _downSpeed);
                break;

            case Acid.Wait:
                if (--_wait <= 0)
                    NextAcidStep();
                break;

            case Acid.Melt:
                // It shakes as it melts: a little to the right of where the melt began through every other run of
                // updates, the first run of its first melt among them. The runs are counted on from one melt to the
                // next, and it is left where the melt's last update puts it: its first melt leaves it shifted, and
                // its second, begun from there, back where the second began.
                bool shifted = _meltedFor++ / Math.Max(1, step.ShakeHalfPeriod) % 2 == 0;
                Position = new PixelPosition(Pixels.FromWhole(_meltBaseX + (shifted ? step.Shake : 0)), Position.Y);
                if (--_wait > 0)
                    break;

                // Melted, it is at rest, whatever speed its rise left it: it sinks again from nothing, slowly at first.
                (_downSpeed, _downQuickening) = (Pixels.Zero, Values.SinkQuickeningFromRest);
                Position = new PixelPosition(Position.X, Pixels.FromWhole(Position.Y.Whole));
                NextAcidStep();
                break;
        }

        ShowMelting();
    }

    /// <summary>
    /// Each time its wait runs out the acid raises a cloud of smoke about it, by the number last drawn: up to 63 pixels
    /// to one side of it, and up to 31 above a line a little under the acid's surface.
    /// </summary>
    protected virtual void SmokeAcid()
    {
        if (--_acidSmokeIn > 0)
            return;
        _acidSmokeIn = Values.AcidSmokeUpdates;
        if (Values.AcidSmokeEffect.Length == 0)
            return;
        Liquid acid = Room.Liquid ?? throw new InvalidOperationException($"Crocomire \"{Name}\" is in the acid of a room with no liquid.");
        RandomDraw last = Random.Last;
        int across = last.Part(0, 6);
        // Smoke on the left rises a pixel further from it than its mirror on the right.
        if (last.Part(1, 1) == 0)
            across = -(across + 1);
        LeaveEffect(Values.AcidSmokeEffect, PixelPosition.FromWhole(Position.X.Whole + across, acid.Surface.Whole + Values.AcidSmokeDepth - last.Part(8, 5)));
    }

    /// <summary>Shows as much of its melting body as stands above the acid at the height it is at.</summary>
    protected virtual void ShowMelting()
    {
        if (_dying.Current is not InAcid || !_meltLooks.TryGetValue(_acidBody, out List<(int FromY, string Timeline)>? looks))
            return;
        if (Room.TellsLooks)
            Room.Shows("crocomire_melting", Position, LookFacts);
        foreach ((int fromY, string timeline) in looks)
        {
            if (Position.Y.Whole >= fromY)
            {
                Play(timeline);
                return;
            }
        }
    }

    /// <summary>
    /// Goes on to the next thing it does in the acid, and returns whether there is one; after the last, its skeleton
    /// is carried off down the river.
    /// </summary>
    /// <returns>True while there is another.</returns>
    protected virtual bool NextAcidStep()
    {
        if (++_acidStep < _acidScript.Count)
        {
            AcidStep next = _acidScript[_acidStep];
            // A rest under the acid, a wait and a melt each last their own time.
            if (next.Does == Acid.Pause)
                _wait = Values.SubmergedPause;
            else if (next.Does is Acid.Wait or Acid.Melt)
                _wait = next.Count;
            if (next.Does == Acid.Melt)
                _meltBaseX = Position.X.Whole;
            return true;
        }

        _dying.ChangeTo(new FlowingDownRiver());
        if (TensionMusic.Length > 0)
            Room.Sounds.RequestMusic(TensionMusic);
        this.Tell(BridgeLeftScreens, "open_to_top");
        this.Tell(BridgeScreens, "open_to_top");
        this.Tell(ToldOfArena, "carried_off");
        ReleaseSamusInView();
        Play("skeleton_flowing_down_river", restart: true);
        return false;
    }
}

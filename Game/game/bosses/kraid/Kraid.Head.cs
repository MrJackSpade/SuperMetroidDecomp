using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// What its head does in the fight: thinking, roaring and spitting rocks, its mouth opening to a shot and its eye glowing.
/// </content>
public partial class Kraid
{
    /// <summary>The eight speeds across that chance picks each spat rock's from.</summary>
    private readonly List<Pixels> _spitSpeeds = [];

    /// <summary>Where its mouth, head and body can be hit for each way its mouth is open; null until its values are read.</summary>
    private ColliderPoses? _headPoses;

    /// <summary>Where the rocks it spits leave it, from its place.</summary>
    private PixelOffset _spitFrom;

    /// <summary>The speed down its spat rocks start with; up, where less than nothing.</summary>
    private Pixels _spitRise;

    /// <summary>How far its mouth is open: "closed", "opening", "wider" or "open".</summary>
    private string _mouth = "closed";

    /// <summary>How many more updates its head thinks before it roars.</summary>
    private int _thinking;

    /// <summary>How many more updates its mouth stays wide open, by which it spits.</summary>
    private int _openLeft;

    /// <summary>
    /// How many times its mouth is yet to open for a charged shot at its body, the opening under way among them; none
    /// otherwise. Its arm holds still while there are any.
    /// </summary>
    private int _mouthReopens;

    /// <summary>Whether a hit in the mouth has earned the next of those openings: without one they are over as its mouth closes.</summary>
    private bool _mouthReopenMarked;

    /// <summary>Whether its head's timeline has played to its end, or has yet to be stepped.</summary>
    private bool _headOver;

    /// <summary>A hit in the mouth, harmful or not, sets its colours flashing and marks an opening yet to come.</summary>
    protected virtual void MarkMouthHit()
    {
        (_flashStep, _flashLeft, _flashShowsHurt) = (0, _hurtFlashWait, false);
        if (_mouthReopens > 0)
            _mouthReopenMarked = true;
    }

    /// <summary>Its fight: thinking, then its mouth opening, by itself to spit rocks or after its eye has glowed.</summary>
    protected virtual void StepFight()
    {
        _fight.Step();
    }

    /// <summary>It thinks before its mouth opens to spit; a shot at its body meanwhile sets its eye glowing instead.</summary>
    private sealed class FirstThinking : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (kraid._thinking > 0)
                kraid._thinking--;
            if (kraid._thinking == 0)
            {
                kraid._fight.ChangeTo(new MouthOpenAttack());
                kraid.PlayPart("Head", "head_roar", restart: true);
            }

            return kraid._fight.Current;
        }
    }

    /// <summary>It thinks for the first time at its full height, after which it roars without spitting.</summary>
    private sealed class SecondThinking : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (kraid._thinking > 0)
                kraid._thinking--;
            if (kraid._thinking == 0)
            {
                kraid._fight.ChangeTo(new MouthOpenReaction());
                kraid.PlayPart("Head", "head_roar", restart: true);
            }

            return kraid._fight.Current;
        }
    }

    /// <summary>It roars of itself, and spits rocks while its mouth is wide open.</summary>
    private sealed class MouthOpenAttack : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepHead();
            if (kraid._headOver)
            {
                kraid.BeginFirstThinking();
                kraid.CloseMouth();
                return kraid._fight.Current;
            }

            // While its mouth is wide open a rock comes out every so many updates, from the update it opens. How
            // fast it flies across is read from the second through fourth digits of the number last drawn. It is heard
            // even when no place is free in the room for the rock, as the cartridge's is.
            if (kraid._mouth == "open" && kraid._openLeft > 0 && kraid._openLeft-- % kraid.Values.SpitCadenceUpdates == 0)
            {
                kraid.Fire("spit_rock", kraid.Position + kraid._spitFrom, new PixelVelocity(kraid._spitSpeeds[kraid.Random.Last.Part(1, 3)], kraid._spitRise));
                kraid.Sound(kraid.Values.RockSound);
            }

            return kraid._fight.Current;
        }
    }

    /// <summary>It roars after its eye has glowed, and spits nothing.</summary>
    private sealed class MouthOpenReaction : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepHead();
            if (!kraid._headOver)
                return kraid._fight.Current;
            kraid._fight.ChangeTo(new FirstThinking());
            kraid.CloseMouth();
            return kraid._fight.Current;
        }
    }

    /// <summary>It was hit in the mouth with openings yet to come, and waits before its eye glows for the next.</summary>
    private sealed class WaitBeforeEyeGlow : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (--kraid._wait <= 0)
                kraid._fight.ChangeTo(new BeginEyeGlow());
            return kraid._fight.Current;
        }
    }

    /// <summary>Its eye begins to glow.</summary>
    private sealed class BeginEyeGlow : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid._fight.ChangeTo(new GlowEye());
            kraid.PlayPart("Head", "head_eye_glow", restart: true);
            kraid.GlowEyes();
            return kraid._fight.Current;
        }
    }

    /// <summary>Its eye brightens until it is at its brightest.</summary>
    private sealed class GlowEye : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.GlowEyes();
            return kraid._fight.Current;
        }
    }

    /// <summary>Its eye dims back to its own colours, and its mouth opens once it has.</summary>
    private sealed class UnglowEye : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            // Its eyes dim a step an update toward its band's colours, and it roars on the update it finds them there.
            bool dimmed = kraid.DimEyes(kraid.BandShade().Eyes);
            kraid.ShowColours();
            if (!dimmed)
                return kraid._fight.Current;
            kraid._fight.ChangeTo(new MouthOpenReaction());
            kraid.PlayPart("Head", "head_roar", restart: true);
            return kraid._fight.Current;
        }
    }

    /// <summary>It is about to grow, and its head plays on for the while before.</summary>
    private sealed class HeadBeforeGrowth : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            // The wait counts down only on an update its head's pictures do not move on: the cartridge's step of the head's
            // pictures leaves their list's address in place of Kraid's own as it takes the next entry or the end ($A7:AF32),
            // and the count after it ($A7:B92D) then counts nothing of Kraid's.
            bool over = kraid.PartIsOver("Head");
            kraid.StepHead();
            if (kraid.PartBeganStep("Head") || over != kraid.PartIsOver("Head"))
                return kraid._fight.Current;
            if (--kraid._wait <= 0)
            {
                kraid._stage.ChangeTo(new Growing());
                kraid._growth.ChangeTo(new ReleaseCamera());
            }

            return kraid._fight.Current;
        }
    }

    /// <summary>Begins a spell of thinking, and sets its spikes back at their heights.</summary>
    protected virtual void BeginFirstThinking()
    {
        _fight.ChangeTo(new FirstThinking());
        LintsPlaced++;
        _thinking = ThinkingUpdates();
    }

    /// <summary>How long it thinks: a chance number of steps from one to seven, or two when chance gives none.</summary>
    /// <returns>How many updates it thinks for.</returns>
    protected virtual int ThinkingUpdates()
    {
        int steps = Random.Last.Part(0, 3);
        return (steps == 0 ? Values.ThinkingStepsForNone : steps) * Values.ThinkingStepUpdates;
    }

    /// <summary>Closes its mouth. If it has openings yet to come and was hit in the mouth, its eye soon glows again.</summary>
    protected virtual void CloseMouth()
    {
        if (_mouthReopenMarked && _mouthReopens > 1)
        {
            _mouthReopens--;
            _fight.ChangeTo(new WaitBeforeEyeGlow());
            _wait = Values.MouthReopenWaitUpdates;
            return;
        }

        (_mouthReopens, _mouthReopenMarked) = (0, false);
    }

    /// <summary>
    /// Sets how far its mouth is open: where it can be hurt, and where its head and body turn shots away, go with it.
    /// Wide open, it stays so for <paramref name="updates"/> updates.
    /// </summary>
    /// <param name="mouth">How far it is open: "closed", "opening", "wider" or "open".</param>
    /// <param name="updates">How long it stays wide open; nothing is made of it for the other three.</param>
    protected virtual void ShowMouth(string mouth, int updates)
    {
        _mouth = mouth;
        if (mouth == "open")
            _openLeft = updates;
        (_headPoses ?? throw new InvalidOperationException("Kraid's data has not been read.")).Take(mouth);
    }

    /// <summary>Moves its head's timeline on by one update.</summary>
    protected virtual void StepHead()
    {
        if (_headOver)
            return;
        StepOwnPart("Head");
        _headOver = PartIsOver("Head");
    }
}

using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its belly's glow: its steps, where it stands, and how it moves on.
/// </content>
public partial class Torizo
{
    /// <summary>The colours its belly's glow changes as each colouring a fade runs toward shows them, by the colouring's name.</summary>
    private readonly Dictionary<string, ColourChange> _glowingBellies = new(StringComparer.Ordinal);

    /// <summary>The steps of its belly's glow, each with how many updates it shows for.</summary>
    private readonly List<(int Updates, ColourChange Colours)> _bellyGlowSteps = [];

    /// <summary>The number of the step its belly's glow goes on from after its last.</summary>
    private int _bellyGlowLoopsTo;

    /// <summary>Where its belly's glow stands, each stage of it a state of its own.</summary>
    private readonly StateMachine<Torizo> _bellyGlow;

    /// <summary>The step of its belly's glow that shows, once it has shown one.</summary>
    private int _glowStep;

    /// <summary>The updates the step of its belly's glow has left to show.</summary>
    private int _glowStepLeft;

    /// <summary>
    /// The parts its fade had moved when it first stepped over the step of the glow showing, or null for none: the glow
    /// going on to its next step starts the fade's part over it afresh.
    /// </summary>
    private int? _glowFadeFrom;

    /// <summary>
    /// Moves its belly's glow on, as the update begins and before anything of its own: once lit, its first step shows,
    /// and each step after when the one before has had its updates, round and round; on the first update it has no
    /// health it ends, and the step it was on stays shown.
    /// </summary>
    protected virtual void StepBellyGlow()
    {
        _bellyGlow.Step();
    }

    /// <summary>Its fight has not lit it.</summary>
    private sealed class Unlit : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            return torizo._bellyGlow.Current;
        }
    }

    /// <summary>Its fight lit it this update: its first step shows from the next.</summary>
    private sealed class Lit : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            torizo._bellyGlow.ChangeTo(new Glowing());
            torizo.ShowGlowStep(0);
            return torizo._bellyGlow.Current;
        }
    }

    /// <summary>It steps on, round and round.</summary>
    private sealed class Glowing : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            // Its health as the update began is gone when it has none and no hit of this turn hurt it: its death is
            // its last hurt, and nothing hits it after.
            if (torizo.Health.Current == 0 && !torizo.WasJustHurt)
            {
                torizo._bellyGlow.ChangeTo(new Out());
                return torizo._bellyGlow.Current;
            }

            if (--torizo._glowStepLeft == 0)
                torizo.ShowGlowStep(torizo._glowStep + 1 < torizo._bellyGlowSteps.Count ? torizo._glowStep + 1 : torizo._bellyGlowLoopsTo);
            return torizo._bellyGlow.Current;
        }
    }

    /// <summary>It ended as the Torizo's health ran out: the step it was on stays shown.</summary>
    private sealed class Out : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            return torizo._bellyGlow.Current;
        }
    }

    /// <summary>Shows step <paramref name="step"/> of its belly's glow for that step's updates; a fade running goes on over it afresh.</summary>
    /// <param name="step">The step's number in <see cref="_bellyGlowSteps"/>.</param>
    protected virtual void ShowGlowStep(int step)
    {
        _glowStep = step;
        _glowStepLeft = _bellyGlowSteps[step].Updates;
        _glowFadeFrom = null;
        _coloursToShow = true;
    }
}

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
/// Its colours: its colourings by name, the fade from one toward another, and what of them its visual shows.
/// </content>
public partial class Torizo
{
    /// <summary>The name its own colours are shown under.</summary>
    private const string OwnColours = nameof(Torizo);

    /// <summary>The colouring of its hurt flash, which hides its belly's glow while it shows.</summary>
    private const string WhiteColouring = "white";

    /// <summary>Its colourings by name, each a change of the colours of its pictures.</summary>
    private readonly Dictionary<string, ColourChange> _colourings = new(StringComparer.Ordinal);

    /// <summary>The colouring last shown whole: the one it starts in, one its hurt shows, or one a fade reached.</summary>
    private ColourChange _settled = ColourChange.None;

    /// <summary>
    /// The colouring its fade runs toward, by name: the one it starts in until a timeline names another, so a fade
    /// before then runs toward the colours shown.
    /// </summary>
    private string _fadeGoal = "";

    /// <summary>How many parts of the way its fade has moved from <see cref="_settled"/>; null while none runs.</summary>
    private int? _fadeMoved;

    /// <summary>Whether its colours have changed since they were last shown.</summary>
    private bool _coloursToShow;

    /// <summary>
    /// Shows <paramref name="colouring"/> at once: a fade running goes on from it on its next step, and its belly's
    /// glow shows over it unless it is the white of its flash.
    /// </summary>
    /// <param name="colouring">The change of its pictures' colours.</param>
    protected virtual void ShowColouring(ColourChange colouring)
    {
        _settled = colouring;
        _fadeMoved = null;
        _glowFadeFrom = null;
        _coloursToShow = true;
        ShowColours();
    }

    /// <summary>Names the colouring its fade runs toward; unless one has moved already, the fade starts from the colours shown.</summary>
    /// <param name="colouring">The colouring's name in its data.</param>
    protected virtual void FadeToward(string colouring)
    {
        if (_fadeMoved is not > 0)
        {
            _fadeMoved = null;
            _glowFadeFrom = null;
        }

        _fadeGoal = colouring;
        _coloursToShow = true;
        ShowColours();
    }

    /// <summary>
    /// Takes a step of its fade by the count every gradual fade shares, which his waking leaves at one. The step the
    /// count completes a fade on leaves it in the colouring faded toward, or in a colouring its hurt showed since its
    /// last step; on any other, its first step shows the colours it starts from and each one after moves a part more.
    /// </summary>
    protected virtual void StepFade()
    {
        if (_fadeCount.TakeStep(Values.SharedFadeLastStep))
        {
            if (_fadeMoved is not null)
                _settled = Colouring(_fadeGoal);
            _fadeMoved = null;
            _glowFadeFrom = null;
        }
        else
        {
            int movedBefore = _fadeMoved ?? 0;
            _fadeMoved = _fadeMoved is { } moved ? Math.Min(moved + 1, Values.SharedFadeLastStep) : 0;
            if (_bellyGlow.Current is Glowing or Out)
                _glowFadeFrom ??= movedBefore;
        }

        _coloursToShow = true;
        ShowColours();
    }

    /// <summary>Shows its colours on its visual, once they have changed and it shows a picture to change them on.</summary>
    [ModName("show_own_colours")]
    protected virtual void ShowColours()
    {
        if (!_coloursToShow || Visual is not { } visual || visual.Picture.Length == 0)
            return;
        visual.Recolour(OwnColours, ColoursOn(visual));
        _coloursToShow = false;
    }

    /// <summary>
    /// The colours it shows on <paramref name="visual"/> now: its colouring, or its fade's part of the way from it to the
    /// colouring faded toward; and over that, but for the white of its flash, its belly's glow, which a moving fade
    /// takes toward the glowing colours of the colouring faded toward, from the step of the glow showing, by the parts
    /// the fade has moved since it first stepped over that step.
    /// </summary>
    /// <param name="visual">What draws it, by whose picture the changes are worked out.</param>
    /// <returns>The colours, each with what it is shown as.</returns>
    protected virtual IReadOnlyList<ColourSwap> ColoursOn(IRecoloured visual)
    {
        ColourChange? goal = _fadeMoved is > 0 ? Colouring(_fadeGoal) : null;
        IReadOnlyList<ColourSwap> shown = goal is null
            ? _settled.On(visual)
            : CartridgeColours.PartWay(_settled.On(visual), goal.On(visual), _fadeMoved!.Value, Values.SharedFadeLastStep);
        if (_bellyGlow.Current is not (Glowing or Out) || ReferenceEquals(_settled, Colouring(WhiteColouring)))
            return shown;
        IReadOnlyList<ColourSwap> glowing = CartridgeColours.LaidOver(shown, _bellyGlowSteps[_glowStep].Colours.On(visual));
        if (goal is null)
            return glowing;
        ColourChange glowingGoal = _glowingBellies.TryGetValue(_fadeGoal, out ColourChange? belly)
            ? belly
            : throw new InvalidOperationException($"The Torizo \"{Name}\" has no glowing belly for the colouring \"{_fadeGoal}\".");
        (int moved, int parts) = _glowFadeFrom is not { } overGlowFrom ? (0, Values.SharedFadeLastStep)
            : Values.SharedFadeLastStep == overGlowFrom ? (1, 1)
            : (_fadeMoved!.Value - overGlowFrom, Values.SharedFadeLastStep - overGlowFrom);
        return CartridgeColours.PartWay(glowing, CartridgeColours.LaidOver(shown, glowingGoal.On(visual)), moved, parts);
    }

    /// <summary>The colouring it shows between the white of its hurt flash.</summary>
    /// <returns>The change of colours.</returns>
    protected abstract ColourChange ColouringBetweenFlashes();

    /// <summary>The colouring of a name from its data.</summary>
    /// <param name="name">The name; one its data does not have throws.</param>
    /// <returns>The change of colours.</returns>
    protected virtual ColourChange Colouring(string name) => _colourings.TryGetValue(name, out ColourChange? colouring)
        ? colouring
        : throw new InvalidOperationException($"The Torizo \"{Name}\" has no colouring named \"{name}\".");
}

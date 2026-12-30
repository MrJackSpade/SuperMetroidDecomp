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
/// The colours of its body, head and parts by its health, the flash of a hit in the mouth, and its eyes' glowing and dimming.
/// </content>
public partial class Kraid
{
    /// <summary>The colour of one of its eyes, as the steps of each channel.</summary>
    /// <param name="Red">Its red, as the number of a step of <see cref="_channelSteps"/>, none the darkest.</param>
    /// <param name="Green">Its green, counted the same way.</param>
    /// <param name="Blue">Its blue, counted the same way, which its glow leaves as it is.</param>
    protected internal readonly record struct EyeColour(int Red, int Green, int Blue);

    /// <summary>The name its eyes' colours are shown under.</summary>
    private const string EyeColours = "KraidEyes";

    /// <summary>The name the colours of its body, head and parts are shown under.</summary>
    private const string OwnColours = "KraidColours";

    /// <summary>Most health first, the colours of its body and head and of its parts at each least health, and of its eyes there.</summary>
    private readonly HealthBands<(ColourChange Body, ColourChange Parts, EyeColour[] Eyes)> _healthShades = new();

    /// <summary>The colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies.</summary>
    private ColourChange _hurtBody = ColourChange.None, _hurtParts = ColourChange.None, _deathColours = ColourChange.None;

    /// <summary>The colours its body and head, and its parts, show while it lives.</summary>
    private ColourChange _bodyColours = ColourChange.None, _partColours = ColourChange.None;

    /// <summary>For each of its visuals, the colours last shown on it.</summary>
    private readonly Dictionary<ActorVisual, ColourChange> _shownColours = [];

    /// <summary>The values a channel of its eyes' colours goes through as they glow and dim, of 255, darkest first.</summary>
    private readonly List<int> _channelSteps = [];

    /// <summary>The colours its pictures have its eyes in, one for each eye, which its eyes' colours are shown in place of.</summary>
    private EyeColour[] _picturedEyes = [];

    /// <summary>The colour of each eye in the flash of a hit in the mouth.</summary>
    private EyeColour[] _hurtEyes = [];

    /// <summary>The colour each eye shows now.</summary>
    private EyeColour[] _eyes = [];

    /// <summary>The steps of the flash a hit in the mouth sets off: whether each shows its hurt colours, and for how many updates.</summary>
    private readonly List<(bool Hurt, int Updates)> _hurtFlash = [];

    /// <summary>How many updates pass between a hit in the mouth and the first step of its flash.</summary>
    private int _hurtFlashWait;

    /// <summary>The number of the flash's step that comes next; -1 while it does not flash.</summary>
    private int _flashStep = -1;

    /// <summary>How many updates are left before that step.</summary>
    private int _flashLeft;

    /// <summary>Whether the flash's step under way shows its hurt colours.</summary>
    private bool _flashShowsHurt;

    /// <summary>
    /// Its eye's glow: its head plays on and each eye's red and green brighten a step, and once every one is at its
    /// brightest its eyes begin to dim.
    /// </summary>
    protected virtual void GlowEyes()
    {
        StepHead();
        int brightest = _channelSteps.Count - 1;
        for (int eye = 0; eye < _eyes.Length; eye++)
            _eyes[eye] = _eyes[eye] with { Red = Math.Min(_eyes[eye].Red + 1, brightest), Green = Math.Min(_eyes[eye].Green + 1, brightest) };
        if (_eyes.All(eye => eye.Red == brightest && eye.Green == brightest))
            _fight.ChangeTo(new UnglowEye());
        ShowColours();
    }

    /// <summary>
    /// Dims each eye's red and green a step toward <paramref name="band"/>'s where they differ, one at none going round
    /// to the brightest. Returns whether its eyes' red and green were already the band's.
    /// </summary>
    /// <param name="band">The colour of each eye at the health it has, which they dim to.</param>
    /// <returns>True once they are all as that band has them.</returns>
    protected virtual bool DimEyes(EyeColour[] band)
    {
        int brightest = _channelSteps.Count - 1;
        int Dimmed(int step, int to) => step == to ? step : step == 0 ? brightest : step - 1;
        bool wereBand = true;
        for (int eye = 0; eye < _eyes.Length; eye++)
        {
            EyeColour shown = _eyes[eye];
            wereBand &= shown.Red == band[eye].Red && shown.Green == band[eye].Green;
            _eyes[eye] = shown with { Red = Dimmed(shown.Red, band[eye].Red), Green = Dimmed(shown.Green, band[eye].Green) };
        }

        return wereBand;
    }

    /// <summary>
    /// Shows the colours it is in on its body, head, arm and foot at once, and its parts' on the spikes and nails of
    /// its room; over its body's and head's, its eyes' colours, save as it dies. A change is worked out for a visual
    /// by the pictures it shows, so one that shows none yet is shown it once it does.
    /// </summary>
    [ModName("show_own_colours")]
    protected virtual void ShowColours()
    {
        ColourChange body = IsFinished ? _deathColours : _bodyColours;
        bool eyesShown = !IsFinished;
        foreach (ActorVisual visual in new[] { Visual, GetNodeOrNull<ActorVisual>("Head") }.OfType<ActorVisual>())
        {
            if (visual.Picture.Length == 0)
                continue;
            ShowOn(visual, body);
            // Its eyes' colours are asked for after its body's, and so are shown over them.
            visual.Recolour(EyeColours, eyesShown ? EyeSwaps(body.On(visual)) : []);
        }

        foreach (string part in new[] { "Arm", "Foot" })
        {
            if (GetNodeOrNull<ActorVisual>(part) is { } visual && visual.Picture.Length > 0)
                ShowOn(visual, _partColours);
        }

        foreach (IKraidPart part in GroupMembers.OfType<IKraidPart>())
            part.ShowColours(_partColours);
    }

    /// <summary>Shows its parts' colours on a nail of its room made since its turn, so that it never shows its own.</summary>
    /// <param name="nail">The nail, which asks this as it first comes out.</param>
    public virtual void ShowPartColoursOn(KraidNail nail)
    {
        ArgumentNullException.ThrowIfNull(nail);
        nail.ShowColours(_partColours);
    }

    /// <summary>Shows a change of colours on one of its visuals, in place of the one shown there before.</summary>
    /// <param name="visual">The visual, which must show a picture by now.</param>
    /// <param name="colours">The change; nothing is done where it is the one last shown there.</param>
    protected virtual void ShowOn(ActorVisual visual, ColourChange colours)
    {
        if (_shownColours.TryGetValue(visual, out ColourChange? shown) && ReferenceEquals(shown, colours))
            return;
        colours.ShowOn(visual, OwnColours);
        _shownColours[visual] = colours;
    }

    /// <summary>
    /// Its eyes' colours as swaps over <paramref name="shown"/>, the colours its body's change shows on a visual: every
    /// colour that change shows as one its eyes are pictured in, and that colour itself where the change leaves it, is
    /// shown as that eye is now.
    /// </summary>
    /// <param name="shown">The colours its body's change shows in place of others on the visual.</param>
    /// <returns>The swaps, one for each colour of its eyes.</returns>
    protected virtual ColourSwap[] EyeSwaps(IReadOnlyList<ColourSwap> shown)
    {
        static bool Same(Color one, Color other) => one.R8 == other.R8 && one.G8 == other.G8 && one.B8 == other.B8;
        var swaps = new List<ColourSwap>();
        for (int eye = 0; eye < _eyes.Length; eye++)
        {
            Color pictured = ColourOf(_picturedEyes[eye]), now = ColourOf(_eyes[eye]);
            foreach (ColourSwap swap in shown)
            {
                if (Same(swap.To, pictured))
                    swaps.Add(new ColourSwap(swap.From, now, swap.Region));
            }

            if (!shown.Any(swap => Same(swap.From, pictured)))
                swaps.Add(new ColourSwap(pictured, now));
        }

        return [.. swaps];
    }

    /// <summary>
    /// The colour each of its eyes is pictured in and the one it shows now, for the glow of its eyes (<see cref="KraidEyeGlow"/>, #3999); none as it dies, when its eyes take its body's colours. Presentation alone.
    /// </summary>
    internal virtual IReadOnlyList<(Color Pictured, Color Now)> EyesShown =>
        IsFinished ? [] : [.. _picturedEyes.Select((pictured, eye) => (ColourOf(pictured), ColourOf(_eyes[eye])))];

    /// <summary>A colour of its eyes as it is shown.</summary>
    /// <param name="eye">The colour, by the steps of its channels.</param>
    /// <returns>The colour, as a picture has one.</returns>
    protected virtual Color ColourOf(EyeColour eye) =>
        Color.Color8((byte)_channelSteps[eye.Red], (byte)_channelSteps[eye.Green], (byte)_channelSteps[eye.Blue]);

    /// <summary>The colours of his eyes <paramref name="given"/> under <paramref name="name"/>; at least one.</summary>
    /// <param name="given">The colours as its data writes them, one for each eye.</param>
    /// <param name="name">The name they have in its data, for the error where there are none.</param>
    /// <returns>The colours, in the order given.</returns>
    protected virtual EyeColour[] ReadEyes(List<string> given, string name)
    {
        EyeColour[] eyes = [.. given.Select(ReadEye)];
        return eyes.Length > 0 ? eyes : throw new InvalidDataException($"Kraid must be given the colours of his eyes in \"{name}\".");
    }

    /// <summary>The colour of an eye <paramref name="text"/> names, by the steps of a channel of colour.</summary>
    /// <param name="text">Six hexadecimal digits, red, green and blue, each of which must be one of the channel's steps.</param>
    /// <returns>The colour, by its steps.</returns>
    protected virtual EyeColour ReadEye(string text)
    {
        if (text.Length != 6 || !text.All(Uri.IsHexDigit))
            throw new InvalidDataException($"Kraid's data names the eye colour \"{text}\", which is not six hexadecimal digits.");
        int Step(string channel)
        {
            int value = Convert.ToInt32(channel, 16);
            int step = _channelSteps.IndexOf(value);
            return step >= 0 ? step : throw new InvalidDataException($"Kraid's data names the eye colour \"{text}\", one of whose channels, {value}, is none of the steps of a channel.");
        }

        return new EyeColour(Step(text[..2]), Step(text[2..4]), Step(text[4..]));
    }

    /// <summary>The colours of its body and head and of its parts as hurt as it is, and the colours of its eyes there.</summary>
    /// <returns>The change of its body's colours, that of its parts', and its eyes' colours.</returns>
    protected virtual (ColourChange Body, ColourChange Parts, EyeColour[] Eyes) BandShade() => _healthShades.At(Health.Current);

    /// <summary>
    /// Moves the flash of a hit in the mouth on, and shows its hurt colours while the flash says so and the colours of
    /// its band as hurt as it is otherwise. Each time the flash shows other colours its eyes take that set's colours at
    /// once, as they do on every update once its health is gone.
    /// </summary>
    protected virtual void StepColours()
    {
        if (Health.IsEmpty)
        {
            // Dying, it flashes no more.
            (_flashStep, _flashShowsHurt) = (-1, false);
            _eyes = [.. BandShade().Eyes];
        }
        else if (_flashStep >= 0 && --_flashLeft <= 0)
        {
            if (_flashStep < _hurtFlash.Count)
                (_flashShowsHurt, _flashLeft) = _hurtFlash[_flashStep++];
            else
                (_flashStep, _flashShowsHurt) = (-1, false);
            _eyes = [.. _flashShowsHurt ? _hurtEyes : BandShade().Eyes];
        }

        (_bodyColours, _partColours) = _flashShowsHurt ? (_hurtBody, _hurtParts) : (BandShade().Body, BandShade().Parts);
        ShowColours();
    }
}

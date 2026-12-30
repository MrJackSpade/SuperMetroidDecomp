using Engine.World.Effects;
using Engine.Content;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The fireballs and flames: a Fune's or a Namihe's fireball, Ridley's, a flame of Phantoon's and the fire of Mother Brain's hand.
/// </content>
public sealed partial class SpitInDepth
{
    /// <summary>
    /// The make of a fireball at its full size, in game pixels: how far ahead of its picture's middle its head lies, its
    /// core's radius and its shell's, how wide its halo is, its eye's iris and pupil (their radii, and where the pupil
    /// lies from the iris's middle, across and up), and how its tail of flame is stretched along it and across it.
    /// </summary>
    /// <param name="HeadAhead">How far ahead of the picture's middle its head's middle lies, the way it goes.</param>
    /// <param name="Core">Its core's radius.</param>
    /// <param name="Shell">Its shell's radius.</param>
    /// <param name="Halo">How far across its halo is.</param>
    /// <param name="Iris">Its iris's radius, shown for a flame of Phantoon's alone.</param>
    /// <param name="Pupil">Its pupil's radius, shown likewise.</param>
    /// <param name="PupilAt">Where the pupil lies from the iris's middle, across and up.</param>
    /// <param name="TailAlong">How many times its own length its tail of flame is stretched to.</param>
    /// <param name="TailAcross">How many times its own height it is stretched to across that.</param>
    private sealed record Shape(float HeadAhead, float Core, float Shell, float Halo, float Iris, float Pupil, Vector2 PupilAt, float TailAlong, float TailAcross);

    /// <summary>The Fune's and Ridley's fireballs, and the hand's.</summary>
    private static readonly Shape FireballShape = new(2.5f, 3f, 4.4f, 18, 1.9f, 0.7f, new Vector2(-0.7f, 0.7f), 1, 1);

    /// <summary>
    /// A flame of Phantoon's, as its burning picture is drawn on the cartridge (#4682): its head the picture's ball, 16
    /// across, its middle 8 below the picture's; its eye the dark middle of the picture's ring, 4 across inside the ring's
    /// 8, the ring itself the bright head about it, and its glint, 2 across, 2 left of the eye's middle and 1 above; its
    /// tips at the picture's top, 24 above the ball's middle. Its core keeps the fireball's share of its shell, and its
    /// halo grows with its shell.
    /// </summary>
    private static readonly Shape FlameShape = new(8, 8 * 3f / 4.4f, 8, 18 * 8 / 4.4f, 2, 1, new Vector2(-2, 1),
        24 / (FlameLength - FlameHead), 16 / FlameHeight);

    /// <summary>
    /// The fireball: its core and shell at its head, its tail of flame behind it, away from the way it goes
    /// (<paramref name="going"/>, in the room, down the screen positive), all of it <paramref name="size"/> times its full
    /// size; how bright its light is.
    /// </summary>
    /// <param name="colours">The colours it is shown in.</param>
    /// <param name="flicker">How much larger or smaller than its own size its shell is for this frame, about 1.</param>
    /// <param name="going">The way it goes, a unit long.</param>
    /// <param name="size">How many times its full size it is.</param>
    /// <param name="shape">Its make at its full size.</param>
    private float ShowFireball(Colours colours, float flicker, Vector2 going, float size, Shape shape)
    {
        // In the scene up is positive: the room's way down is the scene's way down.
        var way = new Vector3(going.X, -going.Y, 0);
        Vector3 head = way * shape.HeadAhead * size + new Vector3(0, 0, 2);
        _core.Visible = true;
        _core.Mesh = Sphere(shape.Core * size);
        _core.Position = head;
        Paint(_core, Shown(colours.Hot, CoreShows));
        _shell.Visible = true;
        _shell.Mesh = Sphere(shape.Shell * flicker * size);
        _shell.Position = head;
        Tint(_shell, colours.Mid with { A = ShellShows });
        _ring.Visible = false;
        _halo.Scale = new Vector3(shape.Halo * size, shape.Halo * size, 1);
        Tint(_halo, colours.Mid with { A = HaloShows });
        // A flame of Phantoon's looks out of its head: its iris before its core, its pupil before its iris.
        bool eyed = _kind == Kind.Flame;
        (_iris.Visible, _pupil.Visible) = (eyed, eyed);
        if (eyed)
        {
            _iris.Mesh = Sphere(shape.Iris * size);
            _iris.Position = head + new Vector3(0, 0, (shape.Shell - shape.Iris / 2) * size);
            Paint(_iris, Shown(colours.Deep, IrisShows));
            _pupil.Mesh = Sphere(shape.Pupil * size);
            _pupil.Position = head + new Vector3(shape.PupilAt.X * size, shape.PupilAt.Y * size, (shape.Shell + shape.Iris / 2) * size);
            Paint(_pupil, Shown(Colors.White, CoreShows));
        }
        // Its round head about the ball, its tip behind it: the flame drawn along its length the way it streams back,
        // turned to the way it flies, so the head is always the ball's side.
        _flame.Visible = true;
        _flame.Position = head - way * (FlameLength / 2 - FlameHead) * shape.TailAlong * size + new Vector3(0, 0, -3);
        _flame.Rotation = new Vector3(0, 0, Mathf.Atan2(-way.Y, -way.X));
        _flame.Scale = new Vector3(shape.TailAlong * size, shape.TailAcross * size, 1);
        _flameLook.SetShaderParameter(HotUniform, colours.Hot);
        _flameLook.SetShaderParameter(MidUniform, colours.Mid);
        _flameLook.SetShaderParameter(DeepUniform, colours.Deep);
        return 1;
    }

    /// <summary>The colours of the hand's fire, whatever its picture's: a white-yellow heart, a fierce red, a deep red at its edge.</summary>
    private static readonly Colours HandFireColours = new(new Color(1f, 0.93f, 0.55f), new Color(1f, 0.2f, 0.03f), new Color(0.5f, 0.02f, 0f));

    /// <summary>How rough the hand fire's heart is, in game pixels: less than its shell (<see cref="TurretRough"/>).</summary>
    private const float HandFireHeartRough = 2f;

    /// <summary>How wide a piece of the hand's fire stands at its own size (<see cref="ShowFireball"/>'s), in game pixels.</summary>
    private const float HandFireAcross = 9f;

    /// <summary>
    /// A piece of the beam from Mother Brain's hand: a ball of boiling red fire about a white-yellow heart, flames licking
    /// up from it, as large as its picture and as hot as its picture's stage (small and red as it is laid, white as it
    /// flares). How bright its light is.
    /// </summary>
    /// <param name="form">The form it shows, which says its stage; one it is not built for throws.</param>
    /// <param name="shown">The picture itself, which its size is taken from.</param>
    /// <param name="colours">The colours it is shown in.</param>
    /// <param name="flicker">How strong it flickers for this frame, about 1.</param>
    private float ShowHandFire(InDepthFormData form, Texture2D shown, Colours colours, float flicker)
    {
        if (form.Stage is not { } at || !_told.HandFireStages.TryGetValue(at, out InDepthHandFireStageData? stage))
            throw new InvalidOperationException($"The hand's fire shows a form of no stage it is built for: \"{form.Stage}\".");
        float heat = (float)stage.Heat;
        float size = Math.Max(0.5f, ExtentOf(shown).X / HandFireAcross);
        // Its flames rise from it: the ball below, their tips above.
        ShowFireball(colours, flicker, Vector2.Down, size, FireballShape);
        _core.Position = Vector3.Zero;
        _shell.Position = Vector3.Zero;
        _flame.Position = new Vector3(0, (FlameLength / 2 - FlameHead) * size * 0.6f, -3);
        _flame.Scale = new Vector3(size * 0.6f, size * 0.8f, 1);
        Paint(_core, Shown(colours.Hot.Lerp(Colors.White, Math.Max(0, heat - 0.8f)), Math.Min(1f, CoreShows * (0.6f + heat))));
        Tint(_shell, Shown(colours.Mid, 0.6f + 0.5f * heat) with { A = ShellShows * 2.2f });
        _halo.Scale = new Vector3(16 * size, 16 * size, 1);
        Tint(_halo, colours.Mid with { A = HaloShows * (0.8f + 0.6f * heat) });
        return 0.8f * heat;
    }
}

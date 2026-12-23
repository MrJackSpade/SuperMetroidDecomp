using Engine.Actors;
using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Looks;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The look of Samus's weapons of the project's mod Explosions (<c>Mods/explosions</c>, #5267's WeaponPixels, #5311): the glow about her
/// beam shots and the light about the flare of her charge, drawn about their own pictures in place of the game's 3D shot and flare;
/// with the 3D effects off, or the mod off, nothing of it.
/// </summary>
public sealed class ExplosionsWeaponsChecks
{
    /// <summary>The name the look of the weapons is made under in a room, from its file's path in the mod.</summary>
    private const string Weapons = "looks_weapons_look_json";

    /// <summary>
    /// With the mod on, her beam shot shows its own picture and no 3D body, with a glow in its most vivid colour whose two
    /// halves of a checkerboard change places each update; with SOFT FLASHES on both halves stay on. Once the shot is gone
    /// nothing is drawn.
    /// </summary>
    [Check]
    public void HerBeamShotShowsItsPictureAndGlowsAboutItInItsColourTheCheckerSwappingEachUpdate()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        (Projectile shot, ShotsInDepth depth) = ShotsInDepthLookChecks.FireAndDraw(play);
        LookPen pen = PenOf(play, "shots");
        Expect.Equal(RoomDepth.Tiles, pen.ZIndex);
        for (int update = 0; update < 6; update++)
        {
            Expect.Equal(Colors.White, ShotsInDepthLookChecks.PictureOf(shot).Modulate);
            Expect.Equal(0, ShotsInDepthLookChecks.BodiesShown(depth));
            Expect.True(((Node)shot).GetNodeOrNull("VisualInPlaceGlow") is SurfaceEmission, "its picture gives off its light");
            Glows(play, pen, shot);
            bool even = play.Session.PlayedUpdates % 2 == 0;
            var shader = (ShaderMaterial)pen.Material;
            Expect.Equal(even ? 1f : 0f, (float)shader.GetShaderParameter("strong_odd"));
            Expect.Equal(even ? 0f : 1f, (float)shader.GetShaderParameter("faint_odd"));
            play.Run(1);
            play.Session.DrawLooks();
        }

        Soften(play);
        for (int update = 0; update < 2; update++)
        {
            play.Run(1);
            play.Session.DrawLooks();
            Expect.Equal(1f, (float)((ShaderMaterial)pen.Material).GetShaderParameter("strong_odd"));
            Expect.Equal(1f, (float)((ShaderMaterial)pen.Material).GetShaderParameter("faint_odd"));
        }

        // Once the shot is gone nothing is drawn of it.
        for (int update = 0; update < 300 && GodotObject.IsInstanceValid(shot); update++)
            play.Run(1);
        play.Run(1);
        play.Session.DrawLooks();
        Expect.Equal(0, DrawnOf(pen).Length);
    }

    /// <summary>
    /// With the mod on and her beam held charged, the flare shows its own picture inside a light in its most vivid colour, whose
    /// radius goes between 11 and 13 pixels every four updates, and two glints of one pixel go round it opposite each other. Let
    /// go, nothing is drawn.
    /// </summary>
    [Check]
    public void HerChargesFlareShowsItsPicturesRingedByALightThatPulsesAndTwoGlints()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        ActorVisual flare = ShotsInDepthLookChecks.ChargeGlowOf(play);
        LookPen pen = PenOf(play, "flare");
        Expect.Equal(RoomDepth.JustBehindPlayer, pen.ZIndex);
        var sizes = new HashSet<float>();
        for (int update = 0; update < 24; update++)
        {
            Expect.Equal(Colors.White, flare.Modulate);
            object[] drawn = DrawnOf(pen);
            Expect.Equal(3, drawn.Length);
            Vector2 middle = play.Session.Player.GetParent<Room>().ToLocal(flare.ToGlobal(flare.ShownMiddle)).Floor();
            long now = play.Session.PlayedUpdates, pulse = now / 4;
            var shader = (ShaderMaterial)pen.Material;
            Expect.Equal(new Rect2(middle - new Vector2(17, 17), new Vector2(35, 35)), RectOf(drawn[0]));
            Expect.Equal(middle, (Vector2)shader.GetShaderParameter("middle"));
            Expect.Equal(pulse % 2 == 0 ? 11f : 13f, (float)shader.GetShaderParameter("radius"));
            Expect.Equal(pulse % 2 == 0 ? 1f : 0f, (float)shader.GetShaderParameter("odd"));
            sizes.Add((float)shader.GetShaderParameter("radius"));
            Color own = Vivid(flare.ShownPicture!);
            Expect.True((own with { A = 0 }).IsEqualApprox(ColourOf(drawn[0])), $"its light is {ColourOf(drawn[0])}, not {own}");
            for (int glint = 0; glint < 2; glint++)
            {
                double angle = now / 3 * Math.PI / 4 + glint * Math.PI;
                Expect.Equal(new Rect2((float)Math.Floor(middle.X + Math.Cos(angle) * 15), (float)Math.Floor(middle.Y + Math.Sin(angle) * 15 * 0.8), 1, 1), RectOf(drawn[1 + glint]));
                Expect.True((now / 2 % 2 == 1 ? Colors.White : own).IsEqualApprox(ColourOf(drawn[1 + glint])), $"a glint is {ColourOf(drawn[1 + glint])}");
            }

            play.Session.Step(new Engine.Input.GameInput([Engine.Input.GameAction.Attack], []));
            play.Session.DrawLooks();
        }

        Expect.Equal(2, sizes.Count);
        play.Run(3);
        play.Session.DrawLooks();
        Expect.Equal(0, DrawnOf(pen).Length);
    }

    /// <summary>
    /// With the mod on and the 3D effects off, the glow's pen is hidden and draws nothing about a beam shot; with no mod the game's
    /// 3D shot is drawn, and there is no pen of any look in the room.
    /// </summary>
    [Check]
    public void WithThe3DEffectsOffOrTheModOffNothingOfItIsDrawn()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions")))
        {
            play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
            Game.Settings.ShownSettings.Apply(play.Session);
            ShotsInDepthLookChecks.FireAndDraw(play);
            LookPen pen = PenOf(play, "shots");
            Expect.False(pen.IsVisibleInTree(), "it is not shown");
            Expect.Equal(0, DrawnOf(pen).Length);
        }

        using var off = new ModPlaying(ModPlaying.NewGame, static _ => { });
        (Projectile shot, ShotsInDepth depth) = ShotsInDepthLookChecks.FireAndDraw(off);
        Expect.True(ShotsInDepthLookChecks.BodiesShown(depth) > 0, "the game's own 3D shot is drawn");
        Expect.True(typeof(Projectile).GetField("_seen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(shot) is null, "nothing of it is made for a look");
        Expect.Equal(0, off.Session.Player.GetParent().FindChildren("*", "", recursive: true, owned: false).OfType<LookPen>().Count());
    }

    /// <summary>Its glow drawn from the picture it shows, where that lies, in the picture's most vivid colour.</summary>
    /// <param name="play">The game being played.</param>
    /// <param name="pen">The pen the glows of shots are drawn with, which must have drawn one thing.</param>
    /// <param name="shot">Her beam shot, showing a picture.</param>
    private static void Glows(ModPlaying play, LookPen pen, Projectile shot)
    {
        object drawn = DrawnOf(pen).Single();
        SeenPicture seen = shot.ShownSeen ?? throw new CheckFailedException("the shot shows a picture");
        Expect.Equal(seen.Place, (Rect2)drawn.GetType().GetProperty("To")!.GetValue(drawn)!);
        Expect.True((Texture2D)drawn.GetType().GetProperty("Picture")!.GetValue(drawn)! == seen.Shown.Texture, "drawn from the picture it shows");
        Color own = Vivid(ShotsInDepthLookChecks.PictureOf(shot).ShownPicture!), tint = (Color)drawn.GetType().GetProperty("Tint")!.GetValue(drawn)!;
        Expect.True(own.IsEqualApprox(tint), $"its glow is {tint}, not {own}");
    }

    /// <summary>A picture's most vivid colour, whole.</summary>
    /// <param name="picture">A picture as it is shown; where it carries maps beside its colours, the colours alone are read.</param>
    private static Color Vivid(Texture2D picture)
    {
        Image image = Engine.Content.ContentLibrary.PixelsOf(picture is CanvasTexture { DiffuseTexture: { } own } ? own : picture);
        return Enumerable.Range(0, image.GetHeight()).SelectMany(y => Enumerable.Range(0, image.GetWidth()).Select(x => image.GetPixel(x, y)))
            .Where(pixel => pixel.A8 >= 128).OrderByDescending(pixel => pixel.S * pixel.V).First() with { A = 1 };
    }

    /// <summary>Switches SOFT FLASHES on, as the options menu does.</summary>
    /// <param name="play">The game being played, whose settings are changed from its next update.</param>
    private static void Soften(ModPlaying play)
    {
        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { SoftFlashes = true });
        Game.Settings.ShownSettings.Apply(play.Session);
    }

    /// <summary>The pen of the look of the weapons named <paramref name="name"/>, in the room she is in.</summary>
    /// <param name="play">A game played with the mod on; the check fails where her room has no look of the weapons.</param>
    /// <param name="name">The pen's name in the look, <c>shots</c> or <c>flare</c>.</param>
    private static LookPen PenOf(ModPlaying play, string name) =>
        (play.Session.Player.GetParent().FindChild(Weapons, recursive: true, owned: false) ?? throw new CheckFailedException("the mod's look of the weapons is there")).GetNode<LookPen>(name);

    /// <summary>What a pen has had drawn with it this frame, in order, as the pen's own private records of it.</summary>
    /// <param name="pen">The pen, after the frame has been drawn.</param>
    private static object[] DrawnOf(LookPen pen) =>
        [.. ((System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!).Cast<object>()];

    /// <summary>Where a rectangle drawn with a pen lies, in the room's pixels.</summary>
    /// <param name="drawn">One of the records of <see cref="DrawnOf"/>, of a rectangle and not a picture.</param>
    private static Rect2 RectOf(object drawn) => (Rect2)drawn.GetType().GetProperty("Rect")!.GetValue(drawn)!;

    /// <summary>The colour a rectangle was drawn in with a pen.</summary>
    /// <param name="drawn">One of the records of <see cref="DrawnOf"/>, of a rectangle and not a picture.</param>
    private static Color ColourOf(object drawn) => (Color)drawn.GetType().GetProperty("Colour")!.GetValue(drawn)!;
}

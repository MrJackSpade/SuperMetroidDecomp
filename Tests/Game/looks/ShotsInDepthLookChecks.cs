using Engine.Actors;
using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Game.Effects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// Samus's shots in depth (<see cref="ShotsInDepth"/>), a look of the game's own she carries from room to room (#5311): it
/// joins the looks of the room she is in and is driven by them, drawing her beam shot in depth, its picture made clear, and
/// with 3D EFFECTS off leaving the picture to show. What it draws anew is made through the room's looks: a mod's look takes the
/// place of her shot's body by <c>load_shot_in_depth</c> and of her charge's flare by <c>load_flare_in_depth</c>, the game's
/// own then not made and the pictures showing, and has it made where it calls <c>draw_base()</c>.
/// </summary>
public sealed class ShotsInDepthLookChecks
{
    /// <summary>With no mod her beam shot's picture is clear, and a body stands for it in the scene of shots.</summary>
    [Check]
    public void WithNoModHerBeamShotIsDrawnInDepth()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        (Projectile shot, ShotsInDepth depth) = BeamShooting.FireAndDraw(play);
        Expect.Equal(0f, BeamShooting.PictureOf(shot).Modulate.A);
        Expect.True(BeamShooting.BodiesShown(depth) > 0, "the shot's body is shown in the scene of shots");
    }

    /// <summary>With the 3D effects off her beam shot's picture shows whole, and no body is shown.</summary>
    [Check]
    public void WithEffectsInDepthOffHerBeamShotShowsItsPicture()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        (Projectile shot, ShotsInDepth depth) = BeamShooting.FireAndDraw(play);
        Expect.Equal(Colors.White, BeamShooting.PictureOf(shot).Modulate);
        Expect.Equal(0, BeamShooting.BodiesShown(depth));
    }

    /// <summary>With a mod's empty <c>load_shot_in_depth</c> her beam shot's picture shows whole, and no body is shown.</summary>
    [Check]
    public void AModsLoadShotInDepthKeepsTheGamesBodyFromBeingMadeAndThePictureShows()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_shot_in_depth = function(self, shot) end }"));
        (Projectile shot, ShotsInDepth depth) = BeamShooting.FireAndDraw(play);
        Expect.Equal(Colors.White, BeamShooting.PictureOf(shot).Modulate);
        Expect.Equal(0, BeamShooting.BodiesShown(depth));
    }

    /// <summary>
    /// A mod's <c>load_shot_in_depth</c> is handed a shot with a place, and calling <c>draw_base()</c> has the game's body shown and
    /// the picture clear.
    /// </summary>
    [Check]
    public void AModsLoadShotInDepthThatCallsDrawBaseHasTheGamesBodyMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_shot_in_depth = function(self, shot)
                local x, y = shot:position()
                if x == nil then error("the shot has no place") end
                self:draw_base()
            end }
            """));
        (Projectile shot, ShotsInDepth depth) = BeamShooting.FireAndDraw(play);
        Expect.Equal(0f, BeamShooting.PictureOf(shot).Modulate.A);
        Expect.True(BeamShooting.BodiesShown(depth) > 0, "the game's body is made, the next one down");
    }

    /// <summary>With no mod the picture of her charge's glow is made clear, as it is where the flare is drawn in depth.</summary>
    [Check]
    public void WithNoModHerChargesFlareIsDrawnInDepth()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Expect.Equal(0f, BeamShooting.ChargeGlowOf(play).Modulate.A);
    }

    /// <summary>With a mod's empty <c>load_flare_in_depth</c> the picture of her charge's glow shows whole.</summary>
    [Check]
    public void AModsLoadFlareInDepthKeepsTheGamesFlareFromBeingMadeAndItsPicturesShow()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_flare_in_depth = function(self, samus) end }"));
        Expect.Equal(Colors.White, BeamShooting.ChargeGlowOf(play).Modulate);
    }

    /// <summary>
    /// A mod's <c>load_flare_in_depth</c> is handed Samus with her body, and calling <c>draw_base()</c> has the picture of her
    /// charge's glow made clear.
    /// </summary>
    [Check]
    public void AModsLoadFlareInDepthThatCallsDrawBaseHasTheGamesFlareMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_flare_in_depth = function(self, samus)
                if samus:body() == nil then error("she has no body") end
                self:draw_base()
            end }
            """));
        Expect.Equal(0f, BeamShooting.ChargeGlowOf(play).Modulate.A);
    }

    /// <summary>
    /// The explosions and clouds that are one effect left by several things show one set of pictures (#5528), and each
    /// begins the blast of its kind, for as long as its pictures last, by the form each of its steps names (#5864).
    /// </summary>
    [Check]
    public void EachOfAnEffectsTimelinesShowsItsOnePicturesAndBeginsItsBlast()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        Rebirth.Values.Game.InDepthData told = content.Data<Rebirth.Values.Game.InDepthData>(ShotsInDepth.DataFile);
        var scene = new Node { Name = "Blasts" };
        TestRunner.Stage.AddChild(scene);
        foreach ((string folder, BlastInDepth.Kind? kind, int updates, string[] timelines) in new (string, BlastInDepth.Kind?, int, string[])[]
                 {
                     ("effects/small_explosion/", BlastInDepth.Kind.Missile, 31, ["effects/small_explosion.json", "effects/dust_small_explosion.json", "effects/enemy_death_small.json"]),
                     ("effects/dust_big_explosion/", BlastInDepth.Kind.SuperMissile, 31, ["effects/dust_big_explosion.json", "effects/enemy_death_normal.json"]),
                     ("effects/dud_shot/", BlastInDepth.Kind.Energy, 24, ["effects/dud_shot.json", "effects/dust_dud_shot_tiny_explosion.json"]),
                     ("effects/smoke/", BlastInDepth.Kind.Puff, 32, ["effects/smoke.json", "effects/dust_smoke.json"]),
                     ("effects/big_dust_cloud/", null, 0,
                         ["effects/big_dust_cloud.json", "effects/short_big_dust_cloud.json", "effects/dust_big_dust_cloud.json", "effects/dust_short_big_dust_cloud.json"]),
                     ("effects/smoke_puff/", null, 0, ["effects/smoke_puff.json", "effects/dust_small_dust_cloud.json"]),
                     ("samus/effects/dust/", null, 0,
                         ["samus/effects/dust.json", "samus/effects/lava_spray.json", "effects/dust_corpse_dust_cloud.json", "samus/shots/trails/power/sparkle_missile.json"]),
                     ("effects/dust_big_explosion/", BlastInDepth.Kind.SuperMissile, 30, ["samus/shots/super_missile_burst.json"]),
                     ("samus/shots/shared/pictures/bomb_explosion_", BlastInDepth.Kind.Bomb, 10, ["samus/shots/bomb_burst_timeline.json"]),
                     ("samus/shots/shared/pictures/bomb_explosion_", null, 0, ["effects/dust_mother_brain_rainbow_beam_explosion.json"]),
                     ("samus/effects/surface_splash/", null, 0, ["samus/effects/surface_splash.json", "effects/dust_eye_door_smoke_puff.json"]),
                 })
        {
            foreach (string file in timelines)
            {
                FrameTimeline timeline = FrameTimeline.Read(content, file);
                foreach (TimelineStep step in timeline.Steps)
                {
                    Expect.True(step.Picture.StartsWith(folder, StringComparison.Ordinal), $"{file} shows {step.Picture}");
                    Rebirth.Values.Game.InDepthBlastFormData? begun = BlastInDepth.Of(told.Forms.GetValueOrDefault(step.Form), told);
                    Expect.Equal(kind is not null, begun is not null, step.Picture);
                    BlastInDepth? blast = begun is null ? null : BlastInDepth.Begin(scene, begun, Colors.White);
                    Expect.Equal(kind, blast?.Is, step.Picture);
                    if (blast is not null)
                        Expect.Equal(updates / 60f, blast.Seconds, step.Picture);
                }
            }
        }

        // A missile's burst shows a small explosion's pictures and burns for its own shorter time.
        FrameTimeline burst = FrameTimeline.Read(content, "samus/shots/missile_burst.json");
        foreach (TimelineStep step in burst.Steps)
        {
            Expect.True(step.Picture.StartsWith("effects/small_explosion/", StringComparison.Ordinal), step.Picture);
            Expect.True(BlastInDepth.Of(told.Forms.GetValueOrDefault(step.Form), told) is not null, step.Picture);
        }

        BlastInDepth? missiles = BlastInDepth.Of(told.Forms.GetValueOrDefault(burst.Steps[0].Form), told) is { } spark ? BlastInDepth.Begin(scene, spark, Colors.White) : null;
        Expect.Equal<BlastInDepth.Kind?>(BlastInDepth.Kind.Missile, missiles?.Is);
        Expect.Equal<float?>(18 / 60f, missiles?.Seconds);
        scene.Free();
    }

    /// <summary>
    /// The death of an enemy her touch kills shows other effects' pictures and stones together (#5532), and is a cluster of
    /// fireballs flying apart on whichever of its steps it is first seen, by the form each of its steps names: its stones alone are no blast.
    /// </summary>
    [Check]
    public void TheDeathOfAnEnemyHerTouchKillsIsAClusterWhicheverPicturesItShows()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        Rebirth.Values.Game.InDepthData told = content.Data<Rebirth.Values.Game.InDepthData>(ShotsInDepth.DataFile);
        var scene = new Node { Name = "Blasts" };
        TestRunner.Stage.AddChild(scene);
        const string death = "enemy_death_samus_contact";
        foreach (TimelineStep step in FrameTimeline.Read(content, $"effects/{death}.json").Steps)
        {
            Rebirth.Values.Game.InDepthBlastFormData? begun = BlastInDepth.Of(told.Forms.GetValueOrDefault(step.Form), told);
            Expect.True(begun is not null, step.Picture);
            BlastInDepth? blast = begun is null ? null : BlastInDepth.Begin(scene, begun, Colors.White);
            Expect.Equal<BlastInDepth.Kind?>(BlastInDepth.Kind.Cluster, blast?.Is, step.Picture);
            Expect.Equal<float?>(33 / 60f, blast?.Seconds, step.Picture);
        }

        const string rock = "dust_rock_particles";
        foreach (TimelineStep step in FrameTimeline.Read(content, $"effects/{rock}.json").Steps)
            Expect.True(BlastInDepth.Of(told.Forms.GetValueOrDefault(step.Form), told) is null, step.Picture);
        scene.Free();
    }

    /// <summary>
    /// A pickup that is drawn as another thing shows that thing's picture (#5535): the energy scattered is one picture, small
    /// and big, lying in the middle of each, and is energy drawn in depth; and a Power Bomb to be taken shows the pictures of
    /// one laid, all but its flash, which are no spit and no blast; and a Missile and a Super Missile to be taken the picture of
    /// one fired straight up, all but their flash.
    /// </summary>
    [Check]
    public void APickupDrawnAsAnotherThingShowsItsPicture()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        TimelineStep small = FrameTimeline.Read(content, "pickups/small_energy_timeline.json").Steps[^1];
        TimelineStep big = FrameTimeline.Read(content, "pickups/big_energy_timeline.json").Steps[^1];
        Expect.Equal(small.Picture, big.Picture);
        Expect.Equal(small.Offset, big.Offset);
        Rebirth.Values.Game.InDepthData told = content.Data<Rebirth.Values.Game.InDepthData>(ShotsInDepth.DataFile);
        Expect.Equal<SpitInDepth.Kind?>(SpitInDepth.Kind.Energy, SpitInDepth.Of(told.Forms.GetValueOrDefault(big.Form)));

        IReadOnlyList<TimelineStep> laid = FrameTimeline.Read(content, "samus/shots/power_bomb.json").Steps;
        IReadOnlyList<TimelineStep> waiting = FrameTimeline.Read(content, "pickups/power_bomb_timeline.json").Steps;
        for (int step = 0; step < 3; step++)
        {
            Expect.Equal(laid[step].Picture, waiting[step].Picture);
            Expect.Equal(laid[step].Offset, waiting[step].Offset);
            Expect.True(BlastInDepth.Of(told.Forms.GetValueOrDefault(waiting[step].Form), told) is null, waiting[step].Picture);
            Expect.Equal<SpitInDepth.Kind?>(null, SpitInDepth.Of(told.Forms.GetValueOrDefault(waiting[step].Form)));
        }

        Expect.True(waiting[3].Picture.StartsWith("pickups/power_bomb_timeline/", StringComparison.Ordinal), waiting[3].Picture);

        // A missile to be taken shows the picture of one fired straight up, turned as that is, and shines by its map;
        // it flashes by its own. The Missile lies a pixel further right than the shot does from its place.
        foreach ((string missile, int right) in new[] { ("missile", 1), ("super_missile", 0) })
        {
            TimelineStep fired = FrameTimeline.Read(content, $"samus/shots/{missile}_up.json").Steps[0];
            IReadOnlyList<TimelineStep> lying = FrameTimeline.Read(content, $"pickups/{missile}_timeline.json").Steps;
            Expect.Equal(fired.Picture, lying[0].Picture);
            Expect.Equal(fired.Turn, lying[0].Pieces!.Single().Turn);
            Dictionary<Vector2I, Color> shot = PixelsShown(content, fired), taken = PixelsShown(content, lying[0]);
            Expect.Equal(shot.Count, taken.Count);
            Expect.True(shot.All(pixel => taken.TryGetValue(pixel.Key + new Vector2I(right, 0), out Color colour) && colour == pixel.Value), $"the pickup shows the {missile} fired");
            Expect.Equal<SpitInDepth.Kind?>(null, SpitInDepth.Of(told.Forms.GetValueOrDefault(lying[0].Form)));
            Expect.True(BlastInDepth.Of(told.Forms.GetValueOrDefault(lying[0].Form), told) is null, lying[0].Picture);

            var visual = new ActorVisual();
            visual.Bind(content);
            visual.Show(lying[0]);
            Expect.True(visual.ShownMap("shine") is not null, "the shot's picture has a map to shine by");
            Expect.True(visual.ShownMap(Pickup.FlashMap) is null, "the pickup does not flash as it shows it");
            Expect.Equal(new Vector2(8, 16), visual.ShownPicture!.GetSize());
            visual.Show(lying[1]);
            Expect.True(visual.ShownMap(Pickup.FlashMap) is not null, "the pickup flashes by its own picture's map");
            Expect.True(lying[1].Picture.StartsWith($"pickups/{missile}_timeline/", StringComparison.Ordinal), lying[1].Picture);
            visual.Free();
        }
    }

    /// <summary>Each pixel a visual draws of a step, by where it lies from the visual's place, with its colour.</summary>
    /// <param name="content">The library its pictures are read from.</param>
    /// <param name="step">The step, which shows a picture.</param>
    private static Dictionary<Vector2I, Color> PixelsShown(ContentLibrary content, TimelineStep step)
    {
        var visual = new ActorVisual();
        visual.Bind(content);
        visual.Show(step);
        Image image = ContentLibrary.PixelsOf(visual.ShownPicture!);
        Vector2I corner = visual.ShownOffset;
        visual.Free();
        var drawn = new Dictionary<Vector2I, Color>();
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (image.GetPixel(x, y) is { A8: > 0 } colour)
                    drawn[corner + new Vector2I(x, y)] = colour;
            }
        }

        return drawn;
    }

    /// <summary>A cloud of dust off a corpse shows the pictures of Samus's dust where its own drawings lay: each two pixels above the one before.</summary>
    [Check]
    public void ACorpsesDustLiesWhereItsOwnDrawingsLay()
    {
        FrameTimeline dust = FrameTimeline.Read(ContentLibrary.ForProject(), "effects/dust_corpse_dust_cloud.json");
        Expect.Equal("-4,-4 -4,-6 -4,-8 -4,-10", string.Join(" ", dust.Steps.Select(step => $"{step.Offset.X},{step.Offset.Y}")));
    }

    /// <summary>
    /// The sparks that circle her charge's glow (#5602): facing right the ones every beam has, and facing left those of her
    /// beams' own colours, the Power Beam's first orange and the Ice Beam's first blue; none of them mirrored. Each ring's
    /// picture has the middle the glow's has, with the Spazer too, whose glow's lies half a pixel left of the flare's place (#5596).
    /// </summary>
    [Check]
    public void TheSparksOfHerChargeAreInHerBeamsColoursFacingLeftAlone()
    {
        foreach ((Facing facing, string? beam, string side, string wide) in new (Facing, string?, string, string)[]
                 {
                     (Facing.Right, null, "right", "dece00"), (Facing.Left, null, "left", "ff7b31"),
                     (Facing.Right, Game.Data.Equipment.IceBeam, "right", "dece00"), (Facing.Left, Game.Data.Equipment.IceBeam, "left", "00b5ff"),
                     (Facing.Right, Game.Data.Equipment.Spazer, "right", "dece00"),
                 })
        {
            GlitchRoom room = GlitchRoom.Open("charge_sparks", 16, 16, (_, row) => row >= 12);
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 160), facing);
            Game.Samus samus = play.Samus;
            samus.Inventory.Grant(Game.Data.Equipment.ChargeBeam);
            if (beam is not null)
                samus.Inventory.Grant(beam);
            for (int update = 0; update < 20; update++)
                play.Step();
            foreach (string ring in new[] { "SlowSparks", "FastSparks" })
            {
                ActorVisual Sparks() => (samus.Flare ?? throw new InvalidOperationException("She has no flare.")).GetNode<ActorVisual>(ring);
                string wider = $"flare_spark_{side}_wide";
                for (int update = 0; update < 120 && !(Sparks().Visible && Path.GetFileNameWithoutExtension(Sparks().Picture) == wider); update++)
                    play.Step(Engine.Input.GameAction.Attack);
                Expect.True(Sparks().Visible, $"{ring} facing {side} come to {wider}");
                Expect.Equal(wider, Path.GetFileNameWithoutExtension(Sparks().Picture));
                Expect.Equal(3, FlareSparks(Sparks()).Count, $"{ring} facing {side} are one spark three times");
                Expect.Equal(samus.Flare!.GetNode<ActorVisual>("Glow").ShownMiddle, Sparks().ShownMiddle, $"{ring} facing {side} have the glow's middle");
                Expect.False(Sparks().ShownMirrored, $"{ring} facing {side} are not mirrored");
                Expect.Equal(wide, Sparks().ShownColours.Single().ToHtml(false));
            }
        }
    }

    /// <summary>Where the sparks of the ring a visual shows lie, from the flare's place: the pixels the picture drawn shows.</summary>
    /// <param name="ring">The visual that shows a ring of the flare's sparks.</param>
    private static List<Vector2I> FlareSparks(ActorVisual ring)
    {
        Image shown = ContentLibrary.PixelsOf(ring.ShownPicture ?? throw new CheckFailedException("The ring shows nothing."));
        var sparks = new List<Vector2I>();
        for (int y = 0; y < shown.GetHeight(); y++)
        {
            for (int x = 0; x < shown.GetWidth(); x++)
            {
                if (shown.GetPixel(x, y).A > 0)
                    sparks.Add(ring.ShownOffset + new Vector2I(x, y));
            }
        }

        return sparks;
    }

    /// <summary>
    /// The sparks of her charge facing right (#5596) are one set of pictures, in the folder every beam shares, and no other
    /// folder has any.
    /// </summary>
    [Check]
    public void TheSparksFacingRightAreOneSetForEveryBeam()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        var values = new SamusValues();
        values.Deserialize(content.Read("samus/samus.json", static text => text));
        ChargeFlareData flare = values.ChargeFlare ?? throw new CheckFailedException("She has no flare.");
        Expect.True(flare.Pictures.Count > 0, "the flare has pictures");
        foreach ((string beams, FlarePicturesData pictures) in flare.Pictures)
        {
            Expect.Equal("samus/shots/shared/pictures", pictures.SparksRight.Folder, $"the sparks facing right of {beams}");
            foreach (TimelinePieceData spark in flare.SlowRight.Steps.Concat(flare.FastRight.Steps).SelectMany(step => step.Pieces!))
            {
                Expect.True(content.Has($"{pictures.SparksRight.Folder}/{spark.Picture}.png"), $"{spark.Picture} is in the folder every beam shares");
                Expect.False(content.Has($"{pictures.Folder}/{spark.Picture}.png"), $"{spark.Picture} is in the folder of {beams}");
            }
        }
    }
}

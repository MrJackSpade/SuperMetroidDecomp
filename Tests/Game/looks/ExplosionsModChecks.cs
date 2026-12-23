using Engine.Actors;
using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The project's mod Explosions (<c>Mods/explosions</c>, #5267's blasts made a mod of looks, #5311): each of Samus's weapons'
/// blasts it draws in the game's place, by which function, and what it draws there, with the values the pull request gives;
/// with the mod off, the game's own blast as before.
/// </summary>
public sealed class ExplosionsModChecks
{
    /// <summary>The look of the blasts, by the name it is made under.</summary>
    private const string Blasts = "looks_blasts_look_json";

    /// <summary>How long each frame of each kind of the fire's drawn frames is held, and how many pixels square and how far risen it is, as the pull request draws them.</summary>
    private static readonly Dictionary<string, (int Size, int Rise, int[] Holds)> Kinds = new()
    {
        ["fireball"] = (56, 8, [1, 2, 2, 2, 3, 3, 3, 3, 3, 3, 3]),
        ["big"] = (76, 12, [1, 2, 2, 3, 3, 3, 3, 3, 3, 3, 3, 4]),
        ["small"] = (36, 5, [1, 2, 2, 2, 3, 3, 3, 3, 3]),
        ["smoke"] = (40, 16, [2, 2, 2, 2, 2, 2, 3, 3, 3, 3, 3, 3]),
    };

    /// <summary>What the pull request's recipes give each fiery blast: its fireballs' kind, its plumes, its canvas, its light's reach and flash, and how many of each bit it throws.</summary>
    /// <param name="Ball">The kind of its fireballs' drawn frames, a key of <see cref="Kinds"/>.</param>
    /// <param name="Plumes">How many plumes of smoke rise from it, each born three updates after the one before.</param>
    /// <param name="Width">How wide a canvas the pull request draws it on, in pixels; no check reads it.</param>
    /// <param name="Height">How high that canvas is, in pixels; no check reads it.</param>
    /// <param name="Reach">How far its light reaches from its middle, in the room's pixels.</param>
    /// <param name="Flash">For how many updates from its start its light has a flash's strength added.</param>
    /// <param name="Chips">How many burning chips it throws.</param>
    /// <param name="Sparks">How many short-lived sparks it throws.</param>
    /// <param name="Floating">How many embers float up out of it.</param>
    /// <param name="Drifting">How many longer-lived embers drift from it.</param>
    /// <param name="Wisps">How many wisps of smoke it leaves, none before its first plume.</param>
    /// <param name="RockChips">How many chips of the ground it throws when it bursts on some; none in the open air.</param>
    private sealed record Recipe(string Ball, int Plumes, int Width, int Height, float Reach, int Flash, int Chips, int Sparks, int Floating, int Drifting, int Wisps, int RockChips)
    {
        /// <summary>The update its first plume is born on.</summary>
        public int PlumesFrom { get; init; } = 10;

        /// <summary>Where each fireball is laid from its middle and how fast it flies apart; one still at its middle unless told.</summary>
        public (double X, double Y, double Vx, double Vy)[]? Balls { get; init; }
    }

    /// <summary>What a missile's burst gives: one fireball, two plumes, a light reaching 52 pixels.</summary>
    private static readonly Recipe Missile = new("fireball", 2, 128, 112, 52, 1, 8, 7, 5, 6, 4, 6);
    /// <summary>What a super missile's burst gives: the big fireball, three plumes, and about twice a missile's bits and light.</summary>
    private static readonly Recipe SuperMissile = new("big", 3, 176, 160, 100, 2, 14, 12, 10, 10, 7, 10);
    /// <summary>What the burst of Samus's morph ball bomb gives: a small fireball and no plume.</summary>
    private static readonly Recipe Bomb = new("small", 0, 96, 96, 40, 1, 3, 6, 2, 4, 2, 4);
    /// <summary>What a small explosion gives, a small enemy's death and a struck spit among them: a small fireball and one plume.</summary>
    private static readonly Recipe Small = new("small", 1, 96, 96, 36, 1, 3, 5, 3, 3, 2, 0) { PlumesFrom = 8 };
    /// <summary>What an enemy's usual death gives: a missile's burst with fewer chips and none of the ground.</summary>
    private static readonly Recipe Death = new("fireball", 2, 128, 112, 52, 1, 4, 7, 5, 6, 4, 0);
    /// <summary>What the death of an enemy her touch killed gives: four small fireballs flying apart, a corner each, and one plume.</summary>
    private static readonly Recipe Cluster = new("small", 1, 128, 112, 52, 1, 3, 8, 4, 6, 3, 0)
    {
        PlumesFrom = 8, Balls = [(-2, -2, -0.9, -0.8), (2, -2, 0.9, -0.8), (-2, 2, -0.9, 0.7), (2, 2, 0.9, 0.7)],
    };
    /// <summary>What a puff of smoke gives: no fireball, one plume from its first update, two embers and two wisps.</summary>
    private static readonly Recipe Puff = new("smoke", 1, 64, 80, 16, 0, 0, 0, 2, 0, 2, 0) { PlumesFrom = 0, Balls = [] };

    /// <summary>A missile's burst is drawn as <see cref="Missile"/> has it, frame by frame until it is done, its own picture clear.</summary>
    [Check]
    public void AMissilesBurstIsDrawnInFireInItsPlaceItsFireballAndPlumesAtTheirFramesAndItsLightAsStrongAsWhatBurns() =>
        Burns("samus/shots/missile_burst.json", Missile, effect: true);

    /// <summary>A super missile's burst is drawn as <see cref="SuperMissile"/> has it, frame by frame until it is done.</summary>
    [Check]
    public void ASuperMissilesBurstIsDrawnInBiggerFireInItsPlace() =>
        Burns("samus/shots/super_missile_burst.json", SuperMissile, effect: true);

    /// <summary>
    /// Her bomb's burst, which is a shot and not an effect, is known by the file of its kind of shot and drawn as
    /// <see cref="Bomb"/> has it.
    /// </summary>
    [Check]
    public void HerBombsBurstIsDrawnInASmallFireInItsPlaceByTheNameOfItsKindOfShotsFile() =>
        Burns("samus/shots/bomb_burst.json", Bomb, effect: false);

    /// <summary>The effect <c>small_explosion.json</c> is drawn as <see cref="Small"/> has it.</summary>
    [Check]
    public void ASmallExplosionIsDrawnInASmallFireInItsPlace() =>
        Burns("effects/small_explosion.json", Small, effect: true);

    /// <summary>The scenes' own small explosion, <c>dust_small_explosion.json</c>, is drawn as <see cref="Small"/> has it too.</summary>
    [Check]
    public void ASmallExplosionOfDustAndFireInASceneIsDrawnInASmallFireInItsPlace() =>
        Burns("effects/dust_small_explosion.json", Small, effect: true);

    /// <summary>The effect <c>smoke.json</c> is drawn as <see cref="Puff"/> has it: a plume with no fireball, lit as strongly as the plume burns.</summary>
    [Check]
    public void APuffOfSmokeIsDrawnInHotSmokeRisingInItsPlace() =>
        Burns("effects/smoke.json", Puff, effect: true);

    /// <summary>The scenes' own cloud, <c>dust_smoke.json</c>, is drawn as <see cref="Puff"/> has it too.</summary>
    [Check]
    public void ACloudOfDustAndFireInASceneIsDrawnInHotSmokeRisingInItsPlace() =>
        Burns("effects/dust_smoke.json", Puff, effect: true);

    /// <summary>
    /// A sidehopper killed by a missile before a look had seen its picture has no pixels to burst from, and its remains are
    /// drawn as <see cref="Death"/> has it.
    /// </summary>
    [Check]
    public void TheRemainsOfAnEnemysUsualDeathNotDrawnFromItsPixelsAreDrawnInAFireballAndTwoPlumes() =>
        Burns(Death, (play, room) => KillUnseen(play, room, "hopper", "enemies/sidehopper.json", new HitKind("missile")));

    /// <summary>The remains of a sidehopper a power bomb killed unseen, which are a small death's, are drawn as <see cref="Small"/> has it.</summary>
    [Check]
    public void TheRemainsOfASmallEnemysDeathNotDrawnFromItsPixelsAreDrawnInASmallFire() =>
        Burns(Small, (play, room) => KillUnseen(play, room, "hopper", "enemies/sidehopper.json", new HitKind("power_bomb")));

    /// <summary>The remains of a sidehopper her Screw Attack killed unseen are drawn as <see cref="Cluster"/> has it.</summary>
    [Check]
    public void TheRemainsOfAnEnemyHerTouchKilledNotDrawnFromItsPixelsAreDrawnInACluster() =>
        Burns(Cluster, (play, room) => KillUnseen(play, room, "hopper", "enemies/sidehopper.json", new HitKind("screw_attack")));

    /// <summary>
    /// With a death drawn from the enemy's pixels, a small explosion and smoke at its middle are drawn neither by the game nor
    /// by the mod, while a small explosion 90 pixels above it has its fire.
    /// </summary>
    [Check]
    public void ScatteredExplosionsAndSmokeAboutADeathDrawnAnewAreNotDrawnAndThoseFurtherAreAsBefore()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Died died = Kill(play, room, "hopper", "enemies/sidehopper.json");
        Body body = died.Body(margin: 24);
        Vector2I near = new(body.MiddleX, body.MiddleY), far = near + new Vector2I(0, -90);
        Effect hidden = SpawnEffect(play, room, "effects/small_explosion.json", near), smoke = SpawnEffect(play, room, "effects/smoke.json", near),
            shown = SpawnEffect(play, room, "effects/small_explosion.json", far);
        play.Session.DrawLooks();
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(hidden).Modulate.A);
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(smoke).Modulate.A);
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(shown).Modulate.A);
        List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> drawn = Drawn(PenOf(room, "fire"));
        Expect.Equal(1, drawn.Count);
        (double X, double Y) middle = MiddleOf(shown);
        Expect.Equal(new Vector2((float)Math.Floor(middle.X) - 18, (float)Math.Floor(middle.Y) - 18 - 2), drawn[0].To.Position);
    }

    /// <summary>The Plasma Beam's burst is a ring in its own colour, its light reaching 24 pixels, throwing six sparks.</summary>
    [Check]
    public void ABeamsBurstIsDrawnInARingOfItsOwnEnergyInItsPlace() =>
        Bursts("samus/shots/plasma/burst.json", reach: 24, sparks: 6);

    /// <summary>The effect of a shot that does no harm, <c>dud_shot.json</c>, is a burst whose light reaches 16 pixels, throwing three sparks.</summary>
    [Check]
    public void AShotsSparkOnWhatItCannotHurtIsASmallBurstOfItsEnergy() =>
        Bursts("effects/dud_shot.json", reach: 16, sparks: 3);

    /// <summary>An eye door's spit put on its burst's timeline is drawn as a beam's burst is, in the spit's own colour.</summary>
    [Check]
    public void AnEyeDoorsSpitBurstingOnTheRoomIsARingOfItsOwnEnergyInItsPlace() =>
        Bursts((play, room) => PlayedOn(SpawnSpit(play, room), "enemies/eye_door_spit/burst.json"), reach: 24, sparks: 6);

    /// <summary>An eye door's spit destroyed by a missile's hit is drawn as <see cref="Small"/> has it.</summary>
    [Check]
    public void AnEyeDoorsSpitStruckByAShotIsDrawnInASmallFireInItsPlace() =>
        Burns(Small, (play, room) =>
        {
            Projectile spit = SpawnSpit(play, room);
            Expect.Equal(HitResult.Destroyed, spit.TakeHit(new Hit(100, HitSide.Player, new HitKind("missile")), EntityNode.ColliderOf(spit, Engine.Collision.ColliderRole.Hurtbox)!));
            return spit;
        });

    /// <summary>
    /// Over 20 updates, with the mod on and off, an eye door's spit that has formed is drawn by the game in depth. While it
    /// forms it shows its burst's rings, which the game draws as a blast with the mod off and the mod draws with it on. With
    /// the 3D effects off its own picture is shown either way.
    /// </summary>
    [Check]
    public void AnEyeDoorsSpitInFlightIsTheGamesWithTheModOnAsWithItOff()
    {
        foreach (bool on in new[] { false, true })
        {
            using ModPlaying play = on ? new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions")) : new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
            play.Run(2);
            Projectile spit = SpawnSpit(play, room);
            int flew = 0;
            for (int update = 0; update < 20; update++)
            {
                play.Run(1);
                play.Session.DrawLooks();
                Expect.True(spit.ShownTimeline == "enemies/eye_door_spit/fired.json", "it is still flying");
                Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(spit).Modulate.A);
                // Forming, it shows its burst's own rings, which are drawn as a burst: the game's in depth, or the mod's.
                bool forms = !ShotsInDepthLookChecks.PictureOf(spit).Picture.EndsWith("_ball_whole.png", StringComparison.Ordinal);
                Expect.Equal(forms ? 0 : 1, SpitsInDepth(play));
                Expect.Equal(forms && !on ? 1 : 0, BlastsInDepth(play));
                if (forms && on)
                    Expect.Equal(1, Drawn(PenOf(room, "energy")).Count);
                flew += forms ? 0 : 1;
            }

            Expect.True(flew > 5, "it flew");

            // With the 3D effects off, its own picture, which the mod leaves shown.
            ShowIn3D(play, false);
            Expect.Equal(Colors.White, ShotsInDepthLookChecks.PictureOf(spit).Modulate);
            if (!on)
            {
                Expect.True(typeof(Projectile).GetField("_seen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(spit) is null, "nothing of it is made for a look");
                PlayedOn(spit, "enemies/eye_door_spit/burst.json");
                ShowIn3D(play, true);
                Expect.Equal(1, BlastsInDepth(play));
            }
        }
    }

    /// <summary>
    /// With no mod, a missile's burst is drawn by the game in depth with its picture clear, and by its picture alone with the 3D
    /// effects off; no look of the mod's is in the room.
    /// </summary>
    [Check]
    public void WithTheModOffABlastIsTheGamesAsBefore()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Effect burst = SpawnEffect(play, room, "samus/shots/missile_burst.json", Air(play));
        play.Session.DrawLooks();
        Expect.True(room.FindChild(Blasts, recursive: true, owned: false) is null, "no look of the mod's");
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(burst).Modulate.A);
        Expect.Equal(1, BlastsInDepth(play));

        ShowIn3D(play, false);
        Expect.Equal(Colors.White, ShotsInDepthLookChecks.PictureOf(burst).Modulate);
        Expect.Equal(0, BlastsInDepth(play));
    }

    /// <summary>
    /// With the mod on, the game draws no blast in depth for a missile's burst, and the burst's picture stays clear and its fire
    /// drawn when the 3D effects are switched off.
    /// </summary>
    [Check]
    public void WithTheModOnTheGamesBlastInDepthIsNotMadeAndThePictureStaysClearWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Effect burst = SpawnEffect(play, room, "samus/shots/missile_burst.json", Air(play));
        play.Session.DrawLooks();
        Expect.Equal(0, BlastsInDepth(play));
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(burst).Modulate.A);
        play.Run(1);
        play.Session.DrawLooks();
        Expect.Equal(0, BlastsInDepth(play));
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(burst).Modulate.A);

        ShowIn3D(play, false);
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(burst).Modulate.A);
        Expect.True(Drawn(PenOf(room, "fire")).Count > 0, "the fire is drawn with the 3D effects off");
        play.Run(1);
        play.Session.DrawLooks();
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(burst).Modulate.A);
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
    }

    /// <summary>
    /// With SOFT FLASHES on, the fire's shader is told to be steady, and a burst of energy is drawn from its picture's second
    /// row, 32 pixels down.
    /// </summary>
    [Check]
    public void WithSoftFlashesTheFiresWhiteHotIsDrawnAsTheNextShadeDownAndTheEnergysGlintInItsColour()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { SoftFlashes = true });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Run(2);
        SpawnEffect(play, room, "samus/shots/missile_burst.json", Air(play));
        SpawnEffect(play, room, "samus/shots/plasma/burst.json", Air(play) + new Vector2I(40, 0));
        play.Session.DrawLooks();
        Expect.Equal(1f, (float)((ShaderMaterial)PenOf(room, "fire").Material).GetShaderParameter("steady"));
        Expect.Equal(32f, Drawn(PenOf(room, "energy")).Single().From.Position.Y);
    }

    /// <summary>
    /// A missile's burst four pixels above the ground throws its recipe's rock chips, each in a colour the ground shows within
    /// eight pixels of the burst and then in that colour at seven tenths, living 40 to 64 updates.
    /// </summary>
    [Check]
    public void AFieryBlastOnTheGroundThrowsChipsOfTheGroundInTheColoursOfItsPixels()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/flyway.room", "ToParlor");
        play.Run(60);
        var seen = new SeenRoom(room);
        System.Reflection.MethodInfo colourAt = typeof(SeenRoom).GetMethod("ColourAt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        System.Reflection.MethodInfo solidAt = typeof(SeenRoom).GetMethod("SolidAt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;

        // Burst with its middle four pixels above the first ground below Samus's feet.
        PixelRect body = play.Session.Player.BodyRect;
        int x = body.Left + body.Width / 2, ground = body.Bottom;
        while (!(bool)solidAt.Invoke(seen, [(double)x, (double)ground])!)
        {
            ground++;
            Expect.True(ground < play.Session.Shown.RectOf(play.Session.Camera).Bottom, "there is ground below her on the display");
        }

        Effect burst = SpawnEffect(play, room, "samus/shots/missile_burst.json", new Vector2I(x, ground));
        (double X, double Y) shown = MiddleOf(burst);
        burst.Position += PixelPosition.FromWhole(x - (int)Math.Floor(shown.X), ground - 4 - (int)Math.Floor(shown.Y)) - PixelPosition.FromWhole(0, 0);
        play.Session.DrawLooks();
        (double X, double Y) middle = MiddleOf(burst);
        Expect.Equal((double)x, Math.Floor(middle.X));
        int y = (int)Math.Floor(middle.Y);
        Expect.Equal(ground - 4, y);
        var about = new HashSet<Color>();
        for (int down = y - 8; down < y + 8; down++)
        {
            for (int across = x - 8; across < x + 8; across++)
            {
                if (colourAt.Invoke(seen, [(double)across, (double)down]) is LookColour colour)
                    about.Add(new Color((float)colour.Red, (float)colour.Green, (float)colour.Blue));
            }
        }

        Expect.True(about.Count > 0, "the ground about it is drawn");
        List<(int Life, int Wait, Color[] Colours)> chips = BitsOf(room, "rock_chip");
        Expect.Equal(Missile.RockChips, chips.Count);
        foreach ((int life, int wait, Color[] colours) in chips)
        {
            Expect.True(about.Contains(colours[0]), $"a chip in {colours[0]}, a colour of the ground about it");
            Expect.Equal(new Color(colours[0].R * 0.7f, colours[0].G * 0.7f, colours[0].B * 0.7f), colours[1]);
            Expect.True(life is >= 40 and <= 64 && wait == 1, $"a chip lives {life} and waits {wait}");
        }
    }

    /// <summary>
    /// For every pixel of the view, the colour a look is told is the one in the picture of the tile there, or none where the tile
    /// has no picture or its pixel is less than half opaque; outside the room it is told none.
    /// </summary>
    [Check]
    public void ALookSeesTheColourOfEachPixelOfTheRoomsTilesAsTheirPicturesAreKept()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Terrain terrain = room.Terrain;
        var drawn = (string[][])typeof(Terrain).GetField("_drawnPicture", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(terrain)!;
        var seen = new SeenRoom(room);
        System.Reflection.MethodInfo colourAt = typeof(SeenRoom).GetMethod("ColourAt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
        int size = terrain.TileSize, coloured = 0, clear = 0;
        for (int y = view.Top; y < view.Bottom; y++)
        {
            for (int x = view.Left; x < view.Right; x++)
            {
                string picture = drawn[y / size][x / size];
                Color? wanted = null;
                if (picture.Length > 0)
                {
                    Color pixel = play.Session.Content.TileSurfaces(picture).Picture.GetPixel(x % size, y % size);
                    if (pixel.A8 >= 128)
                        wanted = new Color(pixel.R, pixel.G, pixel.B);
                }

                var told = (LookColour?)colourAt.Invoke(seen, [(double)x, (double)y]);
                Color? got = told is null ? null : new Color((float)told.Red, (float)told.Green, (float)told.Blue);
                if (got != wanted)
                    throw new CheckFailedException($"at {x}, {y} a look sees {got}, and the tile's picture is {wanted}");
                if (wanted is null)
                    clear++;
                else
                    coloured++;
            }
        }

        Expect.True(coloured > 0 && clear > 0, "the view holds pixels of tiles and pixels with none");
        Expect.True(colourAt.Invoke(seen, [-1.0, 0.0]) is null, "none outside the room");
    }

    /// <summary>
    /// A fiery blast of <paramref name="recipe"/> begun by the effect, or the shot of the kind of shot, at <paramref name="file"/>:
    /// its own picture made clear; each frame, its sheets drawn from the mod's pictures at their frames, its smoke first, where
    /// the pull request lays them; its light as strong as its fireballs burn; its bits thrown as it is first drawn; and once it is
    /// done, nothing more drawn of it.
    /// </summary>
    /// <param name="file">The timeline of an effect, or the file of a kind of shot, by its path among the game's assets.</param>
    /// <param name="recipe">What the pull request gives the blast that is to be drawn.</param>
    /// <param name="effect">Whether <paramref name="file"/> is an effect's; false for a kind of shot's.</param>
    private static void Burns(string file, Recipe recipe, bool effect) =>
        Burns(recipe, (play, room) => effect ? SpawnEffect(play, room, file, Air(play)) : SpawnShot(play, room, file, Air(play)));

    /// <summary>A fiery blast of <paramref name="recipe"/> drawn in place of what <paramref name="made"/> makes, as above.</summary>
    /// <param name="recipe">What the pull request gives the blast that is to be drawn.</param>
    /// <param name="made">Puts into the room the effect, shot or remains the blast is drawn in place of, and answers it.</param>
    private static void Burns(Recipe recipe, Func<ModPlaying, Room, Node2D> made)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Node2D thing = made(play, room);
        LookPen pen = PenOf(room, "fire");
        Expect.Equal(RoomDepth.Blasts, pen.ZIndex);
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(thing).Modulate.A);
        (double X, double Y) middle = thing switch
        {
            Effect shown => MiddleOf(shown),
            Remains remains => PlaceOf(remains),
            _ => ShotMiddleOf((Projectile)thing),
        };
        int x = (int)Math.Floor(middle.X), y = (int)Math.Floor(middle.Y);

        // Its bits, thrown as it is first drawn, as many of each kind as its recipe gives, each living as the pull request has it.
        Expect.Equal(recipe.Chips, BitsOf(room, "chip").Count);
        Expect.Equal(recipe.Sparks, BitsOf(room, "spark").Count);
        Expect.Equal(recipe.Floating, BitsOf(room, "floating_ember").Count);
        Expect.Equal(recipe.Drifting, BitsOf(room, "drifting_ember").Count);
        Expect.Equal(recipe.Wisps, BitsOf(room, "wisp").Count);
        Expect.Equal(0, BitsOf(room, "rock_chip").Count);
        Expect.True(BitsOf(room, "chip").All(bit => bit.Life is >= 60 and <= 90 && bit.Wait == 1), "the chips live 60 to 90 updates");
        Expect.True(BitsOf(room, "spark").All(bit => bit.Life is >= 12 and <= 18 && bit.Wait == 1), "the sparks live 12 to 18 updates");
        Expect.True(BitsOf(room, "floating_ember").All(bit => bit.Life is >= 26 and <= 40 && bit.Wait is >= 4 and <= 20), "the floating embers live 26 to 40 updates");
        Expect.True(BitsOf(room, "drifting_ember").All(bit => bit.Life is >= 50 and <= 90 && bit.Wait is >= 1 and <= 8), "the drifting embers live 50 to 90 updates");
        Expect.True(BitsOf(room, "wisp").All(bit => bit.Life is >= 30 and <= 50 && bit.Wait >= recipe.PlumesFrom && bit.Wait <= recipe.PlumesFrom + 14), "the wisps live 30 to 50 updates");

        long began = play.Session.PlayedUpdates;
        (int size, int rise, int[] holds) = Kinds[recipe.Ball];
        (int smokeSize, int smokeRise, int[] smokeHolds) = Kinds["smoke"];
        (double X, double Y, double Vx, double Vy)[] balls = recipe.Balls ?? [(0, 0, 0, 0)];
        var shapes = new int?[balls.Length];
        int? firstPlumeShape = null;
        int lasts = (balls.Length > 0 ? holds.Sum() : 0) + 2;
        for (int plume = 0; plume < recipe.Plumes; plume++)
            lasts = Math.Max(lasts, recipe.PlumesFrom + plume * 3 + smokeHolds.Sum() + 2);
        for (int age = 0; age <= lasts + 1; age++)
        {
            List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> drawn = Drawn(pen);
            int? frame = balls.Length > 0 ? FrameAt(holds, age) : null;
            // Its plumes born from their update on, three apart, drawn under its fireballs, the last first; its fireballs the last first.
            int[] plumes = [.. Enumerable.Range(0, recipe.Plumes).Where(plume => FrameAt(smokeHolds, age - recipe.PlumesFrom - plume * 3) is not null).Reverse()];
            Expect.Equal(plumes.Length + (frame is null ? 0 : balls.Length), drawn.Count);
            for (int at = 0; at < plumes.Length; at++)
            {
                Expect.True(drawn[at].Picture == play.Session.Content.LoadTexture("looks/blasts/smoke.png"), "its smoke is drawn first");
                Expect.Equal(new Vector2(smokeSize, smokeSize), drawn[at].From.Size);
                if (plumes[at] == 0)
                    firstPlumeShape ??= (int)(drawn[at].From.Position.Y / smokeSize);
            }

            if (frame is { } index)
            {
                for (int ball = 0; ball < balls.Length; ball++)
                {
                    (Texture2D picture, Rect2 to, Rect2 from, Color tint) = drawn[plumes.Length + balls.Length - 1 - ball];
                    Expect.True(picture == play.Session.Content.LoadTexture($"looks/blasts/{recipe.Ball}.png"), $"its fireball is drawn from {recipe.Ball}.png");
                    shapes[ball] ??= (int)(from.Position.Y / size);
                    Expect.Equal(new Rect2(index * size, shapes[ball]!.Value * size, size, size), from);
                    (double bx, double by, double vx, double vy) = balls[ball];
                    double drawnX = x + Math.Round(bx + vx * age, MidpointRounding.ToEven) - size / 2, drawnY = y + Math.Round(by + vy * age, MidpointRounding.ToEven) - size / 2 - rise / 2;
                    Expect.Equal(new Vector2((float)drawnX, (float)drawnY), to.Position);
                    Expect.Equal(Colors.White, tint);
                }
            }

            // Its light, where it burst, as strong as its fireballs burn against their hottest frames (a puff's first plume, for one
            // with none), a flash at first, flickering, held to the light's peak, warm, with shadows, shown in the air.
            int fire = 0, most = 0;
            if (balls.Length > 0)
            {
                for (int ball = 0; ball < balls.Length; ball++)
                {
                    if (shapes[ball] is not { } shape)
                        continue;
                    fire += frame is { } burning ? Burning(play, recipe.Ball, shape / 2, burning) : 0;
                    most += Enumerable.Range(0, holds.Length).Max(each => Burning(play, recipe.Ball, shape / 2, each));
                }
            }
            else if (firstPlumeShape is { } plumeShape)
            {
                fire = FrameAt(smokeHolds, age - recipe.PlumesFrom) is { } smoking ? Burning(play, "smoke", plumeShape / 2, smoking) : 0;
                most = Enumerable.Range(0, smokeHolds.Length).Max(each => Burning(play, "smoke", plumeShape / 2, each));
            }

            float flicker = (uint)((age * 7919L + 13) * 2654435761L) / (float)uint.MaxValue;
            float wanted = Math.Min(1.6f, (1.2f * fire / Math.Max(1, most) + (age < recipe.Flash ? 1.3f : 0)) * (0.88f + flicker * 0.24f));
            PointLight2D[] lights = [.. pen.GetChildren().OfType<PointLight2D>().Where(light => light.Enabled)];
            if (age <= lasts)
            {
                PointLight2D light = lights.Single();
                Expect.Equal(new Vector2(x, y), light.Position);
                Expect.True(Math.Abs(wanted * play.Session.Light.Given - light.Energy) < 0.0001f, $"its light at {light.Energy} at {age}, wanting {wanted}");
                Expect.Equal(new Color(1, 0.7f, 0.43f), light.Color);
                Expect.True(Math.Abs(recipe.Reach / (LightPictures.Round.GetWidth() / 2f) - light.TextureScale) < 0.0001f, $"its light reaches {recipe.Reach}");
                Expect.True(light.ShadowEnabled, "the room casts shadows in its light");
            }
            else
            {
                Expect.Equal(0, lights.Length);
            }

            play.Run(1);
            play.Session.DrawLooks();
            Expect.Equal(began + age + 1, play.Session.PlayedUpdates);
        }

        Expect.Equal(0, Drawn(pen).Count);
    }

    /// <summary>Where <paramref name="remains"/> lie, as a look is told it: what they burn at, whatever they show.</summary>
    /// <param name="remains">What a killed enemy left.</param>
    private static (double X, double Y) PlaceOf(Remains remains)
    {
        var place = (PixelPosition)typeof(SeenRemains).GetProperty("Position", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(remains.Seen)!;
        return (place.X.ToNumber(), place.Y.ToNumber());
    }

    /// <summary>
    /// A burst of energy begun by the effect at <paramref name="file"/>: its picture made clear, its frame drawn from the mod's
    /// picture each update in the colour its first picture shows most vividly, its light that colour turned toward white,
    /// reaching <paramref name="reach"/>, and <paramref name="sparks"/> sparks of its colours thrown; once done, nothing more.
    /// </summary>
    /// <param name="file">The effect's timeline, by its path among the game's assets.</param>
    /// <param name="reach">How far the light must reach from the burst's middle, in the room's pixels.</param>
    /// <param name="sparks">How many sparks must be thrown as it is first drawn.</param>
    private static void Bursts(string file, float reach, int sparks) =>
        Bursts((play, room) => SpawnEffect(play, room, file, Air(play)), reach, sparks);

    /// <summary>A burst of energy drawn in place of what <paramref name="made"/> makes, as above.</summary>
    /// <param name="made">Puts into the room the effect or shot the burst is drawn in place of, and answers it.</param>
    /// <param name="reach">How far the light must reach from the burst's middle, in the room's pixels.</param>
    /// <param name="sparks">How many sparks must be thrown as it is first drawn.</param>
    private static void Bursts(Func<ModPlaying, Room, Node2D> made, float reach, int sparks)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Node2D burst = made(play, room);
        LookPen pen = PenOf(room, "energy");
        Expect.Equal(RoomDepth.Blasts, pen.ZIndex);
        Color own = ShotsInDepthLookChecks.PictureOf(burst).ShownColours.MaxBy(colour => Math.Max(colour.R, Math.Max(colour.G, colour.B)) - Math.Min(colour.R, Math.Min(colour.G, colour.B)));
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(burst).Modulate.A);
        (double X, double Y) middle = burst is Effect effect ? MiddleOf(effect) : ShotMiddleOf((Projectile)burst);
        int x = (int)Math.Floor(middle.X), y = (int)Math.Floor(middle.Y);

        List<(int Life, int Wait, Color[] Colours)> thrown = BitsOf(room, "energy_spark");
        Expect.Equal(sparks, thrown.Count);
        Color[] colours = [Colors.White, own, new Color(own.R * 0.7f, own.G * 0.7f, own.B * 0.7f), new Color(own.R * 0.45f, own.G * 0.45f, own.B * 0.45f)];
        foreach ((int life, int wait, Color[] its) in thrown)
        {
            Expect.True(life == 14 && wait == 1, $"a spark lives {life} and waits {wait}");
            Expect.True(its.Length == colours.Length && its.Zip(colours).All(pair => pair.First.IsEqualApprox(pair.Second)), $"its colours are {string.Join(" ", its)}, not {string.Join(" ", colours)}");
        }

        for (int age = 0; age <= 13; age++)
        {
            List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> drawn = Drawn(pen);
            PointLight2D[] lights = [.. pen.GetChildren().OfType<PointLight2D>().Where(light => light.Enabled)];
            if (age <= 12)
            {
                (Texture2D picture, Rect2 to, Rect2 from, Color tint) = drawn.Single();
                Expect.True(picture == play.Session.Content.LoadTexture("looks/blasts/energy.png"), "drawn from the mod's frames of energy");
                Expect.Equal(new Rect2(age * 32, 0, 32, 32), from);
                Expect.Equal(new Rect2(x - 16, y - 16, 32, 32), to);
                Expect.Equal(new Color(own.R, own.G, own.B, 1), tint);
                PointLight2D light = lights.Single();
                float share = age == 0 ? 1 : Math.Max(0, 0.7f * (1 - age / 12f));
                Expect.Equal(new Vector2(x, y), light.Position);
                Expect.True(Math.Abs(1.6f * share * play.Session.Light.Given - light.Energy) < 0.0001f, $"its light at {light.Energy} at {age}");
                Color lit = own.Lerp(Colors.White, 0.3f);
                Expect.True(Math.Abs(lit.R - light.Color.R) < 0.0001f && Math.Abs(lit.G - light.Color.G) < 0.0001f && Math.Abs(lit.B - light.Color.B) < 0.0001f, $"its light is {light.Color}, not {lit}");
                Expect.True(Math.Abs(reach / (LightPictures.Round.GetWidth() / 2f) - light.TextureScale) < 0.0001f, $"its light reaches {reach}");
            }
            else
            {
                Expect.Equal(0, drawn.Count);
                Expect.Equal(0, lights.Length);
            }

            play.Run(1);
            play.Session.DrawLooks();
        }
    }

    /// <summary>
    /// A sidehopper killed by a missile bursts from its own pixels, update by update, with its chunks, its goo and its light as
    /// many and as strong as the pull request has them for its size; its remains' picture is clear and the game draws no blast.
    /// </summary>
    [Check]
    public void ASoftEnemysDeathIsDrawnBurstingFromItsOwnPixelsInPlaceOfItsRemainsAsThePullRequestDrawsIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Died died = Kill(play, room, "hopper", "enemies/sidehopper.json");
        Expect.Equal(0f, died.Visual.Modulate.A);
        Expect.Equal(0, BlastsInDepth(play));
        Body body = died.Body(margin: 24);
        Color brightest = body.Shell[0];
        LookPen pen = PenOf(room, "burst");
        Expect.Equal(RoomDepth.Blasts, pen.ZIndex);
        int chunks = (int)Math.Round(8 * body.Size, MidpointRounding.ToEven), goo = (int)Math.Round(16 * body.Size, MidpointRounding.ToEven);
        for (int age = 0; age <= 17; age++)
        {
            List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> drawn = Drawn(pen);
            List<Dictionary<string, Variant>> carried = CarriedBy(pen);
            PointLight2D[] lights = [.. pen.GetChildren().OfType<PointLight2D>().Where(light => light.Enabled)];
            if (age < 16)
            {
                // Its first update each picture it showed, swollen by the shader; then, each update, the cross and the cloud.
                int pictures = age == 0 ? died.Pictures.Count : 0;
                Expect.Equal(pictures + 1, drawn.Count);
                for (int at = 0; at < drawn.Count; at++)
                {
                    Engine.Looks.SeenPicture picture = died.Pictures[at < pictures ? at : 0];
                    Expect.True(drawn[at].Picture == picture.Shown.Texture, "drawn from the picture as the game showed it");
                    Expect.Equal(picture.Place, drawn[at].To);
                    ExpectNear(new Vector4(body.CornerX, body.CornerY, body.Width, body.Height), (Vector4)carried[at]["canvas"], "its canvas");
                    ExpectNear(new Vector4(body.Cx, body.Cy, body.Size, age), (Vector4)carried[at]["centre"], "its middle, size and age");
                    ExpectNear(new Vector4(brightest.R, brightest.G, brightest.B, at < pictures ? 0 : 1), (Vector4)carried[at]["shell"], "its brightest colour");
                }

                // Its light at its middle, bright for its first three updates, in its pale green, as far as 30 pixels a common enemy's size.
                float share = age < 3 ? 0.6f - age * 0.2f : 0;
                PointLight2D light = lights.Single();
                Expect.Equal(new Vector2(body.MiddleX, body.MiddleY), light.Position);
                Expect.True(Math.Abs(1.6f * share * play.Session.Light.Given - light.Energy) < 0.0001f, $"its light at {light.Energy} at {age}");
                Expect.True(Math.Abs(230 / 255f - light.Color.R) < 0.0001f && Math.Abs(1 - light.Color.G) < 0.0001f && Math.Abs(200 / 255f - light.Color.B) < 0.0001f, $"its light is {light.Color}");
                Expect.True(Math.Abs(30 * body.Size / (LightPictures.Round.GetWidth() / 2f) - light.TextureScale) < 0.0001f, "its light reaches 30 pixels a common enemy's size");
            }
            else
            {
                Expect.Equal(0, drawn.Count);
            }

            // Its second update throws its chunks and drops in its brightest colours.
            List<(int Life, int Wait, Color[] Colours)> thrownChunks = BitsOf(room, "chunk"), thrownGoo = BitsOf(room, "goo");
            Expect.Equal(age >= 1 ? chunks : 0, thrownChunks.Count);
            Expect.Equal(age >= 1 ? goo : 0, thrownGoo.Count);
            if (age == 1)
            {
                for (int k = 0; k < chunks; k++)
                {
                    Color colour = body.Shell[k % body.Shell.Count];
                    Expect.Equal(140, thrownChunks[k].Life);
                    ExpectNear(new Vector4(colour.R * 0.6f, colour.G * 0.6f, colour.B * 0.6f, 1), ToVector(thrownChunks[k].Colours[2]), "a chunk cools to its colour darkened");
                }

                Color[] wanted = [.. body.Shell.Concat(body.Shell).Take(3)];
                Expect.True(thrownGoo.All(bit => bit.Life is >= 120 and <= 170 && bit.Colours.Length == 3
                    && bit.Colours.Zip(wanted).All(pair => (ToVector(pair.First) - ToVector(pair.Second)).Length() < 0.0001f)), "its drops live 120 to 170 updates in its brightest colours");
            }

            play.Run(1);
            play.Session.DrawLooks();
        }
    }

    /// <summary>
    /// An atomic killed by a missile phases out in colours made from its own most vivid hue, with the bits and sparks the pull
    /// request throws at each update; its remains' picture is clear.
    /// </summary>
    [Check]
    public void AnEnergyEnemysDeathPhasesOutInItsOwnEnergyInPlaceOfItsRemainsAsThePullRequestDrawsIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Died died = Kill(play, room, "atomic", "enemies/atomic.json", look: "attic_default");
        Expect.Equal(0f, died.Visual.Modulate.A);
        Body body = died.Body(margin: 32);
        LookPen pen = PenOf(room, "phase");
        Expect.Equal(RoomDepth.Blasts, pen.ZIndex);

        // Its energy, from its own most vivid hue, as the pull request works it out with Godot's colours.
        Color[] coloured = [.. body.Pixels.Where(colour => colour.S > 0.25f && colour.V > 0.15f)];
        Color own = coloured.Length == 0 ? body.Pixels[0] : coloured.GroupBy(colour => (int)(colour.H * 12) % 12).MaxBy(group => group.Sum(colour => colour.S))!.MaxBy(colour => colour.V);
        Color bright = Color.FromHsv(own.H, Math.Max(own.S, 0.45f), 1);
        Color[] energy = [Colors.White.Lerp(bright, 0.08f), Colors.White.Lerp(bright, 0.35f), bright, Color.FromHsv(own.H, Math.Max(own.S, 0.6f), 0.8f)];
        float grow = Math.Clamp(1 / body.Size, 1, 1.5f);
        int bits = 0;
        for (int age = 0; age <= 26; age++)
        {
            List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> drawn = Drawn(pen);
            List<Dictionary<string, Variant>> carried = CarriedBy(pen);
            int pictures = age < 14 ? died.Pictures.Count : 0, marks = age is >= 4 and < 26 ? 1 : 0;
            Expect.Equal(age < 26 ? pictures + marks : 0, drawn.Count);
            for (int at = 0; at < drawn.Count; at++)
            {
                Expect.True(drawn[at].Picture == died.Pictures[at < pictures ? at : 0].Shown.Texture, "drawn from the picture as the game showed it");
                ExpectNear(new Vector4(body.CornerX, body.CornerY, body.Width, body.Height), (Vector4)carried[at]["canvas"], "its canvas");
                ExpectNear(new Vector4(body.Cx, body.Cy, body.Size, age), (Vector4)carried[at]["centre"], "its middle, size and age");
                ExpectNear(new Vector4(body.Left - body.CornerX, body.Top - body.CornerY, body.PixelsWide, body.PixelsHigh), (Vector4)carried[at]["box"], "its pixels' box");
                Expect.Equal(at < pictures ? 0f : 1f, (float)carried[at]["decor"]);
                ExpectNear(ToVector(energy[0]), (Vector4)carried[at]["energy_hot"], "its white-hot energy");
                ExpectNear(ToVector(energy[2]), (Vector4)carried[at]["energy_bright"], "its bright energy");
                ExpectNear(ToVector(energy[3]), (Vector4)carried[at]["energy_deep"], "its deep energy");
            }

            // Its light in its bright energy, at its middle, as far as 40 pixels a common enemy's size.
            if (age < 26)
            {
                float share = age < 4 ? 0.3f : age < 14 ? 0.35f : age < 18 ? 0.5f : age == 20 ? 1 : Math.Max(0, 0.8f - (age - 18) * 0.1f);
                PointLight2D light = pen.GetChildren().OfType<PointLight2D>().Single(light => light.Enabled);
                Expect.Equal(new Vector2(body.MiddleX, body.MiddleY), light.Position);
                Expect.True(Math.Abs(1.6f * share * play.Session.Light.Given - light.Energy) < 0.0001f, $"its light at {light.Energy} at {age}");
                ExpectNear(ToVector(energy[2]), ToVector(light.Color), "its light's colour");
                Expect.True(Math.Abs(40 * body.Size / (LightPictures.Round.GetWidth() / 2f) - light.TextureScale) < 0.0001f, "its light reaches 40 pixels a common enemy's size");
            }

            // A bit of its energy rises off each row as it winks out; its flash throws sparks all round.
            if (age is >= 4 and < 14)
            {
                float k = (age - 4) / 10f;
                bits += Enumerable.Range(0, body.PixelsHigh).Count(row => Chance(row, 3, 17) < k * 0.9f && Chance(row, 3, 17) > (k - 0.1f) * 0.9f);
            }

            List<(int Life, int Wait, Color[] Colours)> thrown = BitsOf(room, "energy_bit");
            Expect.Equal(bits, thrown.Count);
            Expect.True(thrown.All(bit => bit.Life is >= 30 and <= 50 && bit.Colours.Zip(energy).All(pair => (ToVector(pair.First) - ToVector(pair.Second)).Length() < 0.0001f)), "its bits live 30 to 50 updates in its energy");
            List<(int Life, int Wait, Color[] Colours)> sparks = BitsOf(room, "phase_spark");
            Expect.Equal(age == 20 ? (int)Math.Round(8 * grow, MidpointRounding.ToEven) : age < 20 ? 0 : sparks.Count, sparks.Count);
            Expect.True(sparks.All(bit => bit.Life is >= 6 and <= 10 && bit.Colours.Zip(energy.Take(3)).All(pair => (ToVector(pair.First) - ToVector(pair.Second)).Length() < 0.0001f)), "its sparks live 6 to 10 updates in its energy");
            play.Run(1);
            play.Session.DrawLooks();
        }
    }

    /// <summary>A zoomer killed unfrozen breaks into pieces of its own pixels, with sparks of fire, no frost and a warm light.</summary>
    [Check]
    public void AnEnemysDeathShattersIntoPiecesOfItsOwnBodyThatFlyFallAndFadeAsThePullRequestDrawsIt() => Shatters(frozen: false);

    /// <summary>A zoomer killed while frozen breaks in the same way, with sparks of ice, frost and a fainter, blue light.</summary>
    [Check]
    public void AnEnemyKilledFrozenShattersInIceAsThePullRequestDrawsIt() => Shatters(frozen: true);

    /// <summary>
    /// A zoomer killed, <paramref name="frozen"/> or not, shattering: before it breaks each picture drawn whole with its points;
    /// then each piece of each picture, the piece made of the pixels nearest its point, broken away from their middle, falling by
    /// 0.14 an update and slowed across by the air, as the pull request has them; its sparks and frost thrown as it breaks, and
    /// its light, cool in ice.
    /// </summary>
    /// <param name="frozen">Whether the zoomer is frozen as it is killed, so that it shatters in ice.</param>
    private static void Shatters(bool frozen)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Died died = Kill(play, room, "crawler", "enemies/zoomer.json", frozen: frozen);
        Expect.Equal(0f, died.Visual.Modulate.A);
        Body body = died.Body(margin: 64);
        LookPen pen = PenOf(room, "shatter");
        int seeds = (int)Math.Round(4 + 3 * body.Size, MidpointRounding.ToEven);
        var lastY = new Dictionary<int, List<float>>();
        int lasts = 1000;
        for (int age = 0; age <= lasts + 1; age++)
        {
            List<Dictionary<string, Variant>> carried = CarriedBy(pen);
            if (age > lasts)
            {
                Expect.Equal(0, carried.Count);
                break;
            }

            Expect.True(carried.Count > 0 && carried.Count % died.Pictures.Count == 0, $"each piece drawn from each picture, at {age}");
            Vector4 kind = (Vector4)carried[0]["kind"];
            Expect.Equal(seeds, (int)kind.X);
            Expect.Equal(frozen ? 1f : 0f, kind.Z);
            Expect.Equal(age < 4 ? 1f : 0f, kind.W);
            Vector2[] points = [.. Enumerable.Range(0, 5).SelectMany(at => { var pair = (Vector4)carried[0]["seeds" + at]; return new[] { new Vector2(pair.X, pair.Y), new Vector2(pair.Z, pair.W) }; }).Take(seeds)];
            Expect.True(points.All(point => body.Places.Any(place => Math.Abs(place.X - point.X) <= 0.5f && Math.Abs(place.Y - point.Y) <= 0.5f)), "each point lies within half a pixel of one of its pixels");
            ExpectNear(new Vector4(body.CornerX, body.CornerY, body.Width, body.Height), (Vector4)carried[0]["canvas"], "its canvas");
            ExpectNear(new Vector4(body.Cx, body.Cy, body.Size, age), (Vector4)carried[0]["centre"], "its middle, size and age");
            if (age < 4)
            {
                Expect.Equal(died.Pictures.Count, carried.Count);
            }
            else
            {
                // Each piece: the pixels nearest its point, broken away from their middle, rounded to the even, reaching as far as
                // the farthest of them, fading from 50 to 70 updates in.
                int[] owners = [.. body.Places.Select(place => Enumerable.Range(0, seeds).Aggregate(0, (best, at) => points[at].DistanceSquaredTo(new Vector2(place.X, place.Y)) < points[best].DistanceSquaredTo(new Vector2(place.X, place.Y)) ? at : best))];
                int[] order = [.. owners.Distinct()];
                Expect.Equal(order.Length * died.Pictures.Count, carried.Count);
                if (age == 4)
                    lasts = order.Select((_, at) => (int)((Vector4)carried[at * died.Pictures.Count]["anchor"]).Z + 26).Max();
                for (int at = 0; at < order.Length; at++)
                {
                    (int X, int Y)[] mine = [.. body.Places.Where((_, index) => owners[index] == order[at])];
                    float x = MathF.Round((float)mine.Average(p => p.X), MidpointRounding.ToEven), y = MathF.Round((float)mine.Average(p => p.Y), MidpointRounding.ToEven);
                    Dictionary<string, Variant> drawing = carried[at * died.Pictures.Count];
                    Vector4 anchor = (Vector4)drawing["anchor"], piece = (Vector4)drawing["piece"];
                    Expect.Equal(order[at], (int)((Vector4)drawing["kind"]).Y);
                    Expect.Equal(new Vector2(x, y), new Vector2(anchor.X, anchor.Y));
                    Expect.True(anchor.Z is >= 50 and < 70, $"a piece fades from {anchor.Z}");
                    Expect.True(Math.Abs(mine.Max(p => new Vector2(p.X - x, p.Y - y).Length()) - piece.W) < 0.001f, "a piece reaches as far as its farthest pixel");
                    lastY.TryAdd(at, []);
                    lastY[at].Add(piece.Y);
                }
            }

            // Its sparks and frost as it breaks.
            List<(int Life, int Wait, Color[] Colours)> sparks = BitsOf(room, frozen ? "ice_spark" : "fire_spark");
            int sparkAge = frozen ? 3 : 2;
            if (age == sparkAge)
            {
                Expect.Equal((int)Math.Round((frozen ? 8 : 6) + 4 * body.Size, MidpointRounding.ToEven), sparks.Count);
                Expect.True(sparks.All(bit => frozen ? bit.Life is >= 8 and <= 14 : bit.Life is >= 6 and <= 10), "its sparks live as the pull request has them");
                List<(int Life, int Wait, Color[] Colours)> frost = BitsOf(room, "frost");
                Expect.Equal(frozen ? (int)Math.Round(10 * body.Size, MidpointRounding.ToEven) : 0, frost.Count);
                Expect.True(frost.All(bit => bit.Life is >= 30 and <= 60 && bit.Wait is >= 0 and <= 20), "its frost lives 30 to 60 updates");
            }
            else if (age < sparkAge)
            {
                Expect.Equal(0, sparks.Count);
            }

            // Its light, white-hot at first, cool in ice.
            float share = frozen && age < 4 ? 0.35f + age * 0.1f : age < 2 ? 1 : age < 4 ? 0.85f : age < 14 ? MathF.Pow(1 - (age - 2) / 12f, 2) * (frozen ? 0.4f : 0.8f) : 0;
            PointLight2D light = pen.GetChildren().OfType<PointLight2D>().Single(light => light.Enabled);
            Expect.True(Math.Abs(1.6f * share * play.Session.Light.Given - light.Energy) < 0.0001f, $"its light at {light.Energy} at {age}");
            ExpectNear(frozen ? new Vector4(170 / 255f, 225 / 255f, 1, 1) : new Vector4(1, 0.7f, 0.43f, 1), ToVector(light.Color), "its light's colour");
            Expect.Equal(new Vector2(body.MiddleX, body.MiddleY), light.Position);
            play.Run(1);
            play.Session.DrawLooks();
        }

        // In the open air each piece falls faster by 0.14 each update.
        foreach (List<float> ys in lastY.Values)
            Expect.True(Math.Abs(ys[2] - 2 * ys[1] + ys[0] - 0.14f) < 0.001f, $"a piece falls by 0.14 more each update: {ys[0]}, {ys[1]}, {ys[2]}");
    }

    /// <summary>
    /// A mellow killed by a missile going right burns from its left edge across its width, coasting on along the shot as it
    /// starts to fall, with smoke, and embers no more than its pixels.
    /// </summary>
    [Check]
    public void ASmallFliersDeathBurnsAwayFromWhereTheShotWentInAsThePullRequestDrawsIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Died died = Kill(play, room, "fly", "enemies/mellow.json");
        Expect.Equal(0f, died.Visual.Modulate.A);
        Body body = died.Body(margin: 28);
        LookPen pen = PenOf(room, "burn");
        int burning = (int)Math.Round(12 * (0.7f + 0.3f * body.Size), MidpointRounding.ToEven), lines = body.PixelsWide + body.PixelsHigh + 2;

        // Killed by a missile going right: it burns from its left, across its width.
        float across = body.PixelsWide;
        int hitX = (int)MathF.Round(body.Cx - across / 2, MidpointRounding.ToEven), hitY = (int)MathF.Round(body.Cy, MidpointRounding.ToEven);
        for (int age = 0; age <= burning + 7; age++)
        {
            List<Dictionary<string, Variant>> carried = CarriedBy(pen);
            if (age > burning + 6)
            {
                Expect.Equal(0, carried.Count);
                break;
            }

            // It coasts on along the shot, starting to fall.
            Vector2 coast = (new Vector2(0.8f, 0) * (1 - MathF.Pow(0.85f, age)) / 0.15f + new Vector2(0, 0.03f * age * age)).LimitLength(12);
            var shift = new Vector2(MathF.Round(coast.X, MidpointRounding.ToEven), MathF.Round(coast.Y, MidpointRounding.ToEven));
            float front = -3 + age / (float)burning * (across + 8);
            Expect.Equal(died.Pictures.Count + (age < 3 ? 1 : 0), carried.Count);
            for (int at = 0; at < carried.Count; at++)
            {
                ExpectNear(new Vector4(body.CornerX + shift.X, body.CornerY + shift.Y, body.Width, body.Height), (Vector4)carried[at]["canvas"], "its canvas, where it has coasted to");
                ExpectNear(new Vector4(body.Cx, body.Cy, body.Size, age), (Vector4)carried[at]["centre"], "its middle, size and age");
                ExpectNear(new Vector4(1, 0, across, front), (Vector4)carried[at]["hit"], "the way the shot went, how far it burns across and its edge");
                ExpectNear(new Vector4(lines, at < died.Pictures.Count ? 0 : 1, hitX, hitY), (Vector4)carried[at]["burn"], "its lines, and where the shot went in");
            }

            float share = age < burning + 2 ? 0.45f + Chance(age, 2, 5) * 0.15f : 0;
            PointLight2D light = pen.GetChildren().OfType<PointLight2D>().Single(light => light.Enabled);
            Expect.True(Math.Abs(1.6f * share * play.Session.Light.Given - light.Energy) < 0.0001f, $"its light at {light.Energy} at {age}");
            Expect.True(Math.Abs(28 * body.Size / (LightPictures.Round.GetWidth() / 2f) - light.TextureScale) < 0.0001f, "its light reaches 28 pixels a common enemy's size");
            Expect.Equal(new Vector2(body.MiddleX, body.MiddleY) + shift, light.Position);

            // Sparks back out of where the shot went in as it is hit; an ember or a wisp of smoke from some pixels as they burn.
            List<(int Life, int Wait, Color[] Colours)> sparks = BitsOf(room, "fire_spark");
            if (age < 8)
                Expect.True(sparks.Count == 5 && sparks.All(bit => bit.Life == 8), $"five sparks living eight updates, at {age}");
            Expect.True(BitsOf(room, "rising_ember").All(bit => bit.Life is >= 44 and <= 69), "its embers live 44 to 69 updates");
            Expect.True(BitsOf(room, "rising_smoke").All(bit => bit.Life == 30), "its smoke lives 30 updates");
            play.Run(1);
            play.Session.DrawLooks();
        }

        int embers = BitsOf(room, "rising_ember").Count;
        Expect.True(embers > 0 && embers <= body.Places.Count, $"{embers} embers of its {body.Places.Count} pixels");
    }

    /// <summary>A chance, 0 to 1, the same each time for the same numbers: the pull request's own hash.</summary>
    /// <param name="x">The first number hashed: here a row of the body, or a death's age in updates.</param>
    /// <param name="y">The second number hashed, a fixed one for each use.</param>
    /// <param name="salt">The third, fixed as well, which keeps one use's chances apart from another's.</param>
    private static float Chance(int x, int y, int salt)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + salt * 1442695041;
            h = (h ^ (int)((uint)h >> 13)) * 1274126177;
            return (uint)(h ^ (int)((uint)h >> 16)) / 4294967296f;
        }
    }

    /// <summary>
    /// With no mod, a sidehopper's death is the game's blast in depth, or its remains' own picture with the 3D effects off, and
    /// the room's looks are told nothing and keep nothing of it.
    /// </summary>
    [Check]
    public void WithTheModOffAnEnemysDeathIsTheGamesAndNothingIsGatheredForIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        LookHost looks = room.Looks ?? throw new CheckFailedException("the room has its looks");
        var heard = (System.Collections.ICollection)typeof(LookHost).GetField("_heard", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(looks)!;
        var drawnInPlay = (System.Collections.ICollection)typeof(LookHost).GetField("_drawnInPlay", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(looks)!;
        Died died = Kill(play, room, "hopper", "enemies/sidehopper.json", told: false);
        Expect.Equal(0, heard.Count);
        Expect.Equal(0, drawnInPlay.Count);
        Expect.True(typeof(Remains).GetField("_seen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(died.Remains) is null, "nothing of the remains is made for a look");
        play.Run(1);
        play.Session.DrawLooks();
        Expect.Equal(0, drawnInPlay.Count);
        Expect.Equal(1, BlastsInDepth(play));
        Expect.Equal(0f, died.Visual.Modulate.A);
        ShowIn3D(play, false);
        Expect.Equal(Colors.White, died.Visual.Modulate);
    }

    /// <summary>
    /// As a burst sidehopper's remains leave a drop of missiles, the chunks and goo still lying about go, and the drop forms of as
    /// many pieces as there were of them, or of its own pixels where those are more.
    /// </summary>
    [Check]
    public void ADropABurstEnemysRemainsLeaveFormsOfTheBitsItsDeathThrewAndTheDropShowsFaintlyBeneathAsThePullRequestFormsIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Kill(play, room, "hopper", "enemies/sidehopper.json", dropsMissiles: true);
        (Pickup drop, int lying) = PlayToTheDrop(play, room, ["chunk", "goo"]);
        Expect.True(lying > 0, "the death's chunks and drops lie about as its remains leave the drop");
        Forms(play, room, drop, pieces: lying, gathers: false);
    }

    /// <summary>
    /// As a shattered zoomer's remains leave a drop of missiles, its pieces and their light are no longer drawn, and the drop
    /// forms of at least as many pieces as it has pixels.
    /// </summary>
    [Check]
    public void ADropAShatteredEnemysRemainsLeaveFormsOfThePiecesItsDeathShowsWhichShowNoMore()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Kill(play, room, "crawler", "enemies/zoomer.json", dropsMissiles: true);
        LookPen shatter = PenOf(room, "shatter");
        (Pickup drop, _) = PlayToTheDrop(play, room, []);
        Expect.Equal(0, CarriedBy(shatter).Count);
        Expect.Equal(0, shatter.GetChildren().OfType<PointLight2D>().Count(light => light.Enabled));
        Forms(play, room, drop, pieces: null, gathers: false);
    }

    /// <summary>
    /// With no mod, over the 60 updates in which a killed sidehopper leaves its drop, the room's looks keep no record of whose
    /// remains they are, are told nothing, and nothing of the drop is made for a look.
    /// </summary>
    [Check]
    public void WithTheModOffNothingIsKeptOfTheRemainsAnEnemyLeftOrToldOfTheDropTheyLeave()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        LookHost looks = room.Looks ?? throw new CheckFailedException("the room has its looks");
        var heard = (System.Collections.ICollection)typeof(LookHost).GetField("_heard", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(looks)!;
        System.Reflection.FieldInfo remainsOf = typeof(LookHost).GetField("_remainsOf", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        System.Reflection.FieldInfo seenOf = typeof(Pickup).GetField("_seen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        Kill(play, room, "hopper", "enemies/sidehopper.json", told: false, dropsMissiles: true);
        for (int update = 0; update < 60; update++)
        {
            Expect.True(remainsOf.GetValue(looks) is null, "no map is kept of which remains came from which enemy");
            Expect.Equal(0, heard.Count);
            foreach (Pickup each in room.GetChildren().OfType<Pickup>())
                Expect.True(seenOf.GetValue(each) is null, "nothing of the drop is made for a look");
            play.Run(1);
            play.Session.DrawLooks();
        }

        Expect.Equal(1, room.GetChildren().OfType<Pickup>().Count());
    }

    /// <summary>
    /// Plays on, a frame for each update, until the remains of an enemy just killed leave their drop: the drop, and how many bits
    /// of the kinds <paramref name="kinds"/> lay about just before.
    /// </summary>
    /// <param name="play">The game being played, an enemy killed in it within the last few updates.</param>
    /// <param name="room">The room she is in, with no other drop in it.</param>
    /// <param name="kinds">The kinds of thrown bits to count, which must all be gone once the drop is there; none to count nothing.</param>
    private static (Pickup Drop, int Lying) PlayToTheDrop(ModPlaying play, Room room, string[] kinds)
    {
        for (int update = 0; update < 60; update++)
        {
            int lying = kinds.Sum(kind => BitsOf(room, kind).Count);
            play.Run(1);
            play.Session.DrawLooks();
            if (room.GetChildren().OfType<Pickup>().SingleOrDefault() is { } drop)
            {
                foreach (string kind in kinds)
                    Expect.Equal(0, BitsOf(room, kind).Count);
                return (drop, lying);
            }
        }

        throw new CheckFailedException("the remains leave their drop");
    }

    /// <summary>
    /// A drop forming from the frame it is first drawn in, as the pull request's PickupForming forms it: drawn by the pen's shader
    /// from a picture of numbers a column for each piece, as many as <paramref name="pieces"/> or the drop's pixels, whichever is
    /// more (more than its pixels where none is given), eight rows down, stretched over the part of its canvas the pieces cross,
    /// carrying its middle, its age and whether it <paramref name="gathers"/>, how many pieces and pixels, and the least and the
    /// count of the pixels' sums across and down; for 41 updates, its light faint as the pieces fly and fading with the glint;
    /// and the drop beneath, its own picture made clear, drawn faint from nothing up to half by 34 updates, settling to full by 46,
    /// and then its own again.
    /// </summary>
    /// <param name="play">The game being played, the frame in which the drop is first drawn having just been drawn.</param>
    /// <param name="room">The room the drop lies in, whose look of the blasts is read.</param>
    /// <param name="drop">The drop that is forming.</param>
    /// <param name="pieces">How many bits lay about for it to form of; null where the number is not known, as of a shattered enemy's pieces.</param>
    /// <param name="gathers">Whether the pen must tell its shader that the drop gathers out of the air, with no pieces to form of.</param>
    private static void Forms(ModPlaying play, Room room, Pickup drop, int? pieces, bool gathers)
    {
        LookPen pen = PenOf(room, "forming"), faint = PenOf(room, "drop");
        Expect.Equal(RoomDepth.Blasts, pen.ZIndex);
        Engine.Looks.SeenPicture picture = drop.ShownSeen ?? throw new CheckFailedException("the drop shows a picture");
        var pixels = (IReadOnlyList<Engine.Looks.SeenPixel>)typeof(Engine.Looks.SeenPicture).GetMethod("Pixels", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(picture, [])!;
        Rect2 place = picture.Place;
        int middleX = (int)place.Position.X + (int)place.Size.X / 2, middleY = (int)place.Position.Y + (int)place.Size.Y / 2;
        int least = pixels.Min(p => p.X - middleX + p.Y - middleY), sums = pixels.Max(p => p.X - middleX + p.Y - middleY) - least + 1;
        // Its light in the drop's most coloured colour.
        (string Picture, Rect2 At) last = LastUnflashed(drop);
        Engine.Looks.SeenPixel coloured = pixels.Aggregate((best, p) => Vividness(p) > Vividness(best) ? p : best);
        for (int age = 0; age <= 47; age++)
        {
            List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> drawn = Drawn(pen);
            List<Dictionary<string, Variant>> carried = CarriedBy(pen);
            PointLight2D[] lights = [.. pen.GetChildren().OfType<PointLight2D>().Where(light => light.Enabled)];
            if (age <= 40)
            {
                (Texture2D numbers, Rect2 to, _, _) = drawn.Single();
                Vector4 counts = (Vector4)carried[0]["counts"], area = (Vector4)carried[0]["area"];
                ExpectNear(new Vector4(middleX, middleY, age, gathers ? 1 : 0), (Vector4)carried[0]["forming"], "its middle, age and whether it gathers");
                Expect.Equal(pixels.Count, (int)counts.Y);
                Expect.Equal(pieces is { } given ? Math.Max(given, pixels.Count) : (int)counts.X, (int)counts.X);
                Expect.True(counts.X >= counts.Y, $"as many pieces as pixels at least: {counts}");
                Expect.Equal(least, (int)counts.Z);
                Expect.Equal(sums, (int)counts.W);
                Expect.Equal(new Vector2(counts.X, 8), numbers.GetSize());
                Expect.Equal(new Vector2(area.X, area.Y), to.Position);
                Expect.True(area.X <= middleX - 1 && area.Y <= middleY - 1 && area.X + area.Z >= middleX + 1 && area.Y + area.W >= middleY + 1
                    && area.X >= middleX - 160 && area.Y >= middleY - 128 && area.X + area.Z <= middleX + 160 && area.Y + area.W <= middleY + 128,
                    $"it is drawn over the drop, within its canvas: {area}");
                float share = age >= 34 ? 0.4f * (1 - (age - 34) / 6f) : 0.25f;
                PointLight2D light = lights.Single();
                Expect.Equal(new Vector2(middleX, middleY), light.Position);
                Expect.True(Math.Abs(1.6f * share * play.Session.Light.Given - light.Energy) < 0.0001f, $"its light at {light.Energy} at {age}");
                ExpectNear(new Vector4((float)coloured.Colour.Red, (float)coloured.Colour.Green, (float)coloured.Colour.Blue, 1), ToVector(light.Color), "its light's colour");
                Expect.True(Math.Abs(28 / (LightPictures.Round.GetWidth() / 2f) - light.TextureScale) < 0.0001f, "its light reaches 28 pixels");
            }
            else
            {
                Expect.Equal(0, drawn.Count);
            }

            // The drop beneath: faint, then settling, then the game's own.
            float? alpha = age < 34 ? 0.5f * MathF.Pow(1 - (34 - age) / 34f, 2) : age < 46 ? 0.5f + 0.5f * (age - 34) / 12f : null;
            List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> under = Drawn(faint);
            if (!Flashes(drop))
                last = LastUnflashed(drop);
            if (alpha is { } a)
            {
                Expect.Equal(0f, ShotsInDepthLookChecks.PictureOf(drop).Modulate.A);
                (Texture2D own, Rect2 at, _, Color tint) = under.Single();
                Expect.True(own == play.Session.Content.LoadTexture(last.Picture), "drawn from the picture the drop shows, not its flash");
                Expect.Equal(last.At, at);
                Expect.Equal(0, Drawn(PenOf(room, "lying")).Count);
                Expect.True(Math.Abs(a - Drawn(PenOf(room, "glow")).Single().Tint.A) < 0.0001f, "it glows as faintly as it shows");
                Expect.True(Math.Abs(a - tint.A) < 0.0001f, $"the drop drawn at {tint.A}, not {a}, at {age}");
            }
            else
            {
                Expect.Equal(Flashes(drop) ? 0f : 1f, ShotsInDepthLookChecks.PictureOf(drop).Modulate.A);
                Expect.Equal(Flashes(drop) ? 1 : 0, under.Count);
            }

            play.Run(1);
            play.Session.DrawLooks();
        }

        static float Vividness(Engine.Looks.SeenPixel p) =>
            (float)(Math.Max(p.Colour.Red, Math.Max(p.Colour.Green, p.Colour.Blue)) - Math.Min(p.Colour.Red, Math.Min(p.Colour.Green, p.Colour.Blue)));
    }

    /// <summary>An enemy killed for a check: its remains and their picture, and each picture it showed as it died, as a look sees it.</summary>
    /// <param name="Remains">The remains the enemy left in the room.</param>
    /// <param name="Visual">The one picture the remains show, clear where the mod draws the death instead.</param>
    /// <param name="Pictures">What the enemy showed just before the hit that killed it, one for each of its pictures seen.</param>
    private sealed record Died(Remains Remains, Engine.Actors.Components.ActorVisual Visual, IReadOnlyList<Engine.Looks.SeenPicture> Pictures)
    {
        /// <summary>Its pixels as the pull request lays them on a canvas reaching <paramref name="margin"/> beyond them each way.</summary>
        /// <param name="margin">How many pixels of empty canvas the pull request leaves on each side, which differs with the kind of death.</param>
        public Body Body(int margin)
        {
            var colours = new Dictionary<(int X, int Y), Color>();
            var order = new List<(int X, int Y)>();
            foreach (Engine.Looks.SeenPicture picture in Pictures)
            {
                var pixels = (IReadOnlyList<Engine.Looks.SeenPixel>)typeof(Engine.Looks.SeenPicture).GetMethod("Pixels", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(picture, [])!;
                foreach (Engine.Looks.SeenPixel pixel in pixels)
                {
                    if (!colours.ContainsKey((pixel.X, pixel.Y)))
                        order.Add((pixel.X, pixel.Y));
                    colours[(pixel.X, pixel.Y)] = new Color((float)pixel.Colour.Red, (float)pixel.Colour.Green, (float)pixel.Colour.Blue);
                }
            }

            int left = order.Min(p => p.X), top = order.Min(p => p.Y);
            int width = order.Max(p => p.X) - left + 1, height = order.Max(p => p.Y) - top + 1;
            int middleX = left + width / 2, middleY = top + height / 2;
            int canvasWidth = width + margin * 2, canvasHeight = height + margin * 2;
            int cornerX = middleX - canvasWidth / 2, cornerY = middleY - canvasHeight / 2;
            Color[] shell = [.. order.Select(p => colours[p]).GroupBy(colour => colour).OrderByDescending(group => group.Count()).Take(4).Select(group => group.Key)
                .OrderByDescending(colour => colour.R + colour.G + colour.B).Take(3)];
            return new Body(cornerX, cornerY, canvasWidth, canvasHeight, middleX, middleY, left - cornerX + width / 2f, top - cornerY + height / 2f,
                Math.Clamp(Math.Max(width, height) / 16f, 0.6f, 2f), shell, left, top, width, height,
                [.. order.Select(p => colours[p])], [.. order.Select(p => (p.X - cornerX, p.Y - cornerY))]);
        }
    }

    /// <summary>
    /// A death's canvas as the pull request lays it: its corner in the room and size, the enemy's middle in the room and on the
    /// canvas, its size beside a common enemy's, its three most shown colours, brightest first, where its pixels reach in the
    /// room, and each pixel's colour and place on the canvas, in the order they were laid.
    /// </summary>
    /// <param name="CornerX">The canvas's left edge, in the room's pixels.</param>
    /// <param name="CornerY">The canvas's top edge, in the room's pixels.</param>
    /// <param name="Width">The canvas's width in pixels, its margins included.</param>
    /// <param name="Height">The canvas's height in pixels, its margins included.</param>
    /// <param name="MiddleX">The middle of the enemy's pixels across the room, a whole pixel.</param>
    /// <param name="MiddleY">The middle of the enemy's pixels down the room, a whole pixel.</param>
    /// <param name="Cx">That middle across the canvas, on a half pixel where the enemy is an odd number wide.</param>
    /// <param name="Cy">That middle down the canvas, on a half pixel where the enemy is an odd number high.</param>
    /// <param name="Size">The longer of the enemy's sides over 16 pixels, held between 0.6 and 2; how much its death throws goes by it.</param>
    /// <param name="Shell">Three of the four colours most of its pixels have, the brightest first, the darkest of the four left out.</param>
    /// <param name="Left">The left edge of its leftmost pixel, in the room's pixels.</param>
    /// <param name="Top">The top edge of its topmost pixel, in the room's pixels.</param>
    /// <param name="PixelsWide">How many pixels its picture reaches across, without the margins.</param>
    /// <param name="PixelsHigh">How many pixels its picture reaches down, without the margins.</param>
    /// <param name="Pixels">Each pixel's colour, that of the picture laid last where several cover it.</param>
    /// <param name="Places">Each pixel's place on the canvas, in the order of <paramref name="Pixels"/>.</param>
    private sealed record Body(int CornerX, int CornerY, int Width, int Height, int MiddleX, int MiddleY, float Cx, float Cy, float Size, IReadOnlyList<Color> Shell,
        int Left, int Top, int PixelsWide, int PixelsHigh, IReadOnlyList<Color> Pixels, IReadOnlyList<(int X, int Y)> Places);

    /// <summary>
    /// Places an enemy of the scene <paramref name="scene"/> and the definition <paramref name="definition"/> in the air above Samus,
    /// drawn in the look <paramref name="look"/>, held still and <paramref name="frozen"/> where it is, lets the looks see it for a few updates, and kills it with a missile going right that she launched; and plays
    /// the update it is told in, and draws a frame, where the room's looks are <paramref name="told"/> of deaths.
    /// </summary>
    /// <param name="play">The game being played, Samus standing with open air above her.</param>
    /// <param name="room">The room she is in.</param>
    /// <param name="scene">The name of the enemy's scene and of its folder under <c>res://game/enemies</c>.</param>
    /// <param name="definition">The enemy's data file, by its path among the game's assets.</param>
    /// <param name="told">Whether to play the update the looks are told of the death in; false leaves the game at the hit.</param>
    /// <param name="look">Which of the enemy's looks it wears; empty for its usual one.</param>
    /// <param name="frozen">Whether it is frozen just before the hit.</param>
    /// <param name="dropsMissiles">Whether its drop is made certain to be missiles; false leaves it to its own table.</param>
    private static Died Kill(ModPlaying play, Room room, string scene, string definition, bool told = true, string look = "", bool frozen = false, bool dropsMissiles = false)
    {
        Enemy enemy = ResourceLoader.Load<PackedScene>($"res://game/enemies/{scene}/{scene}.tscn").Instantiate<Enemy>();
        enemy.DataFile = definition;
        enemy.Look = look;
        Vector2I at = Air(play);
        enemy.Position = PixelPosition.FromWhole(at.X, at.Y);
        Expect.True(room.Spawn(enemy), $"{definition} is placed");
        enemy.HoldOff(100_000);
        for (int update = 0; update < 3; update++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        if (frozen)
            enemy.BeginStatus(Enemy.Frozen, 400);
        if (dropsMissiles)
        {
            // It leaves missiles, for which she has room.
            play.Session.Player.Inventory.SetCapacity("missiles", 10);
            typeof(Enemy).GetField("_drops", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                .SetValue(enemy, DropTable.From(new Rebirth.Values.DropTableData { Major = new() { ["pickups/missile.json"] = 1 } }));
        }

        Engine.Looks.SeenPicture[] pictures = [.. enemy.Visuals.Select(visual => Engine.Looks.SeenPicture.Of(visual, room)).OfType<Engine.Looks.SeenPicture>()];
        Expect.True(pictures.Length > 0, $"{definition} shows a picture");
        Engine.Collision.Collider part = EntityNode.ColliderOf(enemy, Engine.Collision.ColliderRole.Hurtbox) ?? throw new CheckFailedException("no hurtbox");
        var missile = new Hit(100_000, HitSide.Player, new HitKind("missile")) { Direction = PixelOffset.FromWhole(4, 0), Source = play.Session.Player };
        Expect.Equal(HitResult.Destroyed, enemy.TakeHit(missile, part));
        Remains remains = room.GetChildren().OfType<Remains>().Last();
        if (told)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        return new Died(remains, remains.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().Single(), pictures);
    }

    /// <summary>
    /// Places an enemy as <see cref="Kill"/> does and kills it at once, by a hit of <paramref name="kind"/>, before the looks have
    /// stepped and seen it, and plays the update it is told in: its remains, which no death drawn anew takes the place of.
    /// </summary>
    /// <param name="play">The game being played, Samus standing with open air above her.</param>
    /// <param name="room">The room she is in.</param>
    /// <param name="scene">The name of the enemy's scene and of its folder under <c>res://game/enemies</c>.</param>
    /// <param name="definition">The enemy's data file, by its path among the game's assets.</param>
    /// <param name="kind">What the hit is of, which settles the kind of death the remains show.</param>
    private static Remains KillUnseen(ModPlaying play, Room room, string scene, string definition, HitKind kind)
    {
        Enemy enemy = ResourceLoader.Load<PackedScene>($"res://game/enemies/{scene}/{scene}.tscn").Instantiate<Enemy>();
        enemy.DataFile = definition;
        Vector2I at = Air(play);
        enemy.Position = PixelPosition.FromWhole(at.X, at.Y);
        Expect.True(room.Spawn(enemy), $"{definition} is placed");
        enemy.HoldOff(100_000);
        Engine.Collision.Collider part = EntityNode.ColliderOf(enemy, Engine.Collision.ColliderRole.Hurtbox) ?? throw new CheckFailedException("no hurtbox");
        Expect.Equal(HitResult.Destroyed, enemy.TakeHit(new Hit(100_000, HitSide.Player, kind) { Source = play.Session.Player }, part));
        Remains remains = room.GetChildren().OfType<Remains>().Last();
        play.Run(1);
        return remains;
    }

    /// <summary>What each thing drawn with <paramref name="pen"/> this frame carries to its shader, by name.</summary>
    /// <param name="pen">One of the look's pens, after the frame has been drawn.</param>
    private static List<Dictionary<string, Variant>> CarriedBy(LookPen pen)
    {
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;
        return [.. drawn.Cast<object>().Select(each => (each.GetType().GetProperty("Carried")!.GetValue(each) as IReadOnlyList<(StringName Name, Variant Value)> ?? [])
            .ToDictionary(value => value.Name.ToString(), value => value.Value))];
    }

    /// <summary>A colour as four numbers.</summary>
    /// <param name="colour">Its red, green, blue and opacity become the four, in that order.</param>
    private static Vector4 ToVector(Color colour) => new(colour.R, colour.G, colour.B, colour.A);

    /// <summary>Expects <paramref name="got"/> within a ten-thousandth of <paramref name="wanted"/> in each of its numbers.</summary>
    /// <param name="wanted">The four numbers worked out as the pull request does.</param>
    /// <param name="got">The four the look gave.</param>
    /// <param name="what">What the numbers are of, which a failure's message begins with.</param>
    private static void ExpectNear(Vector4 wanted, Vector4 got, string what) =>
        Expect.True(Math.Abs(wanted.X - got.X) < 0.0001f && Math.Abs(wanted.Y - got.Y) < 0.0001f && Math.Abs(wanted.Z - got.Z) < 0.0001f && Math.Abs(wanted.W - got.W) < 0.0001f,
            $"{what}: {got}, not {wanted}");

    /// <summary>
    /// With the 3D effects off, a drop of missiles she takes goes at once, as in the game, and the mod goes on drawing the
    /// picture it last showed unflashed for that frame and seven more, its shader told where she is and how old it is.
    /// </summary>
    [Check]
    public void ADropSheTakesIsDrawnIntoHerFromItsPixelsAsItLastShowedForSevenUpdatesAfter()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        ShowIn3D(play, false);
        Pickup drop = SpawnDrop(play, room, Air(play));
        LookPen pen = DropPenOf(room);
        Expect.Equal(RoomDepth.Blasts, pen.ZIndex);
        (string Picture, Rect2 At)? last = null;
        for (int update = 0; update < 20 || last is null; update++)
        {
            play.Run(1);
            play.Session.DrawLooks();
            Expect.Equal(0, Drawn(pen).Count);
            Expect.Equal(Flashes(drop) ? 0f : 1f, ShotsInDepthLookChecks.PictureOf(drop).Modulate.A);
            if (!Flashes(drop))
                last = LastUnflashed(drop);
            Lies(play, room, drop, last!.Value, softFlashes: false);
        }

        (string picture, Rect2 at) = last.Value;

        drop.Collect();
        play.Run(1);
        play.Session.DrawLooks();
        Expect.True(!GodotObject.IsInstanceValid(drop), "the drop is gone as the game has it");
        float? seed = null;
        for (int age = 0; age <= 8; age++)
        {
            List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> drawn = Drawn(pen);
            if (age <= 7)
            {
                (Texture2D shown, Rect2 to, Rect2 _, Color tint) = drawn.Single();
                Expect.True(shown == play.Session.Content.LoadTexture(picture), $"drawn from {picture}, the picture it last showed unflashed");
                Expect.Equal(at, to);
                seed ??= tint.B;
                Expect.Equal(new Color(age / 255f, 1, seed.Value, 1), tint);
                PixelPosition samus = play.Session.Player.Position;
                Expect.Equal(new Vector2(samus.X.Whole, samus.Y.Whole), (Vector2)((ShaderMaterial)pen.Material).GetShaderParameter("taker"));
            }
            else
            {
                Expect.Equal(0, drawn.Count);
            }

            play.Run(1);
            play.Session.DrawLooks();
        }
    }

    /// <summary>A drop no one takes blinks as its time runs out and then lifts away, at the usual pace of its flashes.</summary>
    [Check]
    public void ADropBlinksOverItsLast90UpdatesFasterOverItsLast30AndRunOutLiftsAwayForTwentyTwoUpdates() =>
        RunsOut(softFlashes: false);

    /// <summary>The same with SOFT FLASHES on, the blinking slower and the drop's outline holding still.</summary>
    [Check]
    public void WithSoftFlashesADropBlinksSlowerOverItsLast90Updates() =>
        RunsOut(softFlashes: true);

    /// <summary>
    /// With no mod and the 3D effects off, a drop shows its own picture on every update until its time runs out, and the room's
    /// looks are told nothing and nothing of the drop is made for one.
    /// </summary>
    [Check]
    public void WithTheModOffADropIsTheGamesAsBeforeAndNothingIsGatheredForIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        ShowIn3D(play, false);
        Pickup drop = SpawnDrop(play, room, Air(play));
        LookHost looks = room.Looks ?? throw new CheckFailedException("the room has its looks");
        var heard = (System.Collections.ICollection)typeof(LookHost).GetField("_heard", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(looks)!;
        var drawnInPlay = (System.Collections.ICollection)typeof(LookHost).GetField("_drawnInPlay", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(looks)!;
        System.Reflection.FieldInfo seenOf = typeof(Pickup).GetField("_seen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        Expect.True(room.FindChild(Blasts, recursive: true, owned: false) is null, "no look of the mod's");
        Expect.Equal(0, drawnInPlay.Count);
        while (GodotObject.IsInstanceValid(drop))
        {
            Expect.Equal(Colors.White, ShotsInDepthLookChecks.PictureOf(drop).Modulate);
            Expect.True(seenOf.GetValue(drop) is null, "nothing of the drop is made for a look");
            play.Run(1);
            play.Session.DrawLooks();
            Expect.Equal(0, heard.Count);
        }
    }

    /// <summary>
    /// A drop left lying until its time runs out: over its last 90 updates its picture blinks, as the pull request blinks it
    /// (faster over its last 30, and with SOFT FLASHES, <paramref name="softFlashes"/>, slower), and run out its pixels are
    /// drawn lifting away, as it last showed unflashed, for 22 updates, and then nothing.
    /// </summary>
    /// <param name="softFlashes">Whether the game is played with SOFT FLASHES on.</param>
    private static void RunsOut(bool softFlashes)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        if (softFlashes)
        {
            play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { SoftFlashes = true });
            Game.Settings.ShownSettings.Apply(play.Session);
        }

        play.Run(2);
        ShowIn3D(play, false);
        // Far enough above her that she does not take it.
        PixelRect body = play.Session.Player.BodyRect;
        Pickup drop = SpawnDrop(play, room, new Vector2I(body.Left + body.Width / 2, body.Top - 80));
        LookPen pen = DropPenOf(room);
        (string Picture, Rect2 At) last = ("", default);
        while (GodotObject.IsInstanceValid(drop))
        {
            play.Run(1);
            if (!GodotObject.IsInstanceValid(drop))
                break;
            play.Session.DrawLooks();
            int left = drop.UpdatesLeft;
            bool blinkedOut = left <= 90 && (softFlashes ? left % 16 >= 10 : left < 30 ? left % 4 >= 2 : left % 8 >= 5);
            Expect.Equal(blinkedOut || Flashes(drop) ? 0f : 1f, ShotsInDepthLookChecks.PictureOf(drop).Modulate.A);
            if (!blinkedOut && !Flashes(drop))
                last = LastUnflashed(drop);
            if (blinkedOut)
                Expect.Equal(0, Drawn(PenOf(room, "drop")).Count + Drawn(PenOf(room, "lying")).Count + Drawn(PenOf(room, "glow")).Count);
            else
                Lies(play, room, drop, last, softFlashes);
            Expect.Equal(0, Drawn(pen).Count);
        }

        play.Session.DrawLooks();
        float? seed = null;
        for (int age = 0; age <= 23; age++)
        {
            List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> drawn = Drawn(pen);
            if (age <= 22)
            {
                (Texture2D shown, Rect2 to, Rect2 _, Color tint) = drawn.Single();
                Expect.True(shown == play.Session.Content.LoadTexture(last.Picture), $"drawn from {last.Picture}, the picture it last showed unflashed");
                Expect.Equal(last.At, to);
                seed ??= tint.B;
                Expect.Equal(new Color(age / 255f, 0, seed.Value, 1), tint);
            }
            else
            {
                Expect.Equal(0, drawn.Count);
            }

            play.Run(1);
            play.Session.DrawLooks();
        }
    }

    /// <summary>
    /// How a drop lies in the frame drawn, its picture last shown not flashing being <paramref name="last"/>: as the game shows it, or
    /// where it flashes, that picture drawn in its place; over it, in its picture's most vivid colour turned toward white, an outline
    /// breathing over 50 updates and a touch toward white over the first 10 of them, or, steady, an outline that holds still; and
    /// a glow.
    /// </summary>
    /// <param name="play">The game being played, a frame having just been drawn.</param>
    /// <param name="room">The room the drop lies in, whose look of the blasts is read.</param>
    /// <param name="drop">The drop, formed and not yet blinking out.</param>
    /// <param name="last">The picture it last showed when it was not flashing, by its path, and where that lay in the room.</param>
    /// <param name="softFlashes">Whether SOFT FLASHES is on, so that the outline must hold still.</param>
    private static void Lies(ModPlaying play, Room room, Pickup drop, (string Picture, Rect2 At) last, bool softFlashes)
    {
        LookPen own = PenOf(room, "drop"), lying = PenOf(room, "lying"), glow = PenOf(room, "glow");
        Expect.True(new[] { own, lying, glow }.All(pen => pen.ZIndex > drop.ZIndex && pen.ZIndex < RoomDepth.TakenFromRoom), "all of it is drawn over the drop, which came into the room after the look");
        Expect.True(own.Material is null && own.LightMask == Backdrop.FarLightMask, "in its place it is darkened as the room is, and lit by none of its light");
        Texture2D picture = play.Session.Content.LoadTexture(last.Picture);
        List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> inPlace = Drawn(own);
        Expect.Equal(Flashes(drop) ? 1 : 0, inPlace.Count);
        foreach ((Texture2D shown, Rect2 to, _, Color tint) in inPlace)
            Expect.True(shown == picture && to == last.At && tint == Colors.White, "its flash is not shown, but the picture it last showed");

        (Texture2D about, Rect2 at, _, Color pale) = Drawn(lying).Single();
        Expect.True(about == picture && at == last.At, "its outline is drawn about its picture");
        Image image = Engine.Content.ContentLibrary.PixelsOf(picture);
        Color vivid = Enumerable.Range(0, image.GetHeight()).SelectMany(y => Enumerable.Range(0, image.GetWidth()).Select(x => image.GetPixel(x, y)))
            .Where(pixel => pixel.A8 >= 128).OrderByDescending(pixel => pixel.S * pixel.V).First();
        Expect.True((vivid with { A = 1 }).Lerp(Color.Color8(248, 248, 240), 0.6f).IsEqualApprox(pale), $"its outline is {pale}, its most vivid colour being {vivid}");
        var shader = (ShaderMaterial)lying.Material;
        int into = (int)(play.Session.PlayedUpdates % 50);
        float outline = softFlashes ? 0.24f : 0.08f + 0.32f * Rise(into / 50f), touch = softFlashes || into >= 10 ? 0 : Rise(into / 10f) * 0.35f;
        Expect.True(Math.Abs(outline - (float)shader.GetShaderParameter("outline")) < 0.0001f, $"its outline shows {shader.GetShaderParameter("outline")}, not {outline}");
        Expect.True(Math.Abs(touch - (float)shader.GetShaderParameter("touch")) < 0.0001f, $"its touch is {shader.GetShaderParameter("touch")}, not {touch}");
        (Texture2D glowing, Rect2 over, _, Color share) = Drawn(glow).Single();
        Expect.True(glowing == picture && over == last.At && share == Colors.White, "its picture glows");

        static float Rise(float t)
        {
            t = t < 0.5f ? t * 2 : 2 - t * 2;
            return t * t * (3 - 2 * t);
        }
    }

    /// <summary>
    /// A small energy drop, which the game draws in depth, has nothing drawn about it by the mod while the 3D effects are on, and
    /// its outline and glow while they are off.
    /// </summary>
    [Check]
    public void ADropOfEnergyTheGameDrawsInDepthIsTheGamesAloneAndWithThe3DEffectsOffIsOutlined()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Vector2I at = Air(play);
        Pickup drop = Pickup.Of(PickupType.Read(play.Session.Content, "pickups/small_energy.json"), PixelPosition.FromWhole(at.X, at.Y));
        Expect.True(room.Spawn(drop), "the drop is left");
        for (int update = 0; update < 20; update++)
        {
            play.Run(1);
            play.Session.DrawLooks();
            Expect.Equal(1, SpitsInDepth(play));
            Expect.Equal(0, Drawn(PenOf(room, "lying")).Count + Drawn(PenOf(room, "glow")).Count + Drawn(PenOf(room, "drop")).Count);
        }

        ShowIn3D(play, false);
        Expect.Equal(Colors.White, ShotsInDepthLookChecks.PictureOf(drop).Modulate);
        Lies(play, room, drop, LastUnflashed(drop), softFlashes: false);
        ShowIn3D(play, true);
        for (int update = 0; update < 5; update++)
        {
            play.Run(1);
            play.Session.DrawLooks();
            Expect.Equal(0, Drawn(PenOf(room, "lying")).Count + Drawn(PenOf(room, "glow")).Count);
        }
    }

    /// <summary>Leaves a drop of missiles at <paramref name="at"/> in <paramref name="room"/>, with room for them in her inventory so that it is not refused.</summary>
    /// <param name="play">The game being played, whose player is given room for ten missiles.</param>
    /// <param name="room">Where the drop is left.</param>
    /// <param name="at">The drop's place, in the room's whole pixels.</param>
    private static Pickup SpawnDrop(ModPlaying play, Room room, Vector2I at)
    {
        play.Session.Player.Inventory.SetCapacity("missiles", 10);
        Pickup drop = Pickup.Of(PickupType.Read(play.Session.Content, "pickups/missile.json"), PixelPosition.FromWhole(at.X, at.Y));
        Expect.True(room.Spawn(drop), "the drop is left");
        return drop;
    }

    /// <summary>Whether the picture <paramref name="drop"/> shows now is its flash, a picture with a map to flash by.</summary>
    /// <param name="drop">A drop still lying in the room.</param>
    private static bool Flashes(Pickup drop) => ShotsInDepthLookChecks.PictureOf(drop).ShownMap(Pickup.FlashMap) is not null;

    /// <summary>The picture <paramref name="drop"/> shows now, turned as it shows it, and where it lies in the room, as it is drawn.</summary>
    /// <param name="drop">A drop still lying in the room; the caller asks only when it does not flash.</param>
    private static (string Picture, Rect2 At) LastUnflashed(Pickup drop)
    {
        Engine.Actors.Components.ActorVisual visual = ShotsInDepthLookChecks.PictureOf(drop);
        Vector2 size = visual.ShownPicture!.GetSize();
        Vector2I offset = visual.ShownOffset;
        return (visual.ShownName, new Rect2(drop.Position.X.Whole + offset.X, drop.Position.Y.Whole + offset.Y, size));
    }

    /// <summary>The pen the look of the blasts draws a drop gone with.</summary>
    /// <param name="room">A room entered with the mod on; the check fails where it has no look of the blasts.</param>
    private static LookPen DropPenOf(Room room) => PenOf(room, "leaving");

    /// <summary>A place in the open air above Samus, in the view.</summary>
    /// <param name="play">The game being played; the place is 40 pixels above the top of her body, over its middle.</param>
    private static Vector2I Air(ModPlaying play)
    {
        PixelRect body = play.Session.Player.BodyRect;
        return new Vector2I(body.Left + body.Width / 2, body.Top - 40);
    }

    /// <summary>Plays the effect at <paramref name="file"/> at <paramref name="at"/> in <paramref name="room"/>.</summary>
    /// <param name="play">The game being played, whose assets the effect is read from.</param>
    /// <param name="room">Where the effect is played.</param>
    /// <param name="file">The effect's timeline, by its path among the game's assets.</param>
    /// <param name="at">The effect's place, in the room's whole pixels; its pictures may lie off it.</param>
    private static Effect SpawnEffect(ModPlaying play, Room room, string file, Vector2I at)
    {
        var effect = Effect.Of(FrameTimeline.Read(play.Session.Content, file), PixelPosition.FromWhole(at.X, at.Y));
        Expect.True(room.Spawn(effect), $"{file} is played");
        return effect;
    }

    /// <summary>Launches a shot of the kind at <paramref name="file"/> at <paramref name="at"/> in <paramref name="room"/>, hitting no one.</summary>
    /// <param name="play">The game being played, whose assets the kind of shot is read from.</param>
    /// <param name="room">Where the shot is launched, on the enemies' side and standing still.</param>
    /// <param name="file">The kind of shot, by its path among the game's assets.</param>
    /// <param name="at">Where it is launched from, in the room's whole pixels.</param>
    private static Projectile SpawnShot(ModPlaying play, Room room, string file, Vector2I at)
    {
        Projectile shot = Engine.Actors.ShotType.Read(play.Session.Content, file).Launch(PixelPosition.FromWhole(at.X, at.Y), PixelVelocity.Zero, HitSide.Enemies, null, null);
        Expect.True(room.Spawn(shot), $"{file} is launched");
        return shot;
    }

    /// <summary>What the eye of an eye door spits, forming in the open air above Samus as its eye launches it, by the kind of shot the eye's data gives it.</summary>
    /// <param name="play">The game being played, whose assets the eye's data is read from.</param>
    /// <param name="room">Where the spit is launched; no eye door need be in it.</param>
    private static Projectile SpawnSpit(ModPlaying play, Room room)
    {
        Engine.Content.ContentLibrary content = play.Session.Content;
        Vector2I at = Air(play);
        Projectile spit = Engine.Actors.ShotType.From(content.Data<Rebirth.Values.Game.EyeDoorEyeValues>("enemies/eye_door_eye.json").Shots!["spit"], content)
            .Launch(PixelPosition.FromWhole(at.X, at.Y), PixelVelocity.Zero, HitSide.Enemies, null, null);
        Expect.True(spit is Game.Enemies.EyeDoorSpit, "it is an eye door's spit");
        Expect.True(room.Spawn(spit), "it is spat");
        return spit;
    }

    /// <summary><paramref name="shot"/>, started on the timeline at <paramref name="file"/>, as it goes on to it by itself.</summary>
    /// <param name="shot">A shot in the room, answered again so that a call can go on from it.</param>
    /// <param name="file">The timeline it is put on, by its path among the game's assets.</param>
    private static Projectile PlayedOn(Projectile shot, string file)
    {
        typeof(Projectile).GetMethod("PlayTimeline", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(shot, [file]);
        return shot;
    }

    /// <summary>How many spits the game's shots in depth draw now.</summary>
    /// <param name="play">The game being played, a frame having been drawn; a drop of energy drawn in depth is counted too.</param>
    private static int SpitsInDepth(ModPlaying play) =>
        ((System.Collections.ICollection)typeof(ShotsInDepth).GetField("_spits", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .GetValue(ShotsInDepthLookChecks.DepthOf(play))!).Count;

    /// <summary>Where the middle of the picture <paramref name="effect"/> shows lies, as a look is told it.</summary>
    /// <param name="effect">An effect playing in the room, showing a picture.</param>
    private static (double X, double Y) MiddleOf(Effect effect)
    {
        var middle = (PixelPosition)typeof(SeenEffect).GetProperty("Middle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(effect.Seen)!;
        return (middle.X.ToNumber(), middle.Y.ToNumber());
    }

    /// <summary>Where the middle of the picture <paramref name="shot"/> shows lies, as a look is told it.</summary>
    /// <param name="shot">A shot in the room, showing a picture.</param>
    private static (double X, double Y) ShotMiddleOf(Projectile shot)
    {
        var middle = (PixelPosition)typeof(SeenShot).GetProperty("Middle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(shot.Seen)!;
        return (middle.X.ToNumber(), middle.Y.ToNumber());
    }

    /// <summary>Which frame of a kind's frames held <paramref name="holds"/> shows <paramref name="age"/> updates in, from nought; none before or after them.</summary>
    /// <param name="holds">How many updates each frame is held, in the frames' order.</param>
    /// <param name="age">How many updates have been played since the first frame was shown; below nought before it is.</param>
    private static int? FrameAt(int[] holds, int age)
    {
        if (age < 0)
            return null;
        for (int frame = 0; frame < holds.Length; frame++)
        {
            if (age < holds[frame])
                return frame;
            age -= holds[frame];
        }

        return null;
    }

    /// <summary>How many pixels of the frame <paramref name="frame"/> of shape <paramref name="shape"/> of the mod's picture of <paramref name="kind"/> burn: those drawn whole, as fire is.</summary>
    /// <param name="play">The game being played, whose mod's pictures are read.</param>
    /// <param name="kind">The kind of drawn frames, a key of <see cref="Kinds"/> and the picture's name.</param>
    /// <param name="shape">Which of the shapes the kind is drawn in, from nought; each has two rows of the picture, and the first is counted.</param>
    /// <param name="frame">Which frame of the shape, from nought: its column in the picture.</param>
    private static int Burning(ModPlaying play, string kind, int shape, int frame)
    {
        int size = Kinds[kind].Size;
        Image image = Engine.Content.ContentLibrary.PixelsOf(play.Session.Content.LoadTexture($"looks/blasts/{kind}.png"));
        int burning = 0;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                if (image.GetPixel(frame * size + x, shape * 2 * size + y).A8 == 255)
                    burning++;
            }
        }

        return burning;
    }

    /// <summary>How many blasts the game's shots in depth draw now.</summary>
    /// <param name="play">The game being played, a frame having been drawn.</param>
    private static int BlastsInDepth(ModPlaying play) =>
        ((System.Collections.ICollection)typeof(ShotsInDepth).GetField("_blasts", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .GetValue(ShotsInDepthLookChecks.DepthOf(play))!).Count;

    /// <summary>Switches the 3D effects on or off, as the options menu does, and draws a frame.</summary>
    /// <param name="play">The game being played, whose settings are changed; no update of it is played.</param>
    /// <param name="on">Whether the 3D effects are to show.</param>
    private static void ShowIn3D(ModPlaying play, bool on)
    {
        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = on });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
    }

    /// <summary>The pen of the look of the blasts named <paramref name="name"/>.</summary>
    /// <param name="room">A room entered with the mod on; the check fails where it has no look of the blasts.</param>
    /// <param name="name">The pen's name in the look, such as <c>fire</c>, <c>energy</c> or <c>shatter</c>.</param>
    private static LookPen PenOf(Room room, string name) =>
        (room.FindChild(Blasts, recursive: true, owned: false) ?? throw new CheckFailedException("the mod's look of the blasts is shown")).GetNode<LookPen>(name);

    /// <summary>Each bit of the kind <paramref name="kind"/> thrown in <paramref name="room"/>: its life, its wait and its colours.</summary>
    /// <param name="room">The room whose looks throw them.</param>
    /// <param name="kind">The bits' name in the look, such as <c>spark</c> or <c>rock_chip</c>; one never thrown answers none.</param>
    private static List<(int Life, int Wait, Color[] Colours)> BitsOf(Room room, string kind)
    {
        if (room.FindChild("Bits_" + kind, recursive: true, owned: false) is not LookBits bits)
            return [];
        var list = (System.Collections.IEnumerable)typeof(LookBits).GetField("_bits", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(bits)!;
        return [.. list.Cast<object>().Select(bit => ((int)bit.GetType().GetField("Life")!.GetValue(bit)!, (int)bit.GetType().GetField("Wait")!.GetValue(bit)!,
            (Color[])bit.GetType().GetField("Colours")!.GetValue(bit)!))];
    }

    /// <summary>What <paramref name="pen"/> has had drawn with it this frame: each picture, where it is drawn, the part of the picture drawn and its tint.</summary>
    /// <param name="pen">A pen that draws only pictures; one that has drawn anything else fails the check.</param>
    private static List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> Drawn(LookPen pen)
    {
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;
        return [.. drawn.Cast<object>().Select(each => ((Texture2D)each.GetType().GetProperty("Picture")!.GetValue(each)!, (Rect2)each.GetType().GetProperty("To")!.GetValue(each)!,
            (Rect2)each.GetType().GetProperty("From")!.GetValue(each)!, (Color)each.GetType().GetProperty("Tint")!.GetValue(each)!))];
    }
}

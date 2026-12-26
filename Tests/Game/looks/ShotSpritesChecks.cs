using Engine.Collision;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// Samus's shots are drawn from sprites, not from a picture for each way they fly and each place of their parts: what each
/// timeline names, and that what is shown of it is as many different pictures as there were. That each is the cartridge's
/// picture, pixel for pixel, the extractor holds it to as it writes it.
/// </summary>
public sealed class ShotSpritesChecks
{
    /// <summary>The ways a shot flies, as its timelines are named.</summary>
    private static readonly string[] Ways = ["right", "up_right", "up", "up_left", "left", "down_left", "down", "down_right"];

    /// <summary>
    /// A Missile, a Super Missile and the Power Beam's shot are two drawings each (#5505), one flying straight and one
    /// slanted, each shown another way round for each way it flies.
    /// </summary>
    [Check]
    public void AShotOfTwoDrawingsIsShownTurnedToEachWay()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach (string shot in new[] { "samus/shots/missile", "samus/shots/super_missile", "samus/shots/power/plain" })
        {
            var named = new HashSet<string>(StringComparer.Ordinal);
            var drawn = new HashSet<string>(StringComparer.Ordinal);
            foreach (string way in Ways)
            {
                TimelineStep step = FrameTimeline.Read(content, $"{shot}_{way}.json").Steps.First(step => step.Picture.Length > 0);
                named.Add(step.Picture);
                drawn.Add(ShownNameOf(content, step));
            }

            Expect.Equal(2, named.Count, $"the drawings of {shot}");
            Expect.Equal(8, drawn.Count, $"the pictures shown of the drawings of {shot}");
        }
    }

    /// <summary>
    /// The Wave Beam's shot is one orb of three drawings, moved from side to side, and charged an orb and a starburst (#5502):
    /// flying right, the one sprite swings 16 pixels up and down, and charged the two swing as far apart each way.
    /// </summary>
    [Check]
    public void TheWaveBeamsOrbsAreSpritesThatAreMoved()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach (string beams in new[] { "wave", "ice_wave" })
        {
            string folder = $"samus/shots/{beams}/pictures/";
            foreach (string way in Ways)
            {
                IReadOnlyList<TimelineStep> plain = FrameTimeline.Read(content, $"samus/shots/{beams}/plain_{way}.json").Steps;
                Expect.Equal($"{folder}power_left.png {folder}wave_orb_midway.png {folder}wave_orb_peak.png",
                    string.Join(" ", plain.Select(step => step.Picture).Where(picture => picture.Length > 0).Distinct().Order(StringComparer.Ordinal)), $"{beams} {way}");
                IEnumerable<string> charged = FrameTimeline.Read(content, $"samus/shots/{beams}/charged_{way}.json").Steps
                    .SelectMany(step => step.Pieces?.Select(piece => piece.Picture) ?? [step.Picture]);
                Expect.Equal($"{folder}charged_wave_core.png {folder}charged_wave_core_starburst.png",
                    string.Join(" ", charged.Where(picture => picture.Length > 0).Distinct().Order(StringComparer.Ordinal)), $"{beams} charged {way}");
            }

            IReadOnlyList<TimelineStep> right = FrameTimeline.Read(content, $"samus/shots/{beams}/plain_right.json").Steps;
            Expect.Equal("0 -8 -13 -15 -16 -15 -13 -8 0 8 13 15 16 15 13 8", string.Join(" ", right.Select(step => step.Offset.Y - right[0].Offset.Y)), beams);
            Expect.True(right.All(step => step.Offset.X == right[0].Offset.X), $"{beams} swings straight up and down");
            TimelineStep widest = FrameTimeline.Read(content, $"samus/shots/{beams}/charged_right.json").Steps[8];
            Expect.Equal("0,-16 0,16", string.Join(" ", widest.Pieces!.Select(piece => $"{piece.At.X},{piece.At.Y}")), $"{beams} charged");
        }
    }

    /// <summary>
    /// The Plasma Beam with the Wave Beam is one bar of each kind shown twice, moved apart (#5521), but for the slanted long and
    /// thick bars furthest apart but one, which are drawn otherwise and keep a picture of their own.
    /// </summary>
    [Check]
    public void ThePlasmaBeamWithTheWaveBeamIsOneBarShownTwice()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach (string beams in new[] { "plasma_wave", "plasma_ice_wave" })
        {
            foreach (string way in Ways)
            {
                foreach (string shot in new[] { "plain", "charged" })
                {
                    foreach (TimelineStep step in FrameTimeline.Read(content, $"samus/shots/{beams}/{shot}_{way}.json").Steps.Where(step => step.Pieces is { Count: > 1 }))
                    {
                        Expect.Equal(2, step.Pieces!.Count, $"the bars of {beams} {shot} {way}");
                        Expect.Equal(step.Pieces[0].Picture, step.Pieces[1].Picture, $"{beams} {shot} {way}");
                        Expect.True(step.Pieces[0].At != step.Pieces[1].At, $"the bars of {beams} {shot} {way} lie apart");
                    }
                }

                string[] own = [.. FrameTimeline.Read(content, $"samus/shots/{beams}/charged_{way}.json").Steps
                    .Select(step => Path.GetFileNameWithoutExtension(step.Picture)).Where(picture => picture.Contains("_lobes_", StringComparison.Ordinal)).Distinct().Order(StringComparer.Ordinal)];
                Expect.Equal(way.Contains('_') ? "plasma_wave_down_right_long_lobes_far plasma_wave_down_right_thick_lobes_far" : "", string.Join(" ", own), $"{beams} {way}");
            }
        }
    }

    /// <summary>
    /// The Spazer's shots are one bar of each kind, thin and thick, straight and slanted (#5503), shown three times once they
    /// move apart, the middle one over the outer two; the slanted thick ones it starts as keep a picture each (#5520).
    /// </summary>
    [Check]
    public void TheSpazersShotsAreOneBarShownThreeTimes()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach (string beams in new[] { "spazer", "spazer_ice", "spazer_wave", "spazer_ice_wave" })
        {
            var named = new HashSet<string>(StringComparer.Ordinal);
            foreach (string way in Ways)
            {
                foreach (string shot in new[] { "plain", "charged" })
                {
                    foreach (TimelineStep step in FrameTimeline.Read(content, $"samus/shots/{beams}/{shot}_{way}.json").Steps)
                    {
                        named.Add(Path.GetFileNameWithoutExtension(step.Picture));
                        if (step.Pieces is not { Count: > 1 } bars)
                            continue;
                        Expect.Equal(3, bars.Count, $"the bars of {beams} {shot} {way}");
                        Expect.Equal(1, bars.Select(bar => bar.Picture).Distinct().Count(), $"the sprites of {beams} {shot} {way}");
                        Expect.Equal(3, bars.Select(bar => bar.At).Distinct().Count(), $"the places of the bars of {beams} {shot} {way}");
                    }
                }
            }

            Expect.Equal("charged_spazer_down_right_seed charged_spazer_down_right_thick_seed charged_spazer_horizontal_thick_seed charged_spazer_left_seed "
                + "spazer_startup_down_right_thick_long spazer_startup_down_right_thick_short", string.Join(" ", named.Order(StringComparer.Ordinal)), beams);
        }
    }

    /// <summary>
    /// The charged Plasma Beam's bar is one sprite of which more shows as it grows (#5520): 8, 24, 48 and then all of its 56
    /// pixels, thin and thick alike, always about the shot's place.
    /// </summary>
    [Check]
    public void TheChargedPlasmaBeamsBarIsShownAsFarAsItHasGrown()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach (string beams in new[] { "plasma", "plasma_ice" })
        {
            IReadOnlyList<TimelineStep> steps = FrameTimeline.Read(content, $"samus/shots/{beams}/charged_right.json").Steps;
            string folder = $"samus/shots/{beams}/pictures/";
            for (int step = 0; step < steps.Count; step++)
                Expect.Equal(folder + (step % 2 == 0 ? "plasma_startup_right_full.png" : "plasma_startup_right_thick_full.png"), steps[step].Picture, $"step {step}");
            Expect.Equal("8 8 24 24 48 48 whole whole", string.Join(" ", steps.Select(step => step.Pieces?[0].From?.Width.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "whole")), beams);
            foreach (TimelineStep step in steps.Where(step => step.Pieces is not null))
                Expect.Equal(0, 2 * (step.Offset.X + step.Pieces![0].At.X) + step.Pieces[0].From!.Value.Width, $"the middle of {beams}'s bar");
        }
    }

    /// <summary>
    /// What several beams draw alike is one picture, in the folder of the first of them (#5516): the sparkles the ice shots leave,
    /// the burst and the flare in the Ice Beam's, the flare of the Spazer with the Wave Beam in the Wave Beam's, the bars of
    /// the ice shots with the Spazer and with the Plasma Beam, and in the Plasma Beam's the flare and the straight bars of it with
    /// the Wave Beam. The Spazer with the Ice Beam shows the Ice Beam's flare where the Ice Beam does, and so much of each picture
    /// of the Ice Beam's burst as has the middle of the Spazer's own pictures.
    /// </summary>
    [Check]
    public void WhatSeveralBeamsDrawAlikeIsOnePicture()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        string FoldersOf(string timeline) => string.Join(" ", FrameTimeline.Read(content, timeline).Steps
            .SelectMany(step => step.Pieces?.Select(piece => piece.Picture) ?? [step.Picture]).Where(picture => picture.Length > 0)
            .Select(picture => picture.Split('/')[2]).Distinct().Order(StringComparer.Ordinal));

        foreach (string beams in new[] { "ice", "ice_wave", "spazer_ice", "spazer_ice_wave", "plasma_ice", "plasma_ice_wave" })
            Expect.Equal("ice", FoldersOf($"samus/shots/trails/{beams}/sparkle_ice.json"), $"the sparkles of {beams}");
        foreach ((string beams, string keeper) in new[] { ("ice", "ice"), ("plasma_ice", "ice"), ("spazer_ice", "ice"), ("plasma", "plasma") })
            Expect.Equal(keeper, FoldersOf($"samus/shots/{beams}/burst.json"), $"the burst of {beams}");
        IReadOnlyList<TimelineStep> ice = FrameTimeline.Read(content, "samus/shots/ice/burst.json").Steps, plasmaIce = FrameTimeline.Read(content, "samus/shots/plasma_ice/burst.json").Steps;
        Expect.Equal(string.Join(" ", ice.Select(step => $"{step.Picture} {step.Offset} {step.Updates}")),
            string.Join(" ", plasmaIce.Select(step => $"{step.Picture} {step.Offset} {step.Updates}")), "the bursts of the Ice Beam, and of the Plasma Beam with it");

        foreach (string way in Ways)
        {
            foreach (string shot in new[] { "plain", "charged" })
                Expect.Equal("spazer_ice", FoldersOf($"samus/shots/spazer_ice_wave/{shot}_{way}.json"), $"spazer_ice_wave {shot} {way}");
            // The slanted thick bars it starts as are the Spazer's, and the two bars that no copies make are the Wave Beam's own.
            string charged = FoldersOf($"samus/shots/plasma_ice_wave/charged_{way}.json");
            Expect.Equal(way.Contains('_') ? "plasma_ice plasma_ice_wave spazer_ice" : "plasma_ice", charged, $"plasma_ice_wave charged {way}");
            // Its colourings go by the numbers of each sheet's regions, so a shot's pictures are all of one folder.
            foreach (string shot in new[] { "plain", "charged", "hyper" })
                Expect.Equal(way.Contains('_') ? "plasma_wave" : "plasma", FoldersOf($"samus/shots/plasma_wave/{shot}_{way}.json"), $"plasma_wave {shot} {way}");
        }

        var values = new SamusValues();
        values.Deserialize(content.Read("samus/samus.json", static text => text));
        ChargeFlareData flare = values.ChargeFlare ?? throw new CheckFailedException("She has no flare.");
        foreach ((string beams, string keeper) in new[]
                 {
                     ("ice_wave", "ice"), ("plasma_ice", "ice"), ("plasma_ice_wave", "ice"), ("spazer_ice_wave", "ice"), ("spazer_ice", "ice"),
                     ("spazer_wave", "wave"), ("plasma", "plasma"), ("plasma_wave", "plasma"),
                 })
            Expect.Equal($"samus/shots/{keeper}/pictures", flare.Pictures[beams].Folder, $"the flare of {beams}");

        FlarePicturesData iceFlare = flare.Pictures["ice"], shared = flare.Pictures["spazer_ice"];
        Expect.Equal((iceFlare.X, iceFlare.Y), (shared.X, shared.Y), "where the flare of spazer_ice lies");
        foreach (string picture in flare.Main.Steps.Select(step => step.Picture!)
                     .Concat(flare.SlowLeft.Steps.Concat(flare.FastLeft.Steps).SelectMany(step => step.Pieces!).Select(piece => piece.Picture)).Distinct())
            Expect.False(content.Has($"samus/shots/spazer_ice/pictures/{picture}.png"), $"spazer_ice has a {picture} of its own");

        // The canvas of the Spazer's own pictures is as that of the Spazer with the Ice Beam, and its flare says where it lies.
        FlarePicturesData own = flare.Pictures["spazer"];
        Vector2 middle = new Vector2(own.X, own.Y) + content.LoadTexture($"{own.Folder}/{flare.Main.Steps[0].Picture}.png").GetSize() / 2;
        foreach (TimelineStep step in FrameTimeline.Read(content, "samus/shots/spazer_ice/burst.json").Steps)
        {
            var visual = new ActorVisual();
            visual.Bind(content);
            visual.Show(step);
            Expect.Equal(middle, visual.ShownMiddle, $"the middle of {step.Picture} in the burst of spazer_ice");
            visual.Free();
        }
    }

    /// <summary>The name of the picture a visual draws of a step.</summary>
    /// <param name="content">The library its pictures are read from.</param>
    /// <param name="step">The step.</param>
    private static string ShownNameOf(ContentLibrary content, TimelineStep step)
    {
        var visual = new ActorVisual();
        visual.Bind(content);
        visual.Show(step);
        string name = visual.ShownName;
        visual.Free();
        return name;
    }

    /// <summary>
    /// A shot no wall stops is seen until its picture reaches the edge of the room it goes out over, and it goes on unseen, what it
    /// leaves with it; one that comes in over an edge is seen all the way.
    /// </summary>
    [Check]
    public void AShotIsNotSeenPastTheRoomsEdges()
    {
        const string beam = "enemies/walking_pirate_green/laser_left.json";
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Engine.World.Room room = play.Enter("rooms/crateria/green_pirates_shaft.room", "ToTerminator");
        Projectile Sent(int x, int across)
        {
            Projectile shot = Projectiles.Of(new Hit(1, HitSide.Player, new HitKind("beam")), PixelPosition.FromWhole(x, 1200), new PixelVelocity(Pixels.FromWhole(across), Pixels.Zero),
                new ProjectileSettings { Timeline = beam, MeetingTerrain = ProjectileTerrain.PassesThrough, ViewMargin = -1 }, room.Player);
            room.Spawn(shot);
            return shot;
        }

        Projectile goes = Sent(60, -2), comes = Sent(-40, 2);
        bool seen = false;
        for (int update = 0; update < 60; update++)
        {
            play.Run(1);
            Expect.False(goes.HasEnded || comes.HasEnded, "they fly on");
            var shown = goes.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().Single();
            double left = goes.Position.X.Whole + shown.ShownMiddle.X - (shown.ShownPicture?.GetWidth() ?? 0) / 2.0;
            Expect.Equal(left >= 0, shown.Visible, $"going out, its picture's edge at {left}");
            Expect.True(comes.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().Single().Visible, $"coming in, at {comes.Position.X.Whole}");
            seen |= shown.Visible;
        }

        Expect.True(seen && goes.Position.X.Whole < -40, "it is seen in the room, and goes on past it");
    }
}

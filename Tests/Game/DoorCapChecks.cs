using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Godot;
using Rebirth.Values;

namespace Game.Tests;

/// <summary>Checks of how the caps of doors are drawn.</summary>
public sealed class DoorCapChecks
{
    /// <summary>
    /// A cap is one picture for each colouring the sets of graphics draw it in, not one for each set (#5514): most sets show
    /// the plain one, and the few that draw a cap in colours of their own, or the grey one otherwise, show theirs.
    /// </summary>
    [Check]
    public void ACapIsOnePictureForEachColouringOfIt()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        (string Graphics, string Colour, string Look, string Picture)[] cases =
        [
            ("upper_crateria", "blue", "closed", "plain/closed.png"), ("tourian", "blue", "closed", "plain/closed.png"),
            ("crocomire", "blue", "closed", "crocomire/closed.png"), ("wrecked_ship_map_power_off", "blue", "closed", "wrecked_ship_map_power_off/closed.png"),
            ("upper_crateria", "red", "closed", "plain/red_closed.png"), ("wrecked_ship_map_power_off", "red", "closed", "wrecked_ship_map_power_off/red_closed.png"),
            ("wrecked_ship_map_power_off", "green", "closed", "plain/green_closed.png"), ("crocomire", "green", "closed", "crocomire/green_closed.png"),
            ("wrecked_ship_map_power_off", "yellow", "closed", "plain/yellow_closed.png"), ("crocomire", "yellow", "closed", "crocomire/yellow_closed.png"),
            ("upper_crateria", "grey", "sealed", "plain/grey_closed.png"), ("kraid", "grey", "sealed", "kraid/grey_closed.png"),
            ("kraid", "grey", "open", "plain/clear.png"), ("crocomire", "grey", "open", "crocomire/clear.png"),
        ];
        foreach ((string graphics, string colour, string look, string picture) in cases)
        {
            string shown = content.Data<BarrierValues>($"objects/door_cap_{colour}_left.json").Timelines![look].Steps[0].Picture!;
            Expect.Equal($"objects/door_cap/{picture}", content.DrawnWith(graphics).Named(shown), $"the {colour} cap, {look}, in {graphics}");
        }
    }

    /// <summary>
    /// A cap is drawn once, facing left, and shown turned for each other way it faces, over the four blocks it stands in
    /// (#5504).
    /// </summary>
    [Check]
    public void ACapIsOneDrawingTurnedTheWayItFaces()
    {
        ContentLibrary content = ContentLibrary.ForProject().DrawnWith("upper_crateria");
        (string Way, PictureTurn Turn)[] ways =
        [
            ("left", PictureTurn.None), ("right", PictureTurn.FlipX), ("up", PictureTurn.SwapAxes), ("down", PictureTurn.SwapAxes | PictureTurn.FlipY),
        ];
        foreach (string colour in new[] { "blue", "red", "green", "yellow", "grey" })
        {
            foreach ((string way, PictureTurn turn) in ways)
            {
                BarrierValues cap = content.Data<BarrierValues>($"objects/door_cap_{colour}_{way}.json"), left = content.Data<BarrierValues>($"objects/door_cap_{colour}_left.json");
                Box solid = cap.Colliders!["Solid"];
                foreach ((string look, TimelineData written) in cap.Timelines!)
                {
                    FrameTimeline timeline = FrameTimeline.From(written);
                    Expect.Equal(string.Join(", ", left.Timelines![look].Steps.Select(step => step.Picture)),
                        string.Join(", ", timeline.Steps.Select(step => step.Picture)), $"{colour} {way} {look}");
                    foreach (TimelineStep step in timeline.Steps)
                    {
                        var visual = new ActorVisual();
                        visual.Bind(content);
                        visual.Show(step);
                        Expect.Equal(turn, step.Turn, $"{colour} {way} {look}");
                        Expect.Equal(new Vector2(solid.Width, solid.Height), visual.ShownPicture!.GetSize(), $"the size of {colour} {way} {look}");
                        Expect.Equal(new Vector2(solid.Left + solid.Width / 2f, solid.Top + solid.Height / 2f), visual.ShownMiddle, $"the middle of {colour} {way} {look}");
                        visual.Free();
                    }
                }
            }
        }
    }
}

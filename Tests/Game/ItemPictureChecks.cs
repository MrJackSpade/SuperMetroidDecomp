using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;
using Godot;
using Rebirth.Values;

namespace Game.Tests;

/// <summary>Checks of the pictures items and their shells show, named once for each colouring the sets of graphics draw them in (#5515).</summary>
public sealed class ItemPictureChecks
{
    /// <summary>The sets of graphics of the rooms with an item, any of which a randomizer game may lay any item in, and whether one of those rooms has an item in a shell.</summary>
    private static readonly (string Graphics, bool Shells)[] Sets =
    [
        ("crocomire", false), ("green_blue_brinstar", true), ("heated_norfair", true), ("lower_crateria", true), ("old_tourian", false),
        ("red_brinstar_kraid", true), ("sandless_maridia", true), ("sandy_maridia", true), ("unheated_norfair", true), ("upper_crateria", false),
        ("wrecked_ship_power_off", true), ("wrecked_ship_power_on", true),
    ];

    /// <summary>Every item, by the name of its type.</summary>
    private static readonly string[] Items =
    [
        "bombs", "charge_beam", "energy_tank", "grapple_beam", "gravity_suit", "hi_jump_boots", "ice_beam", "missile_tank", "morph_ball", "plasma_beam",
        "power_bomb_tank", "reserve_tank", "screw_attack", "space_jump", "spazer_beam", "speed_booster", "spring_ball", "super_missile_tank", "varia_suit",
        "wave_beam", "xray_scope",
    ];

    /// <summary>Every look of every item, and of the shell where a set has one, is a picture a block in size, with something in it, in every set it may lie in.</summary>
    [Check]
    public void EveryItemIsPicturedInEverySetItMayLieIn()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach ((string graphics, bool shells) in Sets)
        {
            ContentLibrary drawn = content.DrawnWith(graphics);
            foreach (string item in Items)
                ArePictures(drawn, FrameTimeline.Read(drawn, ItemType.Read(drawn, $"items/{item}.json").Timeline), $"{item} in {graphics}");
            if (!shells)
                continue;
            foreach ((string look, TimelineData written) in drawn.Data<BarrierValues>("objects/item_shell.json").Timelines!)
                ArePictures(drawn, FrameTimeline.From(written), $"the shell, {look}, in {graphics}");
        }
    }

    /// <summary>
    /// Sets that draw an item alike show the one picture, and a set that draws one otherwise a picture of its own: Crocomire's
    /// room shows Brinstar's Bombs and its own Wave Beam. What every set draws alike has a name with no colouring.
    /// </summary>
    [Check]
    public void SetsThatDrawAnItemAlikeShowOnePicture()
    {
        (string Graphics, string Picture, string Shown)[] shown =
        [
            ("crocomire", "items/{colouring:item}/bombs_primary.png", "items/brinstar_and_crocomire/bombs_primary.png"),
            ("green_blue_brinstar", "items/{colouring:item}/bombs_primary.png", "items/brinstar_and_crocomire/bombs_primary.png"),
            ("crocomire", "items/{colouring:wave_beam}/wave_beam_primary.png", "items/crocomire/wave_beam_primary.png"),
            ("green_blue_brinstar", "items/{colouring:wave_beam}/wave_beam_primary.png", "items/brinstar/wave_beam_primary.png"),
            ("old_tourian", "items/hi_jump_boots_primary.png", "items/hi_jump_boots_primary.png"),
            ("wrecked_ship_power_on", "objects/item_shell/{colouring:item_shell}/chozo_orb_dim.png", "objects/item_shell/heated_norfair_and_wrecked_ship/chozo_orb_dim.png"),
        ];
        ContentLibrary content = ContentLibrary.ForProject();
        foreach ((string graphics, string picture, string name) in shown)
        {
            ContentLibrary drawn = content.DrawnWith(graphics);
            Expect.Equal(name, drawn.Named(picture), graphics);
            Expect.True(drawn.Has(picture), $"{graphics} has {name}");
        }
    }

    /// <summary>Every step of <paramref name="timeline"/> that shows a picture shows one a block in size with something in it.</summary>
    /// <param name="drawn">The library of the set of graphics it is drawn in.</param>
    /// <param name="timeline">The timeline.</param>
    /// <param name="what">What it is of, for a failure.</param>
    private static void ArePictures(ContentLibrary drawn, FrameTimeline timeline, string what)
    {
        foreach (TimelineStep step in timeline.Steps.Where(step => step.Picture.Length > 0))
        {
            using Image picture = drawn.LoadTexture(step.Picture).GetImage();
            Expect.Equal(new Vector2I(16, 16), picture.GetSize(), $"the size of {drawn.Named(step.Picture)}, {what}");
            Expect.True(picture.GetUsedRect().HasArea(), $"{drawn.Named(step.Picture)}, {what}, shows something");
        }
    }
}

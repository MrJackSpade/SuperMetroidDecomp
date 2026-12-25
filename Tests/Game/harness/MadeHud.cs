using Engine.Content;

namespace Game.Tests;

/// <summary>
/// A mod made here whose look is a style of the HUD, for what the game does with a mod's style whoever made it: it lays the HUD in
/// from the display's edges and shows it as it is, curves the band messages are on, tells of a station's work, and draws the pages
/// of words, whose lines it is told.
/// </summary>
public static class MadeHud
{
    /// <summary>The style, as the player's settings keep it.</summary>
    public const string Style = "looks/made_hud/look.json";

    /// <summary>The look's data.</summary>
    private const string Data = """
        {
          "of": "hud",
          "hud": {
            "name": "MADE", "inset": 2, "countdown": { "top": 26, "under_map": 64 }, "curves_banners": true,
            "tells_done": ["save_completed", "energy_recharge_completed", "missile_recharge_completed", "map_data_access_completed"]
          },
          "pens": { "glass": { "depth": "over_hud", "shader": "looks/made_hud/glass.gdshader", "covers": "view", "reads_hud": true } },
          "code": "looks/made_hud/look.luau"
        }
        """;

    /// <summary>The look's code, which gives the pen <c>glass</c> how many lines a page has.</summary>
    private const string Code = """
        return { draw_page = function(self, page) self:pen("glass"):set("part_count", #page.lines) end }
        """;

    /// <summary>The pen's shader, which shows the HUD as it is.</summary>
    private const string Glass = """
        shader_type canvas_item;
        uniform sampler2D hud_picture : filter_nearest;
        uniform float part_count = 0.0;
        void fragment() { COLOR = texture(hud_picture, SCREEN_UV); }
        """;

    /// <summary>The mod's files, for a play that installs them once begun (<see cref="PlayedGame.InstallMade"/>).</summary>
    /// <param name="tellsWork">Whether the mod also has a station's message that its work is done left out, as its look tells of it.</param>
    public static (string Path, string Text)[] Files(bool tellsWork = false) =>
    [
        (Style, Data), ("looks/made_hud/look.luau", Code), ("looks/made_hud/glass.gdshader", Glass),
        .. tellsWork ? [("decisions.json", """{ "hud_tells_work_done": true }""")] : Array.Empty<(string, string)>(),
    ];

    /// <summary>Installs the mod in <paramref name="mods"/>.</summary>
    /// <param name="mods">The store it is added to.</param>
    public static void Install(InstalledMods mods) => MadeMod.Install(mods, Files());

    /// <summary>How many lines of a page the look was told of in the frame drawn last.</summary>
    /// <param name="stage">The stage the page is drawn on.</param>
    public static float LinesOn(Engine.Looks.HudStage stage) => (float)new ShownLook(stage).Pen("glass").Given("part_count");
}

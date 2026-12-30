namespace Rebirth.Values.Game;

/// <summary>The numbers of the title's lit entrance, which is not the cartridge's: when each part of it comes, how loud it is heard and how its lights lie. It goes by updates, sixty to a second.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class TitleEntranceData
{
    /// <summary>When REBIRTH strikes in, in seconds: well after the logo has opened, burned and cooled.</summary>
    public double RebirthAt { get; set; }

    /// <summary>How long the logo takes to open under the theme, in seconds: one beat of it.</summary>
    public double LogoOpensOnTheBeat { get; set; }

    /// <summary>How long the logo burns under the theme before it has cooled, in seconds: as long as the first bar's chord rings.</summary>
    public double LogoCoolsOnTheBeat { get; set; }

    /// <summary>The update of the opening the theme starts on.</summary>
    public int OpeningThemeStart { get; set; }

    /// <summary>The update of the entrance the screens' buzz starts on.</summary>
    public int BuzzUpdate { get; set; }

    /// <summary>How much louder than its file the theme plays.</summary>
    public float ThemeGain { get; set; }

    /// <summary>The larva's cry as it comes up in the tank by its own glow, by the name of the game's sound.</summary>
    public string CrySound { get; set; } = "";

    /// <summary>How much louder than the game plays it the larva's cry is heard.</summary>
    public float CryGain { get; set; }

    /// <summary>How many updates the theme takes to dip to half as the larva's showing swells in.</summary>
    public int ThemeDipDown { get; set; }

    /// <summary>How many updates the theme takes to come back from its dip.</summary>
    public int ThemeDipUp { get; set; }

    /// <summary>How many updates past the boom the larva shows on the theme starts to come back from its dip.</summary>
    public int ThemeDipBackAfter { get; set; }

    /// <summary>The update of the entrance the lamps' sound starts on: as they first light.</summary>
    public int LampsUpdate { get; set; }

    /// <summary>How far either side of the column the wall's blue strips are lit once they are all on, in pixels.</summary>
    public float NeonReachWhole { get; set; }

    /// <summary>How long the capsule's cold has been pouring as the entrance begins, in seconds.</summary>
    public double FogLyingFor { get; set; }

    /// <summary>How much the capsule's cold moves in the entrance, once it lies.</summary>
    public float EntranceFogStir { get; set; }

    /// <summary>How thick the cold lies under the logo, as a share of the opening's.</summary>
    public float EntranceFogThick { get; set; }

    /// <summary>How far round the capsule its light catches the cold under the logo, in pixels.</summary>
    public float EntranceFogNear { get; set; }

    /// <summary>When the larva starts to come up in its tank, in seconds into the entrance.</summary>
    public double LarvaRises { get; set; }

    /// <summary>How strongly the tank is picked out while it stands alone in the dark.</summary>
    public double TankAlone { get; set; }

    /// <summary>How long REBIRTH takes to drop onto the logo, in seconds.</summary>
    public double StrikeDrop { get; set; }

    /// <summary>How much bigger than itself REBIRTH starts as it drops onto the logo.</summary>
    public double StrikeGrowth { get; set; }

    /// <summary>How far REBIRTH and the logo are knocked as it lands, in whole pixels, two updates each: down, then shaking out.</summary>
    public List<PlaceData> StrikeShake { get; set; } = [];

    /// <summary>Where the theme's loop begins, in seconds of it.</summary>
    public double ThemeLoopBegin { get; set; }

    /// <summary>Where the theme's loop ends, in seconds of it.</summary>
    public double ThemeLoopEnd { get; set; }

    /// <summary>How soon into the rest the first happening may come, in seconds.</summary>
    public double FirstEventAfter { get; set; }

    /// <summary>Within how long after that the first happening comes, in seconds.</summary>
    public double FirstEventWithin { get; set; }

    /// <summary>How long the lab takes to power down as the title is left, in updates.</summary>
    public int PowerDownUpdates { get; set; }

    /// <summary>The update of the power-down the screen starts to fade on.</summary>
    public int PowerDownFadeFrom { get; set; }

    /// <summary>The update of the power-down PRESS START and the corner go out on.</summary>
    public int PowerDownPromptOut { get; set; }

    /// <summary>How dark the larva's unlit shape is drawn, 0 being black.</summary>
    public float LarvaShapeShade { get; set; }

    /// <summary>How much of the larva's unlit shape shows, the rest being what lies behind it showing through.</summary>
    public float LarvaShapeShown { get; set; }

    /// <summary>The larva's rim's colour, the tank's cold light, and how much of it shows while the larva is unlit.</summary>
    public TitleRimData LarvaRim { get; set; } = new();

    /// <summary>Where the logo opens from, in pixels across the standard screen: its middle.</summary>
    public float LogoMiddle { get; set; }

    /// <summary>How far to each side of its middle the logo has opened once it is all but open, in pixels: half the width of a display 320 wide.</summary>
    public float LogoHalfWidest { get; set; }

    /// <summary>How far to each side the logo is open once it is open, in pixels: past the widest display.</summary>
    public float LogoFar { get; set; }
}

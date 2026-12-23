using Engine.Ui;
using Engine.Looks;
using Engine.Mods;

namespace Game;

/// <summary>Her energy as a look of the HUD sees it that draws its tanks in the game's place (#5311): the tanks the game would have drawn, the two figures it draws, and nothing to change.</summary>
/// <param name="hud">The HUD, whose energy as it was last drawn is read each time the look asks, and with which this view of it goes.</param>
[ModKind("seen_energy", ForLooks = true)]
public sealed partial class SeenEnergy(Hud hud) : IViewOf
{
    /// <inheritdoc/>
    public Godot.GodotObject Seen => hud;

    /// <summary>How much energy there is; while the figures roll to it, the tanks and the figures are those of the value they have got to.</summary>
    [ForMods]
    private int Amount => hud.EnergyShown.Amount;

    /// <summary>The tanks as the game would draw them now, the first to fill first; none while there are none.</summary>
    [ForMods]
    internal IReadOnlyList<HudTank> Tanks => hud.EnergyTanks;

    /// <summary>What a full tank is drawn with.</summary>
    [ForMods]
    internal HudTankLook FullTank => hud.EnergyTank(full: true);

    /// <summary>What an empty tank is drawn with.</summary>
    [ForMods]
    internal HudTankLook EmptyTank => hud.EnergyTank(full: false);

    /// <summary>The two figures as the game draws them now, the tens first; one turning into another is the one going.</summary>
    [ForMods]
    internal IReadOnlyList<HudFigure> Figures
    {
        get
        {
            Hud.EnergyDrawn drawn = hud.EnergyShown;
            int over = Math.Max(0, drawn.Whole) % Hud.EnergyPerTank;
            return [Figure(over / 10, drawn.On.All[drawn.Figures]), Figure(over % 10, drawn.On.All[drawn.Figures + 1])];

            HudFigure Figure(int shows, HudDrawing.Drawn at) =>
                new(shows, at.Area.Position.X, at.Area.Position.Y, LookColour.Of(at.Colour));
        }
    }

    /// <summary>The colour a leading nought is drawn in: dimmed in the weapon readout's figures, and the second figure's own in the strip's.</summary>
    [ForMods]
    private LookColour LeadingNoughtColour
    {
        get
        {
            Hud.EnergyDrawn drawn = hud.EnergyShown;
            Godot.Color colour = drawn.On.All[drawn.Figures + 1].Colour;
            return LookColour.Of(drawn.Readout is null ? colour : WeaponReadoutRules.Snap(EnergyReadout.Dimmed(colour)));
        }
    }
}

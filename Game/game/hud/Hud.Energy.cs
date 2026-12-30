using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Engine.Values;
using Godot;

namespace Game;

/// <content>
/// Her energy as it was last drawn, as the look of a mod's style is told of it and may draw its tanks.
/// </content>
public partial class Hud
{
    /// <summary>What a look draws her energy's tanks in their place by, after <c>draw_</c>.</summary>
    private const string EnergyName = "energy";

    /// <summary>
    /// Her energy's tanks as the look of a mod's style may draw them in their place (<c>draw_energy</c>), made only where it does: where
    /// that does not have the game's own drawn, the HUD shows the rest of itself, her energy's figures among it, without them, from the same frame.
    /// </summary>
    /// <param name="hud">The HUD they are part of, whose drawing leaves them out while a look draws them.</param>
    private sealed class DrawnTanks(Hud hud) : IDrawnByLook
    {
        /// <inheritdoc/>
        public string LookName => EnergyName;

        /// <inheritdoc/>
        public object Seen { get; } = new SeenEnergy(hud);

        /// <inheritdoc/>
        public void ShowOwn(bool shown) => hud.HudCanvasNode.Rest(shown || hud._energyDrawn is not { } drawn ? null : (drawn.From, drawn.Figures));
    }

    /// <summary>
    /// Her energy as it was last drawn: how much she has, the value it shows as, how many tanks are shown, and from which place; where its tanks and then
    /// its two figures begin among what was drawn, one after the other; how many reserve tanks are drawn, and where the mark that they
    /// refill it by themselves is among what was drawn, if it is; and the readout's look where it is in its figures.
    /// </summary>
    /// <param name="Amount">How much energy she had, tanks and all.</param>
    /// <param name="Shown">The value its tanks and figures were drawn at: what she had, or, while it rolls there, where it had got to, between two whole values.</param>
    /// <param name="Tanks">How many tanks were shown, full or empty.</param>
    /// <param name="Left">What was added to each tank's place, the display's left edge and the style's inset.</param>
    /// <param name="On">The drawing they are in.</param>
    /// <param name="From">Which of the things on it is the first tank, or the first figure where there are none.</param>
    /// <param name="Figures">Which of them is the first of the two figures.</param>
    /// <param name="Reserves">How many reserve tanks are drawn beside them.</param>
    /// <param name="Auto">Which of the things drawn is the mark that they refill it by themselves; null where it is not drawn.</param>
    /// <param name="Readout">What the readout is drawn with, where the figures are its; null where they are the strip's.</param>
    internal sealed record EnergyDrawn(int Amount, double Shown, int Tanks, Vector2I Left, HudDrawing On, int From, int Figures, int Reserves, int? Auto, ReadoutLook? Readout)
    {
        /// <summary>The whole value its tanks are full or empty by, and its figures show or are turning from.</summary>
        public int Whole => (int)Math.Floor(Shown);
    }

    /// <summary>Her energy as it was last drawn with the look of a mod's style; null with the game's own styles.</summary>
    private EnergyDrawn? _energyDrawn;

    /// <summary>Her energy's tanks, for a look to draw in their place; null until a look of the room gives the function that does.</summary>
    private DrawnTanks? _drawnTanks;

    /// <summary>Her energy as it was last drawn, with the look of a mod's style.</summary>
    internal EnergyDrawn EnergyShown => _energyDrawn ?? throw new InvalidOperationException("The HUD has not shown itself with a look yet.");

    /// <summary>The tanks her energy is shown in, with the look of a mod's style: each where it was last drawn, and whether full.</summary>
    internal IReadOnlyList<HudTank> EnergyTanks
    {
        get
        {
            EnergyDrawn drawn = EnergyShown;
            return [.. Enumerable.Range(0, drawn.Tanks).Select(tank =>
            {
                Vector2I at = drawn.Left + (drawn.Readout is { } look ? EnergyReadout.TankAt(look.Data.Energy, tank) : _tankPlaces[tank]);
                return new HudTank(tank < drawn.Whole / Tank.Energy, at.X, at.Y);
            })];
        }
    }

    /// <summary>Her energy as it was last drawn, as the look of a mod's style is told of it: with the rest of what the HUD shows.</summary>
    private HudEnergy EnergySeen
    {
        get
        {
            EnergyDrawn drawn = EnergyShown;
            HudTankLook tank = EnergyTank(full: true);
            return new HudEnergy(
                [.. EnergyTanks.Select(each => new LookRect(each.X, each.Y, tank.Width, tank.Height))],
                [Within(drawn.Figures), Within(drawn.Figures + 1)],
                drawn.Readout is { } look ? [.. Enumerable.Range(0, drawn.Reserves).Select(reserve => ReserveIn(look.Data.Energy, reserve))] : [],
                drawn.Auto is { } auto ? Within(auto) : null, drawn.Amount, drawn.Shown);

            // What is drawn there, within its edge.
            LookRect Within(int at)
            {
                Rect2I area = EnergyReadout.InsideOf(drawn.On.All[at]);
                return new LookRect(area.Position.X, area.Position.Y, area.Size.X, area.Size.Y);
            }

            LookRect ReserveIn(ReadoutEnergyData data, int reserve)
            {
                Vector2I at = drawn.Left + EnergyReadout.ReserveAt(data, reserve);
                return new LookRect(at.X, at.Y, data.Square, data.Square);
            }
        }
    }

    /// <summary>What a <paramref name="full"/> tank of her energy is drawn with, or an empty one, with the look of a mod's style: the readout's square, or the strip's picture.</summary>
    /// <param name="full">True for a tank that holds its hundred, false for one that holds none.</param>
    internal HudTankLook EnergyTank(bool full)
    {
        EnergyDrawn drawn = EnergyShown;
        if (drawn.Readout is { } look)
            return new HudTankLook(null, look.Data.Energy.Square, look.Data.Energy.Square, LookColour.Of(WeaponReadoutRules.Snap(new Color(full ? look.Data.Tank : look.Data.EmptyTank))), null);
        ContentLibrary content = _content!;
        string picture = _styles!.Pictures[full ? _tankFull : _tankEmpty];
        Vector2 size = content.LoadTexture(picture).GetSize();
        return new HudTankLook(picture, size.X - 2, size.Y - 2, LookColour.Of(Colors.White), drawn.On.All[drawn.Figures].Glows ? content.MapOf(picture, "glow") : null);
    }
}

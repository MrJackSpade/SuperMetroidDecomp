using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The sprite colours a room graphics set's load leaves, and the palette row each enemy drawn under it draws in (#1512),
/// which the set's sheets are coloured in. Each member's sixteen colours are loaded into the row its record names, record
/// after record, so a later record loading a row overwrites an earlier one, as on the cartridge.
/// </summary>
internal sealed partial class LoadedSetColours
{
    /// <summary>The colours in one sprite palette row.</summary>
    internal const int RowColours = 16;

    /// <summary>The set's rows.</summary>
    private readonly GraphicsSetRows rows;

    /// <summary>Keeps the loaded colours and the set's rows.</summary>
    /// <param name="spriteColours">The eight sprite rows' colours, sixteen each; kept, not copied.</param>
    /// <param name="rows">The row each enemy draws in.</param>
    private LoadedSetColours(RgbColor[] spriteColours, GraphicsSetRows rows)
    {
        SpriteColours = spriteColours;
        this.rows = rows;
    }

    /// <summary>The eight sprite rows' colours, sixteen each, as the set's load leaves them.</summary>
    internal RgbColor[] SpriteColours { get; }

    /// <summary>The colours set <paramref name="set"/>'s load leaves, from the extracted palettes in <paramref name="inputs"/>.</summary>
    /// <param name="inputs">The extracted artwork, which holds the room load's base colours and the enemies' palettes.</param>
    /// <param name="set">The set's records.</param>
    /// <exception cref="InvalidDataException">A member has no palette.</exception>
    internal static LoadedSetColours Of(EnemySheetInputs inputs, RoomEnemyGraphicsSetMembers set)
    {
        Ensure.NotNull(inputs);
        Ensure.NotNull(set);
        RgbColor[] colours = RoomLoadPalettes.SpriteColours(inputs.Palettes);
        foreach (RoomEnemyGraphicsSetMember record in set.Records.Span)
            record.PaletteIn(inputs.Enemies).Colours.CopyTo(colours.AsSpan(record.PaletteRow * RowColours, RowColours));
        return new LoadedSetColours(colours, new GraphicsSetRows(set));
    }

    /// <summary>The row <paramref name="enemy"/> draws in under the set (<see cref="GraphicsSetRows.RowOf"/>).</summary>
    /// <param name="enemy">The enemy, loaded by the set or not.</param>
    internal int RowOf(EnemyDefinitionId enemy) => rows.RowOf(enemy);

    /// <summary>Whether the set loads <paramref name="enemy"/> (<see cref="GraphicsSetRows.Loads"/>).</summary>
    /// <param name="enemy">The enemy looked for among the set's records.</param>
    internal bool Loads(EnemyDefinitionId enemy) => rows.Loads(enemy);

    /// <summary>The set's colours with row <paramref name="row"/> holding <paramref name="replaced"/> from its colour <paramref name="first"/> on.</summary>
    /// <param name="row">The sprite palette row, 0 through 7; any other throws.</param>
    /// <param name="first">The first colour of the row replaced.</param>
    /// <param name="replaced">The colours put there.</param>
    /// <returns>A new array; the set's own colours are left as they are.</returns>
    internal RgbColor[] With(int row, int first, ReadOnlySpan<RgbColor> replaced)
    {
        RgbColor[] colours = [.. SpriteColours];
        replaced.CopyTo(colours.AsSpan(Ensure.BetweenInclusive(0, 7, row) * RowColours + first, replaced.Length));
        return colours;
    }
}

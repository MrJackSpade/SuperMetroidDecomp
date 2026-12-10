namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>
/// Every family of sheets, composed from the cartridge's decoded parts all at once, before anything is cut from them.
/// </summary>
/// <remarks>
/// They are composed in one step that comes first, and never on first use: each family's composition runs its
/// pieces on every core, and a loop whose pieces waited on a family being composed held the threads that composition
/// needed, which left it composing on one thread (#4774).
/// </remarks>
/// <param name="Sprites">The sprite sheets.</param>
/// <param name="RoomBlocks">The room block sheets and background images, with what each pictures.</param>
/// <param name="BossBodies">The bosses' body sheets, with the manifest of their frames.</param>
/// <param name="Enemies">The enemy sheets, with the manifest of which rooms draw which.</param>
internal sealed partial record ComposedSheetFamilies(
    IReadOnlyList<Artwork.NamedConvertedSheet> Sprites,
    RoomBlockSheetFamily.ComposedFamily RoomBlocks,
    BossBodySheetFamily.ComposedFamily BossBodies,
    Enemies.EnemySheetComposition Enemies)
{
    /// <summary>Composes every family of sheets from <paramref name="cartridge"/>'s decoded parts, the families at once.</summary>
    internal static ComposedSheetFamilies Compose(DecodedCartridge cartridge)
    {
        Artwork.NamedConvertedSheet[]? sprites = null;
        RoomBlockSheetFamily.ComposedFamily? roomBlocks = null;
        BossBodySheetFamily.ComposedFamily? bossBodies = null;
        Enemies.EnemySheetComposition? enemies = null;
        Parallel.Invoke(
            ExtractionWork.WhereCalled,
            () => sprites = SpriteSheetFamily.Compose(cartridge),
            () => roomBlocks = RoomBlockSheetFamily.Compose(cartridge),
            () => bossBodies = BossBodySheetFamily.Compose(cartridge),
            () => enemies = EnemySheetFamily.Compose(cartridge));
        return new ComposedSheetFamilies(sprites!, roomBlocks!, bossBodies!, enemies!);
    }
}

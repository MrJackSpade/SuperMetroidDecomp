using SuperMetroid.AssetExtraction.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// What the cartridge holds, decoded: each part when first asked for, once, on whichever thread asks first, and kept. The
/// Rebirth game's assets are made from these parts, and what composes their sheets reads the parts themselves: nothing decoded is written out to be read back.
/// The sheets are not parts: they are composed all at once from the parts, before anything is written from them
/// (<see cref="SheetFamilies.ComposedSheetFamilies"/>).
/// </summary>
internal sealed partial class DecodedCartridge
{
    /// <summary>The starting gameplay colours and the common sprite colours.</summary>
    private readonly Lazy<GameplayBasePalette> _gameplayBasePalettes;

    /// <summary>The enemies', bosses' and areas' artwork.</summary>
    private readonly Lazy<Enemies.DecodedEnemyArtwork> _enemyArtwork;

    /// <summary>The standard OBJ page.</summary>
    private readonly Lazy<Rooms.Artwork.RoomCharacterAtlas> _standardObjects;

    /// <summary>The rooms' characters.</summary>
    private readonly Lazy<Rooms.RoomCharacterAtlases> _roomCharacters;

    /// <summary>The rooms' block compositions.</summary>
    private readonly Lazy<Rooms.RoomMetatileCatalog> _roomBlocks;

    /// <summary>The rooms' base palettes.</summary>
    private readonly Lazy<Rooms.RoomStaticPalettes> _roomPalettes;

    /// <summary>The rooms' background tilemaps.</summary>
    private readonly Lazy<Rooms.RoomBackgroundTilemaps> _roomBackgrounds;

    /// <summary>The scrolling-sky pages.</summary>
    private readonly Lazy<Rooms.RoomSkyTilemaps> _roomSkies;

    /// <summary>The opening cinematic's characters, layouts, Mode 7 maps, sprite compositions and colours.</summary>
    private readonly Lazy<Frontend.Intro.Artwork.DecodedIntroCinematicArtwork> _intro;

    /// <summary>The ending's maps and sprite compositions, with the object characters they draw.</summary>
    private readonly Lazy<Frontend.Ending.Artwork.DecodedEndingObjectArtwork> _endingObjects;

    /// <summary>The maps and characters of the ending's turning (Mode 7) floors, and the reward icon's.</summary>
    private readonly Lazy<Frontend.Ending.EndingFloorCharacters> _endingFloors;

    /// <summary>The map and menu presentation.</summary>
    private readonly Lazy<Frontend.Map.DecodedAreaMapPresentation> _maps;

    /// <summary>The projectile presentation: beams, trails, the grapple beam, and their colours and compositions.</summary>
    private readonly Lazy<Samus.DecodedProjectileArtwork> _projectiles;

    /// <summary>Samus's body, with everything linked to it.</summary>
    private readonly Lazy<Samus.SamusBodyDecode> _samusBody;

    /// <summary>What each retail level's blocks initially show.</summary>
    private readonly Lazy<SuperMetroid.Core.Rooms.RoomLevelArtworks> _roomLayouts;

    /// <summary>Each retail level's typed terrain and where its rooms' door blocks lead.</summary>
    private readonly Lazy<SuperMetroid.Core.Rooms.LevelData.RoomLevelStreams> _roomTerrain;

    /// <summary>The documents of the room objects' pictured frames, which <see cref="_roomObjectPictures"/> is decoded with.</summary>
    private readonly Lazy<Rooms.RoomObjectFramePictures> _roomObjectFrames;

    /// <summary>The room objects' pictured frames, and so the blocks they write.</summary>
    private readonly Lazy<Rooms.RoomObjectVisualCatalogSet> _roomObjectPictures;


    /// <summary>What the X-ray Scope reveals, and the special rooms' overlays.</summary>
    private readonly Lazy<SuperMetroid.Core.Samus.Abilities.Artwork.XrayRevealBlocks> _xrayReveals;

    /// <summary>Every block each tileset's rooms show, gathered from the other parts rather than read from the cartridge.</summary>
    private readonly Lazy<Rooms.RoomBlockInventory> _roomBlockInventory;

    /// <summary>Decodes the parts of <paramref name="cartridge"/>, each as it is first asked for.</summary>
    /// <param name="cartridge">The cartridge's address space, kept for as long as parts may still be asked for.</param>
    internal DecodedCartridge(CartridgeAddressSpace cartridge)
    {
        Cartridge = Ensure.NotNull(cartridge);
        _gameplayBasePalettes = new(() => GameplayBasePaletteDecoder.Decode(Cartridge));
        _enemyArtwork = new(() => Enemies.EnemyTileArtworkDecoder.Decode(Cartridge));
        _standardObjects = new(() => StandardObjectArtworkDecoder.Decode(Cartridge));
        _roomCharacters = new(() => Rooms.RoomArtworkDecoder.Characters(Cartridge));
        _roomBlocks = new(() => Rooms.RoomArtworkDecoder.Blocks(Cartridge));
        _roomPalettes = new(() => Rooms.RoomArtworkDecoder.Palettes(Cartridge));
        _roomBackgrounds = new(() => Rooms.RoomArtworkDecoder.Backgrounds(Cartridge));
        _roomSkies = new(() => Rooms.RoomArtworkDecoder.Skies(Cartridge));
        _intro = new(() => Frontend.Intro.IntroArtworkDecoder.Decode(Cartridge));
        _endingObjects = new(() => Frontend.Ending.EndingArtworkDecoder.Objects(Cartridge));
        _endingFloors = new(() => Frontend.Ending.EndingArtworkDecoder.Floors(Cartridge));
        _maps = new(() => Frontend.Map.MapPresentationDecoder.Decode(Cartridge));
        _projectiles = new(() => Samus.ProjectileArtworkDecoder.Decode(Cartridge));
        _samusBody = new(() => Samus.SamusBodyArtworkDecoder.Decode(Cartridge));
        _roomLayouts = new(() => Rooms.RoomLevelArtworkExtractor.Decode(Cartridge));
        _roomTerrain = new(() => Rooms.RoomLevelStreamExtractor.Decode(Cartridge));
        _roomObjectFrames = new(() => Rooms.RoomObjectFramePictures.Decode(Cartridge));
        _roomObjectPictures = new(() => Rooms.RoomObjectVisualCatalogSet.Decode(Cartridge, RoomObjectFrames));
        _xrayReveals = new(() => Samus.XrayRevealExtractor.Decode(Cartridge));
        _roomBlockInventory = new(() => Rooms.RoomBlockInventory.Decode(this));
    }

    /// <summary>The cartridge the parts are decoded from; it is read, never written.</summary>
    internal CartridgeAddressSpace Cartridge { get; }

    /// <summary>The starting gameplay colours and the common sprite colours, which pre-colour the sheets that show them.</summary>
    internal GameplayBasePalette GameplayBasePalettes => _gameplayBasePalettes.Value;

    /// <summary>The enemies', bosses' and areas' artwork, which composes their sheets.</summary>
    internal Enemies.DecodedEnemyArtwork EnemyArtwork => _enemyArtwork.Value;

    /// <summary>The standard OBJ page, which the enemies' and Samus's sheets draw shared objects from.</summary>
    internal Rooms.Artwork.RoomCharacterAtlas StandardObjects => _standardObjects.Value;

    /// <summary>The rooms' characters, which the block sheets and backgrounds are composed from.</summary>
    internal Rooms.RoomCharacterAtlases RoomCharacters => _roomCharacters.Value;

    /// <summary>The rooms' block compositions, which the block sheets are composed from.</summary>
    internal Rooms.RoomMetatileCatalog RoomBlocks => _roomBlocks.Value;

    /// <summary>The rooms' base palettes, which colour the block sheets.</summary>
    internal Rooms.RoomStaticPalettes RoomPalettes => _roomPalettes.Value;

    /// <summary>The rooms' background tilemaps, which the backgrounds' pictures are composed from.</summary>
    internal Rooms.RoomBackgroundTilemaps RoomBackgrounds => _roomBackgrounds.Value;

    /// <summary>The scrolling-sky pages, which the sky's pictures are composed from.</summary>
    internal Rooms.RoomSkyTilemaps RoomSkies => _roomSkies.Value;

    /// <summary>
    /// The opening cinematic, which its own sheets are composed from; Samus's sheets are pre-coloured from its colours too.
    /// </summary>
    internal Frontend.Intro.Artwork.DecodedIntroCinematicArtwork Intro => _intro.Value;

    /// <summary>The ending's object characters, maps and sprite compositions, which its pictures and sheets are composed from.</summary>
    internal Frontend.Ending.Artwork.DecodedEndingObjectArtwork EndingObjects => _endingObjects.Value;

    /// <summary>The ending's escape, planet-explosion and reward-icon artwork, which its turning floors' sheets are pictured from.</summary>
    internal Frontend.Ending.EndingFloorCharacters EndingFloors => _endingFloors.Value;

    /// <summary>The map and menu presentation, which the screens', menus' and HUD's sheets are composed from.</summary>
    internal Frontend.Map.DecodedAreaMapPresentation Maps => _maps.Value;

    /// <summary>
    /// The projectile presentation, with the beam, trail and grapple characters, the beam colours and the compositions,
    /// which the projectile, grapple, Samus and frozen-enemy sheets are composed and pre-coloured from.
    /// </summary>
    internal Samus.DecodedProjectileArtwork Projectiles => _projectiles.Value;

    /// <summary>
    /// Samus's body with everything linked to it, which her sheets are composed and pre-coloured from and of which the game
    /// binds her frames, placements, death steps and arm cannon.
    /// </summary>
    internal Samus.SamusBodyDecode SamusBody => _samusBody.Value;

    /// <summary>What each retail level's blocks initially show, which the block inventory reads.</summary>
    internal SuperMetroid.Core.Rooms.RoomLevelArtworks RoomLayouts => _roomLayouts.Value;

    /// <summary>Each retail level's typed terrain and where its rooms' door blocks lead.</summary>
    internal SuperMetroid.Core.Rooms.LevelData.RoomLevelStreams RoomTerrain => _roomTerrain.Value;

    /// <summary>The documents of the room objects' pictured frames, each under the directory the assets keep it in.</summary>
    internal Rooms.RoomObjectFramePictures RoomObjectFrames => _roomObjectFrames.Value;

    /// <summary>The room objects' pictured frames, from which the extractor learns the blocks they write (#1636).</summary>
    internal Rooms.RoomObjectVisualCatalogSet RoomObjectPictures => _roomObjectPictures.Value;

    /// <summary>The X-ray presentation: what it reveals and the special rooms' overlays.</summary>
    internal SuperMetroid.Core.Samus.Abilities.Artwork.XrayRevealBlocks XrayReveals => _xrayReveals.Value;

    /// <summary>Every block each tileset's rooms show, which the block sheets are composed for.</summary>
    internal Rooms.RoomBlockInventory RoomBlockInventory => _roomBlockInventory.Value;
}

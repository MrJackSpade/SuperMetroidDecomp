using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Escape;
using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What is shown over play: the strip across the top of the screen, the escape's countdown, and the areas' maps.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The path in the tree of a picture of the HUD's strip.</summary>
    /// <param name="image">The picture.</param>
    private static string HudPicturePath(HudImage image) => $"hud/{EngineSheets.FileName(image.FrameName)}.png";

    /// <summary>Writes the HUD's data file and pictures, and each area's map as the HUD and as the pause screen show it.</summary>
    private void WriteHud()
    {
        const string folder = "hud";
        ScreenContent screens = _cartridge.Maps.Game;
        GameplayHudPresentation hud = screens.GameplayHud;
        string Picture(HudImage image) => SharedSprite(SpriteSheetId.PauseHud, image.FrameName, HudPicturePath(image));
        static Point Corner(PlacedHudImage placed) => At(placed.Corner.X, placed.Corner.Y);

        // The copy of a picture of the strip's that the styles other than CLASSIC draw over the room (#5128).
        string OffPath(HudImage image) => $"{folder}/floating/{EngineSheets.FileName(image.FrameName)["hud_".Length..]}.png";
        string Copy(HudImage image)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.PauseHud, image.FrameName);
            string path = OffPath(image);
            WriteOff(path, pixels, width, height);
            GlowOff(path, pixels, width, height);
            return path;
        }

        // The glow map alone of what the strip draws as a figure, which those styles write as text (#5395).
        void FigureGlow(HudImage image)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.PauseHud, image.FrameName);
            GlowOff(OffPath(image), pixels, width, height);
        }

        // A picture of the strip's, with its copy beside it.
        string Copied(HudImage image)
        {
            Copy(image);
            return Picture(image);
        }

        // What the strip draws as it is drawn off it: its black, the ground it is drawn on, clear; and, where it is edged, a
        // dark edge a pixel wide about the rest, so that the picture is a pixel larger each way. Black is the ground and
        // nothing else: on the cartridge's HUD every black pixel is colour 3 of the digits', the tanks' and AUTO's colour
        // groups, which paint nothing but that ground, and no picture has black ink. The colour's number alone cannot say so,
        // as the icons' groups paint their ink in colour 3 (#5157).
        static (RgbaPixel[] Pixels, int Width, int Height) OffTheStrip(ReadOnlySpan<RgbaPixel> pixels, int width, int height, bool edged)
        {
            int edge = edged ? 1 : 0, across = width + 2 * edge, down = height + 2 * edge;
            bool[] inked = new bool[across * down];
            var drawn = new RgbaPixel[across * down];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    RgbaPixel pixel = pixels[y * width + x];
                    if (pixel.A == 0 || pixel == new RgbaPixel(0, 0, 0, 255))
                        continue;
                    (inked[(y + edge) * across + x + edge], drawn[(y + edge) * across + x + edge]) = (true, pixel);
                }
            }

            for (int y = 0; edged && y < down; y++)
            {
                for (int x = 0; x < across; x++)
                {
                    bool beside = false;
                    for (int by = Math.Max(0, y - 1); by <= Math.Min(down - 1, y + 1); by++)
                    {
                        for (int bx = Math.Max(0, x - 1); bx <= Math.Min(across - 1, x + 1); bx++)
                            beside |= inked[by * across + bx];
                    }

                    if (beside && !inked[y * across + x])
                        drawn[y * across + x] = StripEdge;
                }
            }

            return (drawn, across, down);
        }

        // Writes what the strip draws as it is drawn off it, with its edge.
        void WriteOff(string path, ReadOnlySpan<RgbaPixel> pixels, int width, int height)
        {
            (RgbaPixel[] drawn, int across, int down) = OffTheStrip(pixels, width, height, edged: true);
            _tree.WritePicture(path, across, down, drawn, PictureSource.Made($"{Path.GetFileNameWithoutExtension(path)} of the HUD's strip, its black clear and a dark edge about it"));
        }

        // What is edged is drawn in the HUD's own parts, which the visor lights by their glow maps.
        void GlowOff(string path, ReadOnlySpan<RgbaPixel> pixels, int width, int height)
        {
            (RgbaPixel[] drawn, int across, int down) = OffTheStrip(pixels, width, height, edged: true);
            WriteGlow(path, drawn, across, down);
        }

        // Its background is the old game's top row and the rows under it, as one picture.
        (RgbaPixel[] top, int topWidth, int topHeight) = _sheets.SpritePixels(SpriteSheetId.PauseHud, GameplayHudPresentation.TopRow.Image.FrameName);
        (RgbaPixel[] rest, int restWidth, int restHeight) = _sheets.SpritePixels(SpriteSheetId.PauseHud, GameplayHudPresentation.Template.Image.FrameName);
        if (topWidth != restWidth || GameplayHudPresentation.TopRow.Corner != default || GameplayHudPresentation.Template.Corner != new Position16<ScreenPixels>(0, topHeight))
            throw new InvalidDataException("The HUD's top row and the rows under it do not lie one over the other, as this takes them to.");
        var template = new RgbaPixel[topWidth * (topHeight + restHeight)];
        top.CopyTo(template, 0);
        rest.CopyTo(template, top.Length);
        WriteStrip(folder + "/template.png", template, topWidth, Corner(hud.EnergyCount(0).First()));
        WriteOwn();
        WriteOwnLetterings();

        for (int numeral = 0; numeral < GameplayHudDefinitions.Numerals; numeral++)
            FigureGlow(new HudEnergyDigitImage(numeral));

        WriteStripFigures();

        var tankPlaces = new List<Point>();
        for (int tank = 0; tank < GameplayHudDefinitions.EnergyTankCount; tank++)
            tankPlaces.Add(Corner(hud.EnergyTank(tank, HudEnergyTank.Full)));

        // Where a count's first digit goes: the old game lays a count of nothing out from there. VARIA's max ammo
        // display (#3031) widens a count of two digits to three, a digit to the left, once it reaches a hundred.
        HudCounterData Counter(HudAmmoCounter counter)
        {
            PlacedHudImage[] placed = [.. hud.Ammo(counter, 0)];
            return new HudCounterData { X = placed[0].Corner.X, Y = placed[0].Corner.Y, Digits = placed.Length, MostDigits = MaxAmmoDigits };
        }

        // An icon she has shows over the background, lit when it is what she has selected.
        (string Selects, HudIcon Icon)[] selectable =
        [
            ("missiles", HudIcon.Missile), ("super_missiles", HudIcon.SuperMissile), ("power_bombs", HudIcon.PowerBomb),
            ("grapple_beam", HudIcon.Grapple), ("xray_scope", HudIcon.XRay),
        ];
        // VARIA's max ammo display (#3031): an ammunition's cell shows the most she can carry in small digits on its top
        // row, its icon redrawn one row high on the row under, and the count under that. The small digits lie from the
        // icon's left, as many as the icon is wide, and a third a digit further left from a hundred.
        var icons = new Dictionary<string, HudIconData>(StringComparer.Ordinal);
        var maxCounters = new Dictionary<string, HudCounterData>(StringComparer.Ordinal);
        foreach ((string selects, HudIcon icon) in selectable)
        {
            PlacedHudImage plain = hud.Icon(icon, added: true, HudIconShade.Deselected)
                ?? throw new InvalidDataException($"The HUD shows nothing for {icon} when she has it.");
            PlacedHudImage lit = hud.Icon(icon, added: true, HudIconShade.Selected)
                ?? throw new InvalidDataException($"The HUD shows nothing for {icon} when it is selected.");
            var at = new HudIconData { X = plain.Corner.X, Y = plain.Corner.Y };
            if (VariaMaxAmmoDisplay.Icons.Contains(icon))
            {
                int width = VariaMaxAmmoDisplay.IconTiles(icon).Count;
                maxCounters[selects] = new HudCounterData
                {
                    X = plain.Corner.X,
                    Y = plain.Corner.Y,
                    Digits = width,
                    MostDigits = MaxAmmoDigits,
                };
                at.Y = plain.Corner.Y + MaxAmmoDigitWidth;
                at.Picture = Copied(new HudMaxAmmoIconImage(icon, HudIconShade.Deselected));
                at.SelectedPicture = Copied(new HudMaxAmmoIconImage(icon, HudIconShade.Selected));
            }
            else
            {
                at.Picture = Copied(plain.Image);
                at.SelectedPicture = Copied(lit.Image);
            }

            icons[selects] = at;
        }

        for (int numeral = 0; numeral < GameplayHudDefinitions.Numerals; numeral++)
        {
            FigureGlow(new HudMaxAmmoDigitImage(numeral, HudIconShade.Deselected));
            FigureGlow(new HudMaxAmmoDigitImage(numeral, HudIconShade.Selected));
        }

        PlacedHudImage full = hud.AutoReserve(HudReserveIndicator.Filled);
        var reserve = new HudReserveData { X = full.Corner.X, Y = full.Corner.Y };
        HudImage empty = hud.AutoReserve(HudReserveIndicator.Empty).Image;
        // The sign's glow map is of the whole of it, AUTO between its arrows and all, as the lights of the two meet.
        string Sign(HudImage image, string lettering)
        {
            (RgbaPixel[] whole, int width, int height) = _sheets.SpritePixels(SpriteSheetId.PauseHud, image.FrameName);
            GlowOff(OffPath(image), whole, width, height);
            (string sign, RgbaPixel[] arrows) = WriteReserveSign(image, lettering);
            WriteOff(OffPath(image), arrows, width, height);
            return sign;
        }

        reserve.Full = Sign(full.Image, StripAutoFull);
        reserve.Empty = Sign(empty, StripAutoEmpty);
        reserve.Cleared = Picture(hud.AutoReserve(HudReserveIndicator.Cleared).Image);

        PlacedHudImage hidden = hud.MinimapCell(default, MinimapHiddenCell.Instance);

        // What the cartridge's strip alone draws: her energy's word, whose glow map is made from where the word begins, as it is
        // written from there; and the map's edges, its top and its right, which lie just outside the map's cells.
        RgbaPixel[] Part(int x, int y, int width, int height) =>
            [.. Enumerable.Range(0, width * height).Select(at => template[(y + at / width) * topWidth + x + at % width])];
        int mapWidth = GameplayHudDefinitions.MinimapSize.X * GameplayHudDefinitions.MinimapSquarePixels, mapHeight = GameplayHudDefinitions.MinimapSize.Y * GameplayHudDefinitions.MinimapSquarePixels, mapLeft = hidden.Corner.X, mapTop = hidden.Corner.Y;
        Point energyAt = Corner(hud.EnergyCount(0).First());
        int wordWidth = energyAt.X - StripEnergyColumn;
        GlowOff($"{folder}/floating/energy_label.png", Part(StripEnergyColumn, energyAt.Y, wordWidth, Cell), wordWidth, Cell);
        RgbaPixel[] border = Part(mapLeft, mapTop - 1, mapWidth + 1, mapHeight + 1);
        for (int y = 1; y <= mapHeight; y++)
            border.AsSpan(y * (mapWidth + 1), mapWidth).Clear();
        (RgbaPixel[] edges, int edgesWidth, int edgesHeight) = OffTheStrip(border, mapWidth + 1, mapHeight + 1, edged: false);
        _tree.WritePicture($"{folder}/floating/map_border.png", edgesWidth, edgesHeight, edges, PictureSource.Made("map_border of the HUD's strip, its black clear"));

        // The countdown: its label and digits lie about one place, each by the point of its picture the old game puts there.
        EscapeTimerPresentation timer = screens.EscapeTimer;
        Point TimerAt(EscapeTimerAnchor anchor, EscapeTimerGlyph glyph)
        {
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(SpriteSheetId.EscapeTimer, EscapeTimerComposition.FrameName(glyph));
            return At(timer.anchors[anchor].X - originX, timer.anchors[anchor].Y - originY);
        }

        EscapeTimerGlyph nought = EscapeTimerComposition.DigitGlyph(0);

        var data = new HudValues();
        data.AreaFolder = folder + "/areas";
        data.Template = folder + "/template.png";
        data.TankFull = Copied(new HudEnergyTankImage(HudEnergyTank.Full));
        data.TankEmpty = Copied(new HudEnergyTankImage(HudEnergyTank.Empty));
        data.TankPlaces = tankPlaces;
        data.EnergyAt = Corner(hud.EnergyCount(0).First());
        data.Counters = new(StringComparer.Ordinal)
        {
            ["missiles"] = Counter(HudAmmoCounter.Missiles),
            ["super_missiles"] = Counter(HudAmmoCounter.SuperMissiles),
            ["power_bombs"] = Counter(HudAmmoCounter.PowerBombs),
        };
        data.Icons = icons;
        data.MaxCounters = maxCounters;
        data.AutoReserve = reserve;
        data.MinimapAt = Corner(hidden);
        data.MinimapBacking = Picture(hidden.Image);
        // TIME, and the marks of its minutes and seconds under it, are written over the label's outline (#4829); the
        // figures are a lettering of their own, a figure every step of the timer's.
        string labelFrame = EscapeTimerComposition.FrameName(EscapeTimerGlyph.Label);
        (string label, List<PlacedWordsData> labelWords) = CutWords(SpriteSheetId.EscapeTimer, labelFrame, $"{folder}/timer_{EngineSheets.FileName(labelFrame)}.png",
        [
            new WordArt(0, 0, 3, 1, "TIME", LetterInk.AllButDarkest, "hud_timer_time", "hud_timer", ClearUnder: true),
            new WordArt(2, 1, 1, 1, "\u2032", LetterInk.AllButDarkest, "hud_timer_minutes", "hud_timer", ClearUnder: true),
            new WordArt(5, 1, 1, 1, "\u2033", LetterInk.AllButDarkest, "hud_timer_seconds", "hud_timer", ClearUnder: true),
        ]);
        string figures = CellLettering(SpriteSheetId.EscapeTimer, [.. Enumerable.Range(0, 10).Select(digit => EscapeTimerComposition.FrameName(EscapeTimerComposition.DigitGlyph(digit)))],
            "0123456789", $"{folder}/timer_figures", timer.DigitSpacing);
        data.Timer = new HudTimerData
        {
            Label = label,
            LabelWords = labelWords,
            LabelAt = TimerAt(EscapeTimerAnchor.Label, EscapeTimerGlyph.Label),
            Figures = figures,
            MinutesAt = TimerAt(EscapeTimerAnchor.Minutes, nought),
            SecondsAt = TimerAt(EscapeTimerAnchor.Seconds, nought),
            HundredthsAt = TimerAt(EscapeTimerAnchor.Centiseconds, nought),
        };
        _tree.WriteData("hud/hud.json", data.Serialize());

        // The map as the HUD shows it, VARIA's tiles in the HUD's colours, and as the pause screen does, in VARIA's.
        CheckMapsNeverWrap();
        RgbaPixel[] HudCell(VariaMapTile tile, MinimapShade shade)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.PauseHud, new HudVariaMinimapCellImage(tile, shade).FrameName);
            if (width != VariaMap.TilePixels || height != VariaMap.TilePixels)
                throw new InvalidDataException($"The HUD's picture of the map tile {tile.Name} is {width} by {height}, not {VariaMap.TilePixels} square.");
            return pixels;
        }

        // Both maps draw the doors alike (#4522).
        Func<AreaId, List<AreaMarkerData>> doors = DoorMarkers();
        WriteAreaMaps(
            screens, folder + "/areas",
            new AreaMapLook(
                area => WriteMapSheets(
                    $"{folder}/areas/{Named(area)}", TilesOf(area),
                    tile => HudCell(tile, MinimapShade.Explored), tile => VariaMap.MinimapUnexplored(tile, HudCell(tile, MinimapShade.Unexplored)),
                    tile => HudCell(tile, MinimapShade.SamusLocation), VariaMap.MinimapFillPixels),
                mark => Picture(new HudVariaMinimapMarkImage(mark))),
            null, doors);
        WriteAreaMaps(
            screens, "areas", PauseMapLook(),
            (area, revealedBy) => AreaMapLabels(screens, area, revealedBy, MapSpriteScreen.Pause),
            // The map stations' signs and the ship's, drawn after them, are the cartridge's pause map's ($82:B672, #4801,
            // #4972); VARIA's tiles show the save stations and those that refill her.
            area => [.. doors(area), .. StationMarkers(screens, area, MapStationKind.Map, MapSpriteScreen.Pause, SharedMarkersFolder),
                .. MapLandmarks.ShowsGunship(area) ? [ShipMarker(screens, MapSpriteScreen.Pause, SharedMarkersFolder)] : (AreaMarkerData[])[]]);
    }

    /// <summary>
    /// How the pause screen and the map of a saved game draw an area's map: VARIA's tiles in its colours, explored and
    /// not yet, of one set for every area's map on both (#5556), and the item marks in the colour of its explored tiles' marks.
    /// </summary>
    private AreaMapLook PauseMapLook()
    {
        string Mark(VariaMapMark mark) => _pauseMarks.GetOrAdd(mark, _ => new Lazy<string>(() =>
        {
            string path = $"areas/marks/{EngineSheets.FileName(mark.ToString())}.png";
            _tree.WritePicture(path, VariaMap.TilePixels, VariaMap.TilePixels, VariaMap.PauseMarkPixels(mark), PictureSource.Made($"VARIA's map mark {mark}, drawn in its colours"));
            return path;
        })).Value;

        return new AreaMapLook(_ => _pauseMapSheets.Value, Mark);
    }

    /// <summary>
    /// The one set of small pictures the pause screen's maps and the saved game's are drawn from
    /// (<see cref="WritePauseMapSheets"/>), written once by whichever map first asks.
    /// </summary>
    private readonly Lazy<AreaMapSheets> _pauseMapSheets;

    /// <summary>
    /// Writes the pause screen's small pictures: those of every tile any area's map shows. Each area's file lists them all, as
    /// the sheets are the same ones whichever area's file names them.
    /// </summary>
    private AreaMapSheets WritePauseMapSheets() => WriteMapSheets(
        "areas/cells", VariaMap.Tiles(),
        tile => VariaMap.PausePixels(tile, explored: true), tile => VariaMap.PausePixels(tile, explored: false), null, VariaMap.PauseFillPixels);

    /// <summary>Each of VARIA's tiles that an area's map shows, once.</summary>
    /// <param name="area">The area; one with no map has none.</param>
    private static IReadOnlyList<VariaMapTile> TilesOf(AreaId area) => [.. VariaMap.Cells(area).Values.Distinct()];

    /// <summary>
    /// Writes the sheets of small pictures that cells of a map are drawn from, each a strip of the same drawings in the same
    /// order. A drawing is on them once (#5556): a tile that is another turned, on every one of the sheets alike, has that
    /// one's place and says its turn. The one drawn is the first by the tiles' numbers and then by their names, so of a tile
    /// and it turned over, the tile as it is.
    /// </summary>
    /// <param name="path">What the sheets' paths begin with, which the name of what each shows follows.</param>
    /// <param name="tiles">The tiles, each once, in any order.</param>
    /// <param name="explored">The pixels of a tile once its cell is explored.</param>
    /// <param name="unexplored">The pixels of a tile shown by the map station alone.</param>
    /// <param name="here">The pixels of a tile as the cell Samus is in, or null for a map that shows it no differently.</param>
    /// <param name="fill">The pixels of a tile that its fill, such as a hot room's, colours.</param>
    private AreaMapSheets WriteMapSheets(
        string path, IReadOnlyList<VariaMapTile> tiles, Func<VariaMapTile, RgbaPixel[]> explored, Func<VariaMapTile, RgbaPixel[]> unexplored,
        Func<VariaMapTile, RgbaPixel[]>? here, Func<VariaMapTile, RgbaPixel[]> fill)
    {
        // Each drawing kept, in every one of its shades: explored, unexplored, its fill and, where the map has it, here.
        var drawings = new List<RgbaPixel[][]>();
        var places = new Dictionary<string, TilePlaceData>(StringComparer.Ordinal);
        foreach (VariaMapTile tile in tiles.OrderBy(tile => tile.Number).ThenBy(tile => tile.Name, StringComparer.Ordinal))
        {
            RgbaPixel[][] shades = here is null ? [explored(tile), unexplored(tile), fill(tile)] : [explored(tile), unexplored(tile), fill(tile), here(tile)];
            var place = new TilePlaceData { Column = drawings.Count, Row = 0 };
            for (int column = 0; column < drawings.Count; column++)
            {
                if (TurnMaking(shades, drawings[column]) is not { } turn)
                    continue;
                place.Column = column;
                if (turn != PictureTurn.None)
                    place.Turn = (int)turn;
                break;
            }

            if (place.Column == drawings.Count)
                drawings.Add(shades);
            places[tile.Name] = place;
        }

        // An area with no map (the station above Zebes) still has its sheets, of no drawings.
        const int size = VariaMap.TilePixels;
        int across = Math.Max(1, drawings.Count);
        string Sheet(string shade, int at)
        {
            string sheet = $"{path}_{shade}.png";
            var strip = new RgbaPixel[across * size * size];
            for (int column = 0; column < drawings.Count; column++)
            {
                for (int y = 0; y < size; y++)
                    drawings[column][at].AsSpan(y * size, size).CopyTo(strip.AsSpan((y * across + column) * size, size));
            }

            _tree.WritePicture(sheet, across * size, size, strip, PictureSource.Made($"a strip of an area map's tiles, each drawing once, in VARIA's {shade} colours"));
            return sheet;
        }

        return new AreaMapSheets(Sheet("explored", 0), Sheet("unexplored", 1), here is null ? null : Sheet("here", 3), Sheet("fill", 2), places);
    }

    /// <summary>The first turn that makes <paramref name="drawing"/> show <paramref name="shown"/>, pixel for pixel in every shade; null where none does.</summary>
    /// <param name="shown">A map's tile in each of its shades, row by row.</param>
    /// <param name="drawing">Another, in the same shades in the same order.</param>
    private static PictureTurn? TurnMaking(RgbaPixel[][] shown, RgbaPixel[][] drawing)
    {
        var turned = new RgbaPixel[VariaMap.TilePixels * VariaMap.TilePixels];
        foreach (PictureTurn turn in PictureTurns.All)
        {
            bool same = true;
            for (int shade = 0; same && shade < shown.Length; shade++)
            {
                PictureTurns.Turn<RgbaPixel>(drawing[shade], VariaMap.TilePixels, VariaMap.TilePixels, turn, turned);
                same = turned.AsSpan().SequenceEqual(shown[shade]);
            }

            if (same)
                return turn;
        }

        return null;
    }

    /// <summary>
    /// The pictures of the item marks the pause screen's map and the saved game's both show (<see cref="PauseMapLook"/>),
    /// each drawn once by whichever map first asks.
    /// </summary>
    private readonly System.Collections.Concurrent.ConcurrentDictionary<VariaMapMark, Lazy<string>> _pauseMarks = new();

    /// <summary>
    /// How one of the maps draws an area: the sheets of small pictures its cells are drawn from, and the file of each item
    /// mark's picture.
    /// </summary>
    /// <param name="Sheets">Writes an area's sheets, where they are not written yet, and says where they are.</param>
    /// <param name="Mark">Writes an item mark's picture and gives its path.</param>
    private sealed partial record AreaMapLook(Func<AreaId, AreaMapSheets> Sheets, Func<VariaMapMark, string> Mark);

    /// <summary>The sheets of small pictures cells of a map are drawn from, by their paths, all laid out alike.</summary>
    /// <param name="Explored">The sheet of explored cells.</param>
    /// <param name="Unexplored">The sheet of cells the map station alone shows.</param>
    /// <param name="Here">The sheet of the cell Samus is in, or null for a map that shows it no differently.</param>
    /// <param name="Fill">The sheet of what each tile's fill colours.</param>
    /// <param name="Tiles">Where on the sheets each tile's drawing is, and how it is turned to show the tile, by the tile's name.</param>
    private sealed partial record AreaMapSheets(string Explored, string Unexplored, string? Here, string Fill, Dictionary<string, TilePlaceData> Tiles);

    /// <summary>
    /// The colour an explored cell's fill shows in where it is not the look's own: a room whose heat burns Samus red
    /// (#4524), a cell its area's map station does not reveal green, as a secret (#4525). Both are Metroid: Zero
    /// Mission's, sampled from the owner's picture of its map (the owner's, 2026-12-04). A secret heated cell is a secret.
    /// A cell lying fully underwater blue (#4541): the cartridge's own map blue, pause palette $B6:F000 line 3 colour 1,
    /// $44E5, the fill it gives a cell its map station revealed that is not yet explored ("just reuse the original cart
    /// blue", the owner's, 2026-12-04). A secret underwater cell is a secret too.
    /// </summary>
    private const string HeatedFill = "f0654b", SecretFill = "45ad5e", UnderwaterFill = "29398b";

    /// <summary>
    /// Where every item lies on the map: for each area, each cell holding items and the names the items are
    /// remembered taken under, as their rooms give them.
    /// </summary>
    private static Dictionary<AreaId, Dictionary<Position16<MapTiles>, SortedSet<string>>> ItemCells()
    {
        var cells = new Dictionary<AreaId, Dictionary<Position16<MapTiles>, SortedSet<string>>>();
        foreach ((SuperMetroid.Core.Rooms.RoomDefinition room, SuperMetroid.Core.World.RoomStates.RoomStateSettings state) in EngineLayouts.States())
        {
            foreach (SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPlacement placement in state.ObjectPopulation.Placements.ToArray())
            {
                if (placement.Setup is not SuperMetroid.Core.Rooms.RoomObjects.CollectibleSetup collectible)
                    continue;
                var place = new Position16<MapTiles>(
                    room.MapPosition.X + placement.Block.X / BlocksPerScreen, room.MapPosition.Y + placement.Block.Y / BlocksPerScreen);
                if (!cells.TryGetValue(room.Area, out Dictionary<Position16<MapTiles>, SortedSet<string>>? area))
                    cells[room.Area] = area = [];
                if (!area.TryGetValue(place, out SortedSet<string>? items))
                    area[place] = items = new SortedSet<string>(StringComparer.Ordinal);
                items.Add(EngineSheets.FileName(collectible.Collected.Location.Name));
            }
        }

        return cells;
    }

    /// <summary>How many blocks across and down a room's screen is, which a cell of the map is.</summary>
    private const int BlocksPerScreen = 16;

    /// <summary>
    /// Each area's cells covered by a room whose heat burns Samus: a room any of whose versions, entered by any door,
    /// starts the heat colour effect. The map draws their fill red (#4524).
    /// </summary>
    private static Dictionary<AreaId, HashSet<Position16<MapTiles>>> HeatedCells()
    {
        var cells = new Dictionary<AreaId, HashSet<Position16<MapTiles>>>();
        foreach (IGrouping<SuperMetroid.Core.Rooms.RoomDefinition, (SuperMetroid.Core.Rooms.RoomDefinition Room, SuperMetroid.Core.World.RoomStates.RoomStateSettings State)> room in EngineLayouts.States().GroupBy(placed => placed.Room))
        {
            if (!room.Any(placed => (placed.State.Fx?.Effects ?? []).Any(effect => effect.ColourEffects.Contains(SuperMetroid.Core.Fx.ColourEffects.ColourEffectId.SamusInHeat))))
                continue;
            if (!cells.TryGetValue(room.Key.Area, out HashSet<Position16<MapTiles>>? area))
                cells[room.Key.Area] = area = [];
            for (int down = 0; down < room.Key.Size.Y; down++)
            {
                for (int across = 0; across < room.Key.Size.X; across++)
                    area.Add(new Position16<MapTiles>(room.Key.MapPosition.X + across, room.Key.MapPosition.Y + down));
            }
        }

        return cells;
    }

    /// <summary>How many lines down a room's screen is, which a cell of the map is.</summary>
    private const int LinesPerScreen = 256;

    /// <summary>
    /// Each area's cells lying fully underwater (#4541): cells of a room every version of which, entered by any door,
    /// fills with water, every line of the cell below the water's surface at the highest it reaches, its tide at its
    /// peak and a moving level at the higher of its two lines. A version entered by a door that shows no effect, or one
    /// that is not water, leaves none of the room's cells underwater.
    /// </summary>
    private static Dictionary<AreaId, HashSet<Position16<MapTiles>>> UnderwaterCells()
    {
        var cells = new Dictionary<AreaId, HashSet<Position16<MapTiles>>>();
        foreach (IGrouping<SuperMetroid.Core.Rooms.RoomDefinition, (SuperMetroid.Core.Rooms.RoomDefinition Room, SuperMetroid.Core.World.RoomStates.RoomStateSettings State)> room in EngineLayouts.States().GroupBy(placed => placed.Room))
        {
            int? highest = HighestWater(room.Select(placed => placed.State));
            if (highest is not { } surface)
                continue;
            if (!cells.TryGetValue(room.Key.Area, out HashSet<Position16<MapTiles>>? area))
                cells[room.Key.Area] = area = [];
            for (int down = 0; down < room.Key.Size.Y; down++)
            {
                if (down * LinesPerScreen < surface)
                    continue;
                for (int across = 0; across < room.Key.Size.X; across++)
                    area.Add(new Position16<MapTiles>(room.Key.MapPosition.X + across, room.Key.MapPosition.Y + down));
            }
        }

        return cells;
    }

    /// <summary>
    /// The highest line, from the room's top, the water's surface reaches in any of <paramref name="states"/>, entered by
    /// any door; null when one of them can show no water.
    /// </summary>
    /// <param name="states">Every state of one room.</param>
    /// <returns>Pixels down from the room's top, or null.</returns>
    private static int? HighestWater(IEnumerable<SuperMetroid.Core.World.RoomStates.RoomStateSettings> states)
    {
        int? highest = null;
        foreach (SuperMetroid.Core.World.RoomStates.RoomStateSettings state in states)
        {
            if (state.Fx is not { } selection)
                return null;
            // The effects its doors select, and the one any other door shows, which may be none.
            foreach (SuperMetroid.Core.Fx.RoomEffectDefinition? effect in selection.Effects.Append(selection.Select(null)))
            {
                if (effect is not { Type: SuperMetroid.Core.Fx.RoomFxType.Water, LiquidStartLevel: { } start, Liquid: { } liquid })
                    return null;
                int level = Math.Min(start, effect.LiquidTargetLevel ?? start);
                int tide = liquid.Tide == SuperMetroid.Core.Fx.LiquidTide.None ? 0 : SuperMetroid.Core.Fx.LiquidTideDefinitions.Motions[liquid.Tide].PeakPixels;
                highest = Math.Min(highest ?? int.MaxValue, level - tide);
            }
        }

        return highest;
    }

    /// <summary>The dark edge about what the strip draws, drawn off it: black, three fifths of it.</summary>
    private static readonly RgbaPixel StripEdge = new(0, 0, 0, 153);

    /// <summary>The folder of the weapon readout's own pictures, each of which has its glow map (<see cref="WriteGlow"/>).</summary>
    private const string ReadoutFolder = "hud/readout/";

    /// <summary>How many times its size the weapon readout is drawn at with WEAPON LARGE: its pictures have a glow map for that size too.</summary>
    private const int LargeReadout = 2;

    /// <summary>How far the VISOR HUD's glow about a picture reaches past it, in its pixels: the copies of it the glow is made of lie this far from it each way, aslant.</summary>
    private const int GlowReach = 2;

    /// <summary>How bright the glow is at most, as a share of what it is made from; the map holds its light as a share of that.</summary>
    private const float GlowMost = 0.6f;

    /// <summary>
    /// Writes the glow map of the picture at <paramref name="path"/>, beside where that lies, whether it is written or is text the HUD writes (#5157, #5395), for the picture drawn <paramref name="scale"/>
    /// times its size: the light the VISOR HUD draws about the picture, behind it, in place of the visor's glass working it out
    /// every frame. It is the average of four copies of the picture so drawn, lying <see cref="GlowReach"/> pixels away aslant,
    /// as light (each pixel's colour as much as it covers), held to <see cref="GlowMost"/> and given as a share of that; and it
    /// is the picture's drawn size and <see cref="GlowReach"/> pixels more each way, as the glow reaches past it. It is the map
    /// "glow" at the picture's own size and "glow_<c>scale</c>" at another. The HUD tints it as it tints the picture.
    /// </summary>
    /// <param name="path">The picture's path, ending in <c>.png</c>.</param>
    /// <param name="pixels">The picture at its own size, row by row.</param>
    /// <param name="width">How many pixels a row of it has.</param>
    /// <param name="height">How many rows it has.</param>
    /// <param name="scale">How many times its size it is drawn, a whole number from 1.</param>
    private void WriteGlow(string path, ReadOnlySpan<RgbaPixel> pixels, int width, int height, int scale = 1)
    {
        int across = width * scale + 2 * GlowReach, down = height * scale + 2 * GlowReach;
        var glow = new RgbaPixel[across * down];
        for (int y = 0; y < down; y++)
        {
            for (int x = 0; x < across; x++)
            {
                float red = 0, green = 0, blue = 0;
                foreach ((int dx, int dy) in new[] { (-GlowReach, -GlowReach), (GlowReach, -GlowReach), (-GlowReach, GlowReach), (GlowReach, GlowReach) })
                {
                    int px = x - GlowReach + dx, py = y - GlowReach + dy;
                    if (px < 0 || py < 0 || px >= width * scale || py >= height * scale)
                        continue;
                    RgbaPixel pixel = pixels[py / scale * width + px / scale];
                    float covers = pixel.A / 255f;
                    (red, green, blue) = (red + pixel.R / 255f * covers, green + pixel.G / 255f * covers, blue + pixel.B / 255f * covers);
                }

                static byte Share(float light) => (byte)Math.Round(Math.Min(light / 4, GlowMost) / GlowMost * 255);
                (byte r, byte g, byte b) = (Share(red), Share(green), Share(blue));
                glow[y * across + x] = r == 0 && g == 0 && b == 0 ? default : new RgbaPixel(r, g, b, 255);
            }
        }

        _tree.WriteMap(EngineAssetTree.MapPath(path, scale == 1 ? "glow" : $"glow_{scale}"), across, down, glow,
            PictureSource.Made($"the VISOR HUD's glow about the picture beside it{(scale == 1 ? "" : $" drawn {scale} times its size")}, from its pixels"));
    }

    /// <summary>The most digits a count of VARIA's max ammo display (#3031) shows, and how wide a digit is.</summary>
    private const int MaxAmmoDigits = 3, MaxAmmoDigitWidth = 8;

    /// <summary>
    /// Checks that nothing of the old game's maps reaches across their left and right edges. The old map wraps: a
    /// column past its right edge is the column as far from its left, in what is explored and in the little map of
    /// the HUD. The Godot maps do not, and need not while no room's screens pass the map's edges and no cell of a
    /// map lies within the little map's reach of the left or right edge, which is so of the game's own maps.
    /// </summary>
    /// <exception cref="InvalidDataException">A room or a cell of a map would be seen across the map's edge.</exception>
    private static void CheckMapsNeverWrap()
    {
        foreach (SuperMetroid.Core.Rooms.RoomDefinition room in EngineLayouts.States().Select(state => state.Room).Distinct())
        {
            if (room.MapPosition.X < 0 || room.MapPosition.Y < 0 || room.MapPosition.X + room.Size.X > AreaMapSize.WidthInMapTiles
                || room.MapPosition.Y + room.Size.Y > AreaMapSize.HeightInMapTiles)
            {
                throw new InvalidDataException($"The room {room.Name} runs past the edge of its area's map, where the old map wraps and the Godot map does not.");
            }
        }

        int reach = MinimapGrid.Reach.X;
        foreach (AreaId id in AreaIds.All)
        {
            foreach (Position16<MapTiles> place in VariaMap.Cells(id).Keys)
            {
                if (place.X < reach || place.X >= AreaMapSize.WidthInMapTiles - reach)
                    throw new InvalidDataException($"The map of {id} has a cell in column {place.X}, which the old little map shows from across the map's edge and the Godot one does not.");
            }
        }
    }

    /// <summary>
    /// Writes every area's map, VARIA's (#3032): its cells and the tile each shows, which of them the area's map station
    /// does not reveal, the sheets of small pictures its cells are drawn from, explored, unexplored and, where the look
    /// has them, as the cell Samus is in, and a marker on each cell holding items (#3041): VARIA's circle while one is
    /// still to be taken, its dot once all are.
    /// </summary>
    /// <param name="screens">The cartridge's screens, whose maps say which cells their map station reveals.</param>
    /// <param name="folder">The folder of the tree the maps go in.</param>
    /// <param name="look">How the map draws a cell.</param>
    /// <param name="labels">Gives the words laid over an area's map, told the area and what reveals it; null for a map with none.</param>
    /// <param name="markers">Gives the markers of an area besides its items', such as doors and stations; null for a map with none.</param>
    private void WriteAreaMaps(ScreenContent screens, string folder, AreaMapLook look, Func<AreaId, string, List<AreaLabelData>>? labels, Func<AreaId, List<AreaMarkerData>>? markers)
    {
        Dictionary<AreaId, Dictionary<Position16<MapTiles>, SortedSet<string>>> itemCells = ItemCells();
        Dictionary<AreaId, HashSet<Position16<MapTiles>>> heatedCells = HeatedCells();
        Dictionary<AreaId, HashSet<Position16<MapTiles>>> underwaterCells = UnderwaterCells();
        string remaining = look.Mark(VariaMapMark.Remaining), found = look.Mark(VariaMapMark.Found);

        // Every area's map lists the one set of small pictures, whose dictionary they share: the files are written once all
        // are made, so the scanner's room's picture, added with Ceres's, is listed by the areas made before it as well.
        var written = new List<(string Path, AreaData Data)>();
        foreach (AreaId id in AreaIds.All)
        {
            IAreaMapView map = screens.Get(id);
            IReadOnlyDictionary<Position16<MapTiles>, VariaMapTile> shown = VariaMap.Cells(id);
            string name = Named(id);
            var cells = new List<AreaCellData>();
            foreach ((Position16<MapTiles> place, VariaMapTile tile) in shown.OrderBy(cell => cell.Key.Y).ThenBy(cell => cell.Key.X))
            {
                var entry = new AreaCellData { Column = place.X, Row = place.Y, Shows = tile.Name };
                bool heatedHere = heatedCells.TryGetValue(id, out HashSet<Position16<MapTiles>>? heated) && heated.Contains(place);
                bool underwater = underwaterCells.TryGetValue(id, out HashSet<Position16<MapTiles>>? flooded) && flooded.Contains(place);
                if (heatedHere && underwater)
                    throw new InvalidDataException($"The map of {id} has the cell at column {place.X}, row {place.Y} both heated and fully underwater; which fill it shows is not decided (#4541).");
                if (!VariaMap.IsRevealed(id, place))
                {
                    entry.Secret = true;
                    entry.Fill = SecretFill;
                }
                else if (heatedHere)
                {
                    entry.Fill = HeatedFill;
                }
                else if (underwater)
                {
                    entry.Fill = UnderwaterFill;
                }

                // The low piece of a sloped hallway's floor has the hallway's other half in the cell above it: the
                // cartridge explores that cell with it.
                if (map.Cell(place).Slope is MapCellSlope.RightwardFloorLow or MapCellSlope.LeftwardFloorLow)
                    entry.ExploresAbove = true;
                cells.Add(entry);
            }

            // Each cell holding items is marked, as its cell shows; a cell VARIA's map does not draw is the data's mistake.
            var marked = new List<AreaMarkerData>();
            foreach ((Position16<MapTiles> place, SortedSet<string> items) in itemCells.GetValueOrDefault(id, []).OrderBy(cell => cell.Key.Y).ThenBy(cell => cell.Key.X))
            {
                if (!shown.ContainsKey(place))
                    throw new InvalidDataException($"The items {string.Join(", ", items)} lie in the cell {place} of {id}, which VARIA's map does not draw.");
                var mark = new AreaMarkerData { X = place.X * VariaMap.TilePixels, Y = place.Y * VariaMap.TilePixels };
                mark.Column = place.X;
                mark.Row = place.Y;
                mark.Picture = remaining;
                mark.Facts = [.. items.Select(item => item)];
                mark.ChangedPicture = found;
                marked.Add(mark);
            }

            // An area with no map (the station above Zebes) still has a file, of no cells.
            AreaMapSheets sheets = look.Sheets(id);

            // The fact the Godot engine's map station records for the area it is in.
            string revealedBy = $"map revealed: {name}";
            var data = new AreaData
            {
                Name = name,
                RevealedBy = revealedBy,
                Sheet = sheets.Explored,
                UnexploredSheet = sheets.Unexplored,
                FillSheet = sheets.Fill,
                HereSheet = sheets.Here,
            };
            data.TileSize = VariaMap.TilePixels;
            data.Doorway = new AreaDoorwayData { From = VariaMap.DoorwayFrom, Length = VariaMap.DoorwayPixels };
            data.Tiles = sheets.Tiles;
            data.Cells = cells;
            _areaCells[name] = [.. cells.Select(cell => (cell.Column, cell.Row))];
            if (name == ScannerRoomArea)
                AddScannerRoom(data);
            if (markers?.Invoke(id) is { Count: > 0 } others)
                marked.AddRange(others);

            if (marked.Count > 0)
                data.Markers = marked;
            if (labels?.Invoke(id, revealedBy) is { Count: > 0 } laid)
                data.Labels = laid;
            written.Add(($"{folder}/{name}.json", data));
        }

        foreach ((string path, AreaData data) in written)
            _tree.WriteData(path, data.Serialize());
    }
}

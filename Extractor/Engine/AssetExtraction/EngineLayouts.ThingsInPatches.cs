using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The things a change to a room draws with blocks, each one thing placed in the room, shown while the change is applied.</summary>
internal sealed partial class EngineLayouts
{
    /// <summary>What blocks laid together draw: the whole of it, and the part of it in front of what stands in the room.</summary>
    /// <param name="Pixels">The whole, row by row.</param>
    /// <param name="Regions">The region each of its pixels lies in, as the blocks' own maps of regions have it.</param>
    /// <param name="Front">The part in front, as large, clear where nothing of it is.</param>
    /// <param name="FrontRegions">The regions of the part in front.</param>
    /// <param name="Width">How many pixels a row has.</param>
    /// <param name="Height">How many rows there are.</param>
    internal sealed partial record LaidBlocks(RgbaPixel[] Pixels, int[] Regions, RgbaPixel[] Front, int[] FrontRegions, int Width, int Height)
    {
        /// <summary>Room for blocks to be laid in, with nothing laid yet.</summary>
        /// <param name="width">How many pixels a row has.</param>
        /// <param name="height">How many rows there are.</param>
        internal static LaidBlocks Empty(int width, int height) =>
            new(new RgbaPixel[width * height], new int[width * height], new RgbaPixel[width * height], new int[width * height], width, height);

        /// <summary>The same turned over or around, as wide and as high as it then is.</summary>
        /// <param name="turn">How it is turned.</param>
        internal LaidBlocks Turned(PictureTurn turn)
        {
            LaidBlocks turned = Empty(Width, Height);
            PictureTurns.Turn<int>(Regions, Width, Height, turn, turned.Regions);
            PictureTurns.Turn<RgbaPixel>(Front, Width, Height, turn, turned.Front);
            PictureTurns.Turn<int>(FrontRegions, Width, Height, turn, turned.FrontRegions);
            (int width, int height) = PictureTurns.Turn<RgbaPixel>(Pixels, Width, Height, turn, turned.Pixels);
            return turned with { Width = width, Height = height };
        }

        /// <summary>A rectangle of it, as a drawing of its own.</summary>
        /// <param name="left">How many pixels from its left the rectangle begins.</param>
        /// <param name="top">How many from its top.</param>
        /// <param name="width">How many pixels a row of the rectangle has.</param>
        /// <param name="height">How many rows it has.</param>
        internal LaidBlocks Part(int left, int top, int width, int height)
        {
            return new(Of(Pixels), Of(Regions), Of(Front), Of(FrontRegions), width, height);

            T[] Of<T>(T[] all)
            {
                var part = new T[width * height];
                for (int y = 0; y < height; y++)
                    all.AsSpan((top + y) * Width + left, width).CopyTo(part.AsSpan(y * width, width));
                return part;
            }
        }

        /// <summary>One link of a chain: the part of this that repeats down it, <paramref name="links"/> times over; null where the parts are not alike.</summary>
        /// <param name="links">How many links there are.</param>
        /// <exception cref="ArgumentException">Its rows cannot be shared out among so many.</exception>
        internal LaidBlocks? OneOf(int links)
        {
            if (Height % links != 0)
                throw new ArgumentException($"{Height} rows cannot be shared out among {links} links.", nameof(links));
            int each = Pixels.Length / links;
            return Alike(Pixels) && Alike(Regions) && Alike(Front) && Alike(FrontRegions)
                ? new LaidBlocks(Pixels[..each], Regions[..each], Front[..each], FrontRegions[..each], Width, Height / links) : null;

            // Every pixel is the one a link's length further up.
            bool Alike<T>(T[] all) where T : IEquatable<T> => all.AsSpan(each).SequenceEqual(all.AsSpan(0, all.Length - each));
        }
    }

    /// <summary>Lays a block among others: the whole of it, its part in front, and the regions of both.</summary>
    /// <param name="laid">What it is laid in.</param>
    /// <param name="column">How many blocks from the left it lies.</param>
    /// <param name="row">How many blocks from the top.</param>
    /// <param name="tileset">The set of graphics it is drawn in.</param>
    /// <param name="block">The block's number in the set.</param>
    /// <param name="mirroring">How it is mirrored.</param>
    /// <returns>Whether it draws anything in that set; one that does not is not laid.</returns>
    private bool Lay(LaidBlocks laid, int column, int row, string tileset, int block, BlockMirroring mirroring) =>
        Lay(laid, column, row, tileset, EngineRoomObjects.BlockFrame(block), mirroring);

    /// <summary>Lays a block among others as the other <c>Lay</c> does, by the name of the picture it shows: one that steps through pictures has several.</summary>
    /// <param name="laid">What it is laid in.</param>
    /// <param name="column">How many blocks from the left it lies.</param>
    /// <param name="row">How many blocks from the top.</param>
    /// <param name="tileset">The set of graphics it is drawn in.</param>
    /// <param name="frame">The picture's name on the set's sheet.</param>
    /// <param name="mirroring">How it is mirrored.</param>
    /// <returns>Whether the set has such a picture; without one nothing is laid.</returns>
    private bool Lay(LaidBlocks laid, int column, int row, string tileset, string frame, BlockMirroring mirroring)
    {
        bool across = mirroring.HasFlag(BlockMirroring.Horizontal), down = mirroring.HasFlag(BlockMirroring.Vertical);
        if (_sheets.BlockPixels(new EngineSheets.BlockDrawing(tileset, frame, InFront: false, across, down)) is not { } pixels)
            return false;
        Onto(pixels, laid.Pixels);
        Onto(EngineRoomObjects.NamedBlockRegions(_sheets, tileset, frame, across, down), laid.Regions);
        Onto(EngineRoomObjects.NamedBlockFrontPixels(_sheets, tileset, frame, across, down), laid.Front);
        Onto(EngineRoomObjects.NamedBlockFrontRegions(_sheets, tileset, frame, across, down), laid.FrontRegions);
        return true;

        // A block with no part in front, or in a set whose sheet tells no regions apart, has none to lay.
        void Onto<T>(T[]? from, T[] onto)
        {
            for (int y = 0; from is not null && y < Block; y++)
                from.AsSpan(y * Block, Block).CopyTo(onto.AsSpan((row * Block + y) * laid.Width + column * Block, Block));
        }
    }

    /// <summary>What <paramref name="cells"/>, the blocks of a change to a room, draw in the set of graphics of one of its states, from the change's first block.</summary>
    /// <param name="name">What the thing they draw is called, for the error.</param>
    /// <param name="state">The state, whose set of graphics they are drawn in.</param>
    /// <param name="cells">The blocks, none left of the change's first block or above it.</param>
    /// <exception cref="InvalidDataException">One of them draws nothing in that set.</exception>
    internal LaidBlocks Drawn(string name, RoomStateSettings state, IReadOnlyList<PatchCell> cells)
    {
        string tileset = state.GraphicsSet.ToString();
        LaidBlocks laid = LaidBlocks.Empty((cells.Max(cell => cell.Across) + 1) * Block, (cells.Max(cell => cell.Down) + 1) * Block);
        foreach (PatchCell cell in cells)
        {
            if (cell.Block is not int block || !Lay(laid, cell.Across, cell.Down, tileset, block, cell.Mirroring))
                throw new InvalidDataException($"The block {cell.Across} across and {cell.Down} down of {name} draws nothing of it in {tileset}.");
        }

        return laid;
    }
}

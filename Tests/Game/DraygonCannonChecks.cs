using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Enemies;
using Godot;

namespace Game.Tests;

/// <summary>Checks of the pictures of the cannons of Draygon's chamber and of the housings they are set in (#5549).</summary>
public sealed class DraygonCannonChecks
{
    /// <summary>
    /// Each cannon shows its housing as one picture four blocks across and down, over the blocks of the wall it is set in,
    /// drawn for the way it faces: whole, and broken for the one that is broken as Samus arrives.
    /// </summary>
    [Check]
    public void EachCannonShowsItsHousingOverTheWallItIsSetIn()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/maridia/draygon.room", "ToThePrecious");
        DraygonCannon[] cannons = [.. room.Enemies.OfType<DraygonCannon>()];
        Expect.Equal(4, cannons.Length, "the chamber's cannons");
        foreach (DraygonCannon cannon in cannons)
        {
            ActorVisual housing = cannon.GetNode<ActorVisual>("Housing");
            string look = $"{(cannon.IsBroken ? "broken_housing" : "housing")}_{cannon.Facing.Word()}";
            Expect.True(housing.Picture.EndsWith($"/{look}.png", StringComparison.Ordinal), $"{cannon.Name} shows {look}, and shows {housing.Picture}");
            Expect.Equal(new Vector2(64, 64), housing.ShownPicture!.GetSize(), $"the size of the housing of {cannon.Name}");
            // Its upper block is the second row's, and the third column's from the room's edge.
            Expect.Equal(new Vector2(cannon.Facing == Facing.Left ? 16 : 0, 16), housing.ShownMiddle, $"the middle of the housing of {cannon.Name} from the cannon");
        }
    }

    /// <summary>
    /// A cannon's shield and its sparks are each one picture for both walls, named for no side: shown as it is drawn by a
    /// cannon that faces left and turned over by one that faces right, reaching a block out of the wall to the side it faces.
    /// </summary>
    [Check]
    public void ACannonThatFacesRightShowsThePicturesOfOneThatFacesLeftTurnedOver()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/maridia/draygon.room", "ToThePrecious");
        DraygonCannon[] cannons = [.. room.Enemies.OfType<DraygonCannon>()];
        Expect.Equal("Left Right", string.Join(" ", cannons.Select(cannon => cannon.Facing.ToString()).Distinct().Order(StringComparer.Ordinal)), "the ways the cannons face");
        foreach (DraygonCannon cannon in cannons)
        {
            ActorVisual shown = cannon.GetNode<ActorVisual>("Visual");
            Expect.True(shown.Picture.Contains(cannon.IsBroken ? "/sparks_" : "/shield.png", StringComparison.Ordinal), $"what {cannon.Name} shows, which is {shown.Picture}");
            Expect.Equal(cannon.Facing == Facing.Right ? PictureTurn.FlipX : PictureTurn.None, shown.Turned, $"how the pictures of {cannon.Name} are turned");
            Expect.Equal(new Vector2(32, 32), shown.ShownPicture!.GetSize(), $"the size of the pictures of {cannon.Name}");
            Expect.Equal(new Vector2(cannon.Facing == Facing.Left ? 0 : 16, 16), shown.ShownMiddle, $"the middle of the pictures of {cannon.Name} from the cannon");
        }

        string[] sided = [.. PictureNames.Of(ContentLibrary.ProjectFolder).All.Where(name => name.StartsWith("bosses/draygon_cannon/", StringComparison.Ordinal)
            && (name.Contains("/left_", StringComparison.Ordinal) || name.Contains("/right_", StringComparison.Ordinal)))];
        Expect.Equal("", string.Join(" ", sided), "the pictures named for a side");
    }

    /// <summary>
    /// The room's tiles show nothing of their own where a cannon's housing is drawn, and are lit there as no rock: the
    /// wall about it is solid and the blocks its cap reaches into open, and once it is broken its own two blocks are solid still.
    /// </summary>
    [Check]
    public void TheWallUnderAHousingKeepsItsKindsAndShowsNothingOfItsOwn()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/maridia/draygon.room", "ToThePrecious");
        Terrain terrain = room.Terrain;
        int size = terrain.TileSize;
        DraygonCannon[] cannons = [.. room.Enemies.OfType<DraygonCannon>()];
        LooksSo("as she comes in");
        foreach (DraygonCannon cannon in cannons)
            terrain.ApplyPatch(cannon.BrokenPatch);
        LooksSo("with every cannon broken");

        void LooksSo(string when)
        {
            bool[] rock = terrain.SolidPixels();
            foreach (DraygonCannon cannon in cannons)
            {
                int cap = cannon.Facing == Facing.Left ? -1 : 1;
                for (int down = -1; down < 3; down++)
                {
                    bool beside = down is 0 or 1;
                    for (int behind = beside ? -1 : 0; behind < 3; behind++)
                    {
                        int column = cannon.Position.X.Whole / size - behind * cap, row = cannon.Position.Y.Whole / size + down;
                        string cell = $"column {column}, row {row} of {cannon.Name}, {when}";
                        // Broken, a cannon leaves plain air where its cap was.
                        bool ofCap = behind < 0;
                        Expect.Equal(ofCap && terrain.IsPatchApplied(cannon.BrokenPatch) ? "" : "tiles/clear.png", terrain.PictureShownAt(row, column), cell);
                        Expect.Equal(!ofCap, terrain.IsSolidIn(new PixelRect(column * size, row * size, size, size), Engine.Collision.SlopeTreatment.Ignore), cell);
                        for (int pixel = 0; pixel < size * size; pixel++)
                            Expect.False(rock[(row * size + pixel / size) * terrain.WidthInPixels + column * size + pixel % size], $"{cell} is lit as rock");
                    }
                }
            }
        }
    }

    /// <summary>
    /// While a shake throws the room's tiles down and up and shows its enemies shaken across, a cannon's housing lies where
    /// the tiles do, and its shield goes with the cannon as any enemy's picture.
    /// </summary>
    [Check]
    public void AHousingShakesWithTheTilesAndNotWithItsCannon()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/maridia/draygon.room", "ToThePrecious");
        DraygonCannon cannon = room.Enemies.OfType<DraygonCannon>().First(each => !each.IsBroken);
        ActorVisual housing = cannon.GetNode<ActorVisual>("Housing"), shield = cannon.GetNode<ActorVisual>("Visual");
        room.Shake(3, 16, ShakeWay.Down, ShakeReach.Everything);
        int thrown = 0, shaken = 0;
        for (int update = 0; update < 16; update++)
        {
            play.Run(1);
            cannon._Process(0);
            Vector2 at = ((Node2D)cannon).Position, rest = cannon.Position.ToDisplay();
            Expect.Equal(rest + room.Terrain.Thrown, at + housing.Position, $"where the housing is drawn on update {update}");
            Expect.Equal(Vector2.Zero, shield.Position, $"the shield from its cannon on update {update}");
            thrown += room.Terrain.Thrown != Vector2I.Zero ? 1 : 0;
            shaken += at != rest ? 1 : 0;
        }

        Expect.True(thrown > 0 && shaken > 0, $"the tiles were thrown on {thrown} updates and the cannon shown shaken on {shaken}");
    }
}

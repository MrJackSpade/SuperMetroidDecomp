using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests;

/// <summary>Checks of Samus's running stride drawn in another number of pictures than play counts it in, as a mod's timeline may draw it.</summary>
public sealed class StridePicturesChecks
{
    /// <summary>How many pictures play counts a stride in, and how many the made mod draws it in.</summary>
    private const int Counted = 10, Drawn = 20;

    /// <summary>
    /// A mod's timeline of twenty pictures to the stride is shown through from its first to its last, each in its turn and
    /// none passed over at a plain run, and comes to the middle of the stride as play does; how she runs is as it was.
    /// </summary>
    [Check]
    public void AStrideDrawnInMorePicturesShowsEachInItsTurn()
    {
        using GlitchPlay plain = Playing("stride_pictures_plain"), more = Playing("stride_pictures_more");
        more.InstallMade(("samus/samus.json", $$"""{ "timelines": { "running_right": { "steps": [{{string.Join(", ", Enumerable.Range(0, Drawn).Select(Step))}}] } } }"""));

        // Each step is told by how far across it is drawn, past where every picture of hers lies.
        int across = plain.Samus.Timelines.Get("running_right").Steps[0].Offset.X;
        var shown = new List<int>();
        for (int update = 0; update < 120; update++)
        {
            plain.Step(GameAction.Right);
            more.Step(GameAction.Right);
            Expect.Equal((plain.Samus.Position, plain.Samus.StridePicture), (more.Samus.Position, more.Samus.StridePicture), $"play is as it was on update {update}");
            if (more.Samus.State is not RunningState || more.Samus.GetNode<SamusVisual>("Visual").Shown is not { Updates: 1 } step)
                continue;
            int at = step.Offset.X - across;
            Expect.Equal(more.Samus.StridePicture, at * Counted / Drawn, $"the picture shown is of the stride's present one on update {update}");
            if (shown.Count == 0 || shown[^1] != at)
                shown.Add(at);
        }

        Expect.True(shown.Count > 2 * Drawn, $"she runs two strides or more: {shown.Count} pictures");
        for (int each = 1; each < shown.Count; each++)
            Expect.Equal((shown[each - 1] + 1) % Drawn, shown[each], $"each picture follows the one before it: {string.Join(" ", shown)}");
    }

    /// <summary>
    /// Her run as the assets draw it gives every picture of the stride a double, which shows what the first does: with no
    /// mod, and where a mod gives the first another picture and says nothing of the double. A mod that gives the double
    /// alone changes the double alone.
    /// </summary>
    [Check]
    public void EachPictureOfHerRunHasADoubleThatShowsItUnlessAModGivesTheDouble()
    {
        using GlitchPlay play = Playing("stride_pictures_doubles");
        Engine.Content.ContentLibrary content = play.Session.Content;
        foreach (string timeline in new[] { "running_right", "running_left", "running_right_diagonal_up", "running_left_diagonal_down", "running_left_arm_out" })
        {
            IReadOnlyList<TimelineStep> steps = play.Samus.Timelines.Get(timeline).Steps;
            Expect.Equal(Drawn, steps.Count, $"the pictures of {timeline}");
            for (int at = 0; at < Drawn; at += 2)
            {
                Expect.Equal(steps[at].Picture.Replace(".png", "b.png", StringComparison.Ordinal), steps[at + 1].Picture, "the double follows its picture");
                Expect.True(Same(content, steps[at].Picture, steps[at + 1].Picture), $"{steps[at + 1].Picture} shows what its first does");
            }
        }

        const string First = "samus/body/moving_right_normal_pose_run_3.png", Double = "samus/body/moving_right_normal_pose_run_3b.png",
            Other = "samus/body/moving_right_normal_pose_run_8.png", OtherDouble = "samus/body/moving_right_normal_pose_run_8b.png",
            Nought = "samus/body/moving_right_normal_pose_run_0.png";
        Expect.True(!Same(content, First, Other), "the two pictures the check tells apart are not alike");
        string other = Id(content, Other), nought = Id(content, Nought);
        play.InstallMade(("pictures.json", $$"""{ "pictures": { "{{First}}": { "id": "{{other}}", "turn": 0 }, "{{OtherDouble}}": { "id": "{{nought}}", "turn": 0 } } }"""));
        content = play.Session.Content;
        Expect.True(Same(content, First, Other) && Same(content, Double, Other), "the double shows what a mod gives its first");
        Expect.True(Same(content, OtherDouble, Nought) && !Same(content, Other, OtherDouble), "a double a mod gives is its own");
    }

    /// <summary>
    /// A jump from the ground straight up is shown by its own timeline as she rises and by the one for its way down from its
    /// top, which goes on through its pictures, none passed over, though she takes another aim on the way; and each shows
    /// what the jump holds, so that with no mod nothing is seen of it.
    /// </summary>
    [Check]
    public void TheWayDownFromAJumpHasPicturesOfItsOwnThatGoOnThroughAnAim()
    {
        using GlitchPlay play = Playing("jump_sinking");
        SamusVisual visual = play.Samus.GetNode<SamusVisual>("Visual");
        var sinking = new List<int>();
        bool aimed = false, rose = false;
        for (int update = 0; update < 150; update++)
        {
            play.Step(update < 40 ? [GameAction.Jump] : sinking.Count > 6 ? [GameAction.Up] : []);
            if (visual.Shown is not { Picture: { } picture } || play.Samus.State is not JumpingState)
                continue;
            rose |= picture.Contains("_main_", StringComparison.Ordinal);
            int at = picture.LastIndexOf("_s", StringComparison.Ordinal);
            if (at < 0 || !int.TryParse(picture[(at + 2)..^".png".Length], out int number))
                continue;
            aimed |= picture.Contains("aim_up", StringComparison.Ordinal);
            if (sinking.Count == 0 || sinking[^1] != number)
                sinking.Add(number);
            Expect.True(Same(play.Session.Content, picture, picture[..at] + ".png"), $"{picture} shows what the jump holds");
        }

        Expect.True(rose && aimed, "she rises, and aims up on the way down");
        Expect.True(sinking.Count > 8, $"the way down is shown in many pictures: {string.Join(" ", sinking)}");
        Expect.Equal(string.Join(" ", Enumerable.Range(0, sinking.Count)), string.Join(" ", sinking), "each follows the one before it");
    }

    /// <summary>
    /// A step written in parts is held longer by no more than the whole one, whatever number of parts it has, and a count of
    /// play's that knows whole steps finds the part it is at.
    /// </summary>
    [Check]
    public void AStepInPartsIsHeldAsTheWholeOneIs()
    {
        TimelineStep Part(int at, int of, int updates) => new($"{at}", updates, []) { Part = (at, of) };
        var whole = new FrameTimeline([new TimelineStep("a", 5, []), new TimelineStep("b", 2, [])], null);
        var parts = new FrameTimeline([Part(0, 3, 2), Part(1, 3, 2), Part(2, 3, 1), Part(0, 2, 1), Part(1, 2, 1)], null);
        for (int longer = 0; longer < 9; longer++)
        {
            Expect.Equal(Lasts(whole, longer), Lasts(parts, longer), $"held {longer} longer");
            static int Lasts(FrameTimeline timeline, int longer)
            {
                var player = new Engine.Actors.Components.TimelinePlayer(timeline, longer);
                int updates = 0;
                for (; !player.IsOver; updates++)
                    player.Step(longer);
                return updates;
            }
        }

        Expect.Equal("0 1 2", string.Join(" ", Enumerable.Range(0, 3).Select(gone => parts.StepAt(0, gone, 3))), "the parts of the first");
        Expect.Equal("3 4", string.Join(" ", Enumerable.Range(0, 2).Select(gone => parts.StepAt(1, gone, 2))), "the parts of the second");
        Expect.Equal(1, whole.StepAt(1, 1, 2), "a whole step is itself");
    }

    /// <summary>
    /// Where a mod gives a look a timeline with her arm out to fire, a level shot shows it, as she crouches too, and for a
    /// while after; aiming another way does not, and with no such timeline she is shown as she always was.
    /// </summary>
    [Check]
    public void AShotShowsHerArmOutWhereAModDrawsIt()
    {
        const string Out = "samus/body/moving_right_normal_pose_run_3.png";
        using GlitchPlay plain = Playing("arm_out_plain"), drawn = Playing("arm_out_drawn");
        string steps = $$"""{ "steps": [ { "picture": "{{Out}}", "updates": 5 } ], "loops_to": 0 }""";
        drawn.InstallMade(("samus/samus.json", $$"""{ "timelines": { "standing_right_firing": {{steps}}, "crouching_right_firing": {{steps}} } }"""));
        bool ShowsOut(GlitchPlay play) => play.Samus.GetNode<SamusVisual>("Visual").Shown?.Picture == Out;
        void Both(int updates, params GameAction[] held)
        {
            for (int update = 0; update < updates; update++)
            {
                plain.Step(held);
                drawn.Step(held);
                Expect.True(!ShowsOut(plain), "her own looks are as they were");
                Expect.Equal(plain.Samus.Position, drawn.Samus.Position, "play is as it was");
            }
        }

        Both(40);
        Expect.True(!ShowsOut(drawn), "her arm is in at rest");
        Both(2, GameAction.Attack);
        Expect.True(ShowsOut(drawn), "a shot standing brings it out");
        Both(10);
        Expect.True(ShowsOut(drawn), "it stays out for a while");
        Both(40);
        Expect.True(!ShowsOut(drawn), "and goes in");
        Both(4, GameAction.Down);
        Both(1);
        Expect.True(drawn.Samus.State is CrouchingState, $"she crouches, and is not in {drawn.Samus.State.GetType().Name}");
        Both(2, GameAction.Attack);
        Expect.True(ShowsOut(drawn), "a shot crouching brings it out");
        Both(2, GameAction.Attack, Actions.AngleUp);
        Expect.True(!ShowsOut(drawn), "aiming up it is the aim that shows");
    }

    /// <summary>Whether two pictures show the same pixels.</summary>
    private static bool Same(Engine.Content.ContentLibrary content, string one, string another) =>
        content.ReadPicture(one).GetData().AsSpan().SequenceEqual(content.ReadPicture(another).GetData());

    /// <summary>The id of the file a picture of the assets, stored the way round it is drawn, is in.</summary>
    private static string Id(Engine.Content.ContentLibrary content, string picture)
    {
        var names = new Engine.Values.PictureNamesData();
        names.Deserialize(System.Text.Encoding.UTF8.GetString(content.ReadBytes("pictures.json")));
        Expect.Equal(0, names.Pictures[picture].Turn ?? 0, $"the turn of {picture}");
        return names.Pictures[picture].Id!;
    }

    /// <summary>A step of the made timeline, told from the others by how far across it is drawn.</summary>
    /// <param name="at">Which step, from 0.</param>
    private static string Step(int at) =>
        $$"""{ "picture": "samus/body/moving_right_normal_pose_run_{{at * Counted / Drawn}}.png", "updates": 1, "offset": { "x": {{at}}, "y": -6 } }""";

    /// <summary>Play in a long flat room, Samus standing on its floor.</summary>
    /// <param name="name">The room's name, which its layout's file has.</param>
    private static GlitchPlay Playing(string name) =>
        new(GlitchRoom.Open(name, 120, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), Facing.Right, projectMods: [], tasSync: false);
}

using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// How he is shown: the colours of the health he has left, the whole of him as one picture, and his parts' visuals.
/// </content>
public partial class Phantoon
{
    /// <summary>The group his visuals are drawn in as one picture, which is faded, drawn out and broken up as a whole.</summary>
    protected virtual VisualGroup Whole => GetNode<VisualGroup>(PartsGroup);

    /// <summary>Which band of its health it is in, from nothing up: it changes colour as it is worn down.</summary>
    protected virtual int HealthBand => _healthBands.At(Health.Current);

    /// <summary>One of its pictures, in the colours of the health it has left.</summary>
    /// <param name="picture">The picture's path, which may hold "{health}".</param>
    /// <returns>The picture's path in those colours.</returns>
    protected virtual string Coloured(string picture) =>
        picture.Replace("{health}", "_health_" + HealthBand.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step) => Coloured(step.Picture);

    /// <summary>
    /// What he shows, as a picture of his room shows him: not as the room is entered, when he is not yet seen, but as he first
    /// appears, whole, in the colours of his full health: his body, his tentacles, his mouth and his closed eye, each part's
    /// first picture of what it plays as the room is set up.
    /// </summary>
    /// <param name="content">The library his definition is read from, drawn with his room's graphics.</param>
    /// <returns>His parts, his body beneath them.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        string full = "_health_" + _healthBands.At(Values.MaxHealth).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return [.. new[] { ("Visual", "body"), ("Tentacles", "tentacles"), ("Mouth", "mouth_idle"), ("Eye", "eye_close") }.Select(part =>
        {
            TimelineStep first = Timelines.Get(part.Item2).Steps[0];
            return Rooms.RestPicture.Of(content, GetNode<ActorVisual>($"{PartsGroup}/{part.Item1}"), first with { Picture = first.Picture.Replace("{health}", full, StringComparison.Ordinal) });
        })];
    }

    /// <summary>
    /// Shows the whole of him as he now is. While his hurt flash shows he is white. His parts take the colours of
    /// the health he has left as his body does, on the update it changes. And he is seen through, his colours added
    /// to the room's, but for the two windows in which he is solid: his swoop, and his turn in a flame rain.
    /// </summary>
    protected virtual void ShowWhole()
    {
        Whole.ShowInOneColour(base.ShowsHurtFlash ? Colors.White : null);
        Whole.ShowAdded(_phase.Current is not (Swooping or FadeInDuringRain or TrackDuringRain));
        ShowParts();
    }

    /// <summary>Shows him as solid as <paramref name="alpha"/> at once; a fade after it starts from there.</summary>
    /// <param name="alpha">How solid, from 0 unseen to 1.</param>
    [ModName("show_whole_faded")]
    protected virtual void ShowWhole(float alpha)
    {
        _shownFade = null;
        SetVisible(alpha);
    }

    /// <summary>The group its visuals are drawn in as one picture.</summary>
    private const string PartsGroup = "Parts";

    /// <summary>The visual of the part named <paramref name="part"/>, if its scene has one: its parts are drawn in a group.</summary>
    protected override ActorVisual? PartVisual(string part) => GetNodeOrNull<ActorVisual>($"{PartsGroup}/{part}");

    /// <summary>Each part takes the colours of the health he has left, as his body does.</summary>
    protected override void ShowPartOn(ActorVisual visual, string part, TimelineStep step) => visual.Show(step with { Picture = Coloured(step.Picture) });

    /// <summary>
    /// Shows it as solid as <paramref name="alpha"/>, parts and all: the opacity is of the whole picture its parts
    /// make together, so its eye covers its body where it lies over it, as on the cartridge.
    /// </summary>
    /// <param name="alpha">How solid it is, from 0, not seen, to 1, wholly solid.</param>
    protected virtual void SetVisible(float alpha) => Whole.ShowSolid(alpha);
}

using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The Zebetites: the living barriers before Mother Brain. Only one stands at a time. It mends itself a little every
/// update, so it falls only to a quick run of missiles. A hit that empties its health fells it, and it falls on its
/// next turn of its own, which the hit's hurt holds off, standing as it is until then; then the next one along takes
/// its place, and how many have fallen is remembered for good. Some are a single column, some a pair of stubs, one
/// above and one below: the upper is the Zebetite, and it makes the lower on its first turn, as an enemy of its own,
/// as the cartridge's makes its linked half. The two share their health: a hit on either leaves both at what it left
/// the one struck, and both mend; the lower, emptied, simply falls, and the upper's fall brings on the next.
/// </summary>
/// <remarks>
/// Its data lists its "barriers" in the order they stand, each with where its middle is ("x", "y"), half its height
/// ("half_height") and whether it is a "pair", whose stubs sit "pair_offset" pixels above and below the middle; and
/// "health_pictures" for a single one and "pair_health_pictures" for a stub of a pair, each with the least "health" a
/// "picture" is shown from, highest first. Its visual is "Visual", its hurtbox "Hurtbox" and its solid "Solid".
/// <para>It shows its looks (#5311) the cues "zebetite_chipped", as a hit takes some of its health, and "zebetite_fell", as
/// it falls, each of itself as it is then.</para>
/// </remarks>
[ModOverridable]
public partial class Zebetite : Enemy, Rooms.IShownAtRest
{
    /// <inheritdoc/>
    public override ZebetiteValues Values => (ZebetiteValues)base.Values;

    /// <inheritdoc/>
    protected override ZebetiteValues NewValues() => new();

    /// <summary>The fact recorded for each one that has fallen, with its number after it.</summary>
    [Export]
    public virtual string FallenFact { get; set; } = "";

    /// <summary>One of the barriers that stand in turn, as its data gives it.</summary>
    /// <param name="X">Where in the room its middle is across, in pixels.</param>
    /// <param name="Y">Where in the room its middle is down, in pixels; for a pair, the middle between its stubs.</param>
    /// <param name="HalfHeight">Half the height of its column, or of each of its stubs, in pixels.</param>
    /// <param name="Pair">Whether it is a pair of stubs, one above and one below, and not a single column.</param>
    protected internal sealed record Barrier(int X, int Y, int HalfHeight, bool Pair);

    /// <summary>The barriers, in the order they stand.</summary>
    private readonly List<Barrier> _barriers = [];
    /// <summary>The timeline one that stands alone shows, for each band of its health.</summary>
    private readonly HealthBands<string> _pictures = new();
    /// <summary>The timeline each of a pair shows, for each band of its health.</summary>
    private readonly HealthBands<string> _pairPictures = new();

    /// <summary>Which of the barriers stands, counted from nought; as many as there are once all have fallen.</summary>
    private int _barrierNow;

    /// <summary>The upper stub of the pair this is the lower stub of; none for the Zebetite itself.</summary>
    private Zebetite? _upper;

    /// <summary>The other stub of its pair, while both stand.</summary>
    private Zebetite? _partner;

    /// <summary>Whether the pair standing has yet to make its lower stub: on its first turn of its own.</summary>
    private bool _makesLower;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _barriers.Clear();
        _barriers.AddRange(Values.Barriers.Select(barrier => new Barrier(barrier.X, barrier.Y, barrier.HalfHeight, barrier.Pair)));
        foreach ((HealthBands<string> pictures, List<ZebetitePictureData> given, string name) in new[]
        {
            (_pictures, Values.HealthPictures, "health pictures"), (_pairPictures, Values.PairHealthPictures, "pair health pictures"),
        })
        {
            pictures.Clear();
            foreach (ZebetitePictureData picture in given)
                pictures.Add(picture.Health, picture.Picture);
            if (pictures.Count == 0)
                throw new InvalidDataException($"A Zebetite must be given at least one of its {name}.");
        }
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        if (_upper is { } upper)
        {
            // The lower stub stands under its upper one, as long as it is, with its health.
            (_barrierNow, _partner) = (upper._barrierNow, upper);
            Barrier barrier = _barriers[_barrierNow];
            Position = upper.Position + PixelOffset.FromWhole(0, Values.PairOffset * 2);
            Health.Take(Health.Current - upper.Health.Current);
            Shape(barrier.HalfHeight);
            ShowHealth();
            return;
        }

        _barrierNow = 0;
        while (_barrierNow < _barriers.Count && Room.Progress.Has(FallenFact + _barrierNow))
            _barrierNow++;
        Stand();
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Its touch is a hit of no damage, as the cartridge's is the ordinary enemy touch: it knocks her back and leaves her
    /// safe for a while.
    /// </remarks>
    protected override bool TouchesWithoutDamage => true;

    /// <summary>A hit on one stub of a pair leaves the other at the health it left this one, and flashing as it does.</summary>
    /// <param name="hit">The hit, whose harm is already taken.</param>
    /// <param name="part">The collider of this stub's it met, which makes no difference.</param>
    protected override void OnHurt(Hit hit, Collider part)
    {
        Sound(Values.ShotSound);
        ShowChipped();
        ShareHealth();
    }

    /// <summary>
    /// A shot that strikes it and does it no harm, a beam's, is heard as any shot on it is and still leaves the other
    /// stub at its health, as the cartridge's answer to any shot does: one into an emptied lower stub, lying after its
    /// upper has fallen and the next Zebetite stood, empties that Zebetite too.
    /// </summary>
    /// <param name="hit">The harmless hit, of any kind.</param>
    /// <param name="part">The collider of this stub's it met, which makes no difference.</param>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        Sound(Values.ShotSound);
        ShareHealth();
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Emptied, it does not fall yet: it stands as it is, solid where it stood, until its next turn of its own, as the
    /// cartridge's main step finds its health gone (<see cref="Behave"/>).
    /// </remarks>
    protected override bool DiesAtOnce(Hit hit)
    {
        Sound(Values.ShotSound);
        ShowChipped();
        ShareHealth();
        return false;
    }

    /// <summary>Gives the other stub of its pair the health it has, and its flash.</summary>
    protected virtual void ShareHealth()
    {
        if (_partner is not { IsDead: false } partner || !IsInstanceValid(partner))
            return;
        int before = partner.Health.Current;
        partner.Health.Take(before - Health.Current);
        if (partner.Health.Current < before)
            partner.ShowChipped();
        partner.FlashFor(HurtFlashLeft);
        partner.ShowHealth();
    }

    /// <summary>Shows its looks that a hit has taken some of its health.</summary>
    protected virtual void ShowChipped()
    {
        if (Room.TellsLooks)
            Room.Shows("zebetite_chipped", Position, LookFacts);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // The pair standing makes its lower stub on its first turn, in the room's next free place among its enemies.
        if (_makesLower)
        {
            _makesLower = false;
            MakeLower();
        }

        if (Health.IsEmpty)
        {
            Fall();
            return;
        }

        Health.Restore(1);
        ShowHealth();
    }

    /// <summary>Makes the lower stub of the pair standing, an enemy of its own of this same definition.</summary>
    protected virtual void MakeLower()
    {
        var lower = (Zebetite)Room.Content.MakeEnemy(DataFile);
        lower._upper = this;
        if (Room.Spawn(lower, from: this))
            _partner = lower;
    }

    /// <summary>
    /// It falls. The lower stub of a pair is simply gone; the Zebetite is remembered fallen, and the next one along
    /// stands in its place, or with none left it is gone.
    /// </summary>
    protected virtual void Fall()
    {
        if (Room.TellsLooks)
            Room.Shows("zebetite_fell", Position, LookFacts);
        LeaveFallEffect();
        _partner = null;
        if (_upper is not null)
        {
            Die();
            return;
        }

        Room.Progress.Record(FallenFact + _barrierNow);
        _barrierNow++;
        if (_barrierNow >= _barriers.Count)
        {
            Die();
            return;
        }

        Health.Restore(Values.MaxHealth);
        Stand();
    }

    /// <summary>
    /// Stands the barrier whose turn it is where it belongs, or is gone if none is left: at its upper stub where it is a
    /// pair, whose lower stub it makes on its first turn.
    /// </summary>
    protected virtual void Stand()
    {
        if (_barrierNow >= _barriers.Count)
        {
            Vanish();
            return;
        }

        Barrier barrier = _barriers[_barrierNow];
        Position = PixelPosition.FromWhole(barrier.X, barrier.Pair ? barrier.Y - Values.PairOffset : barrier.Y);
        _makesLower = barrier.Pair;
        Shape(barrier.HalfHeight);
        ShowHealth();
    }

    /// <summary>
    /// What it shows, as a picture of its room shows it: each of the barriers, whole, where it stands, a column or the two stubs
    /// of a pair, wherever its room's file places it. Only the first stands as the room is entered, and each of the others
    /// stands in its place once the one before has fallen: a picture of the room shows where all of them stand.
    /// </summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The pictures, the first beneath the others.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        if (GetNodeOrNull<ActorVisual>("Visual") is not { } visual)
            return [];
        var placed = (Vector2I)((Node2D)this).Position.Round();
        return [.. _barriers.SelectMany(barrier =>
        {
            Rooms.RestPicture shown = Rooms.RestPicture.Of(content, visual, new TimelineStep((barrier.Pair ? _pairPictures : _pictures).At(Values.MaxHealth), 1, []));
            Vector2I upper = new Vector2I(barrier.X, barrier.Pair ? barrier.Y - Values.PairOffset : barrier.Y) - placed;
            return barrier.Pair
                ? new[] { shown with { At = shown.At + upper }, shown with { At = shown.At + upper + new Vector2I(0, Values.PairOffset * 2) } }
                : [shown with { At = shown.At + upper }];
        })];
    }

    /// <summary>Sizes its column.</summary>
    /// <param name="halfHeight">How far its hurtbox and its solid reach above and below its middle, in pixels; their width stays.</param>
    protected virtual void Shape(int halfHeight)
    {
        foreach (string name in new[] { "Hurtbox", "Solid" })
        {
            if (GetNodeOrNull<Collider>(name) is not { } collider)
                continue;
            collider.Rect = new PixelRect(collider.Rect.Left, -halfHeight, collider.Rect.Width, halfHeight * 2);
        }
    }

    /// <summary>Shows the picture for its health.</summary>
    protected virtual void ShowHealth()
    {
        if (_barrierNow >= _barriers.Count)
            return;
        HealthBands<string> pictures = _barriers[_barrierNow].Pair ? _pairPictures : _pictures;
        GetNodeOrNull<ActorVisual>("Visual")?.Show(pictures.At(Health.Current));
    }

    /// <summary>Leaves the effect of its fall where it stood.</summary>
    protected virtual void LeaveFallEffect()
    {
        if (Values.FallEffect.Length > 0)
            LeaveEffect(Values.FallEffect, Position);
    }
}

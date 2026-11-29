namespace Game;

/// <summary>
/// Something an enemy launched that a power bomb's blast reaches. The cartridge's blast passes every enemy's
/// projectile by but the few whose own code asks whether they have been power bombed (<c>$86:8D5C</c>: Draygon's
/// goop is one): the blast's hit lands only on those that say so here, and what it does to them is theirs to say.
/// </summary>
public interface IBlasted
{
}

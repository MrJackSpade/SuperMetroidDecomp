using Engine.Shared;

namespace Game;

/// <summary>
/// Something that rests on blocks Samus can come to stand on, and hears of it when she does: an elevator, at whose
/// door she stands.
/// </summary>
public interface IStoodAtItsDoor
{
    /// <summary>
    /// Whether a step down stopped over <paramref name="under"/>, the row of pixels beneath Samus's feet, met the
    /// blocks it rests on first.
    /// </summary>
    /// <param name="under">In the room, in pixels, as wide as her body.</param>
    /// <param name="fromLeft">Whether her blocks are tried from the left, and not from the right.</param>
    /// <returns>True where it met them first.</returns>
    bool IsStoodOn(PixelRect under, bool fromLeft);
}

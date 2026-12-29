namespace Game;

/// <summary>One whose beams' colours something that is not theirs is drawn in for a while.</summary>
public interface ILendsBeamColours
{
    /// <summary>Shows their colours, as they stand, on <paramref name="thing"/>, or takes them back from it.</summary>
    /// <param name="thing">What draws the picture.</param>
    /// <param name="shown">Whether it is shown them; otherwise they are taken back.</param>
    void ShowBeamColoursOn(Engine.Ui.IRecoloured thing, bool shown);
}

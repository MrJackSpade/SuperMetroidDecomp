namespace Game;

/// <summary>One whose change of the item selected is heard, asked whether it is heard now by what sounds it: the HUD.</summary>
public interface IHearsItemsSelected
{
    /// <summary>Whether a change of the item selected sounds now: not while they spin in the air, look through the scope or have the grapple's line out.</summary>
    bool HearsItemSelected { get; }
}

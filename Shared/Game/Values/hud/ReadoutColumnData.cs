namespace Rebirth.Values.Game;

/// <summary>How large the weapon readout's column is and where its parts stand in it, in its pixels; how its count and its meter are laid out; and how long each thing the column plays out lasts, in updates.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ReadoutColumnData
{
    /// <summary>How wide the column is: odd, as every part in it is, so each part centres on the same pixel.</summary>
    public int Wide { get; set; }

    /// <summary>How tall the column is, from the top of the item's picture to the dots' bottom.</summary>
    public int Tall { get; set; }

    /// <summary>How far the figures' pitch is: five pixels and a gap.</summary>
    public int FigurePitch { get; set; }

    /// <summary>The most a count shows: three figures fill the column.</summary>
    public int MostShown { get; set; }

    /// <summary>How much one of the meter's sections may hold, from the least, which is what an expansion holds: the first with which there are no more sections than the most is the one used.</summary>
    public List<int> SectionHolds { get; set; } = [];

    /// <summary>The most sections the meter has.</summary>
    public int MostSections { get; set; }

    /// <summary>How many updates a count that has just reached nought shows before the beam's readout does.</summary>
    public int PutAwayUpdates { get; set; }

    /// <summary>How far in from the column's left the item's picture stands, 11 by 10 within its edge.</summary>
    public int PictureIn { get; set; }

    /// <summary>How tall the item's picture is within its edge.</summary>
    public int PictureTall { get; set; }

    /// <summary>How far right the column stands from its place on each update after its count reaches nought; still once they run out.</summary>
    public List<int> Shake { get; set; } = [];

    /// <summary>How many updates the light of a charge let go fades along the meter for.</summary>
    public int ChargeLight { get; set; }

    /// <summary>How many updates the picture is lit for as it is chosen.</summary>
    public int PictureLit { get; set; }

    /// <summary>How many updates the count is kicked down for by a shot.</summary>
    public int KickUpdates { get; set; }

    /// <summary>How many updates the meter's last section flashes for as she can carry more.</summary>
    public int PickupFlash { get; set; }

    /// <summary>How many updates the count flashes white to red for as it reaches nought.</summary>
    public int EmptyFlash { get; set; }

    /// <summary>How many updates the sign of an endless thing is bright for after her beam is fired.</summary>
    public int ReleaseLight { get; set; }
}

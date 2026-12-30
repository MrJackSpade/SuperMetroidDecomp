using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>
/// The parts her scene gives her: her grapple beam, her flare, her X-ray scope, her suit's light and her picture.
/// </content>
public partial class Samus
{
    /// <summary>Her grapple beam, when her scene gives her one.</summary>
    public virtual SamusGrapple? Grapple => Parts.Grapple;

    /// <summary>Whether her grapple beam's line is out.</summary>
    public virtual bool LineIsOut => Grapple is { IsOut: true };

    /// <summary>Whether her X-ray scope's beam is open.</summary>
    public virtual bool XrayIsOpen => Xray is { IsOpen: true };

    /// <summary>Whether her grapple beam's line has hold of something.</summary>
    public virtual bool LineHolds => Grapple is { IsLatched: true };

    /// <summary>Has her grapple beam drop her, where she has one.</summary>
    public virtual void DropFromLine() => Grapple?.Drop(this);

    /// <summary>The flare at the end of her arm cannon while she holds a charge.</summary>
    public virtual SamusFlare? Flare => Parts.Flare;

    /// <summary>Her X-ray scope, when her scene gives her one.</summary>
    public virtual SamusXray? Xray => Parts.Xray;

    /// <summary>The light that puts a suit on her as she collects it, which her scene must give her: it says how long collecting one lasts.</summary>
    public virtual SamusSuitLight SuitLight => Parts.SuitLight ?? throw new InvalidOperationException("Samus's scene gives her no SuitLight.");

    /// <summary>How she is drawn, when her scene gives her a picture.</summary>
    protected virtual SamusVisual? Visual => Parts.Visual;

    /// <summary>Where her head is in the turn her picture shows (<see cref="SamusVisual.HeadTurn"/>); null while it shows none.</summary>
    internal virtual float? HeadTurn => Visual?.HeadTurn;

    /// <summary>
    /// Her parts, as her scene gives them: found by name the first time any is asked for, and kept, as they never change.
    /// Each was found by its name every time it was asked for, several times an update, a Godot path made from the name
    /// each time (#4439).
    /// </summary>
    protected virtual SceneParts Parts => _parts ??= new SceneParts(
        GetNodeOrNull<SamusGrapple>("Grapple"), GetNodeOrNull<SamusFlare>("Flare"), GetNodeOrNull<SamusXray>("Xray"),
        GetNodeOrNull<SamusSuitLight>("SuitLight"), GetNodeOrNull<SamusVisual>("Visual"));

    /// <summary>The parts found; null until any is first asked for.</summary>
    private SceneParts? _parts;

    /// <summary>The parts her scene gives her, each null where it gives none.</summary>
    /// <param name="Grapple">Her grapple beam, the node "Grapple".</param>
    /// <param name="Flare">The flare of a charge at the end of her arm cannon, the node "Flare".</param>
    /// <param name="Xray">Her X-ray scope, the node "Xray".</param>
    /// <param name="SuitLight">The light that puts a suit on her, the node "SuitLight", which she cannot be asked for without.</param>
    /// <param name="Visual">How she is drawn, the node "Visual".</param>
    protected internal sealed record SceneParts(SamusGrapple? Grapple, SamusFlare? Flare, SamusXray? Xray, SamusSuitLight? SuitLight, SamusVisual? Visual);
}

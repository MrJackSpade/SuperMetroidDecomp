namespace OggVorbisEncoder.Setup;

/// <summary>One step of quality's mappings and residues, as the tables of the residues list them.</summary>
public class MappingTemplate : IMappingTemplate
{
    /// <summary>Mappings with the residues they name.</summary>
    /// <param name="mapping">The mapping of a short block, and then a long one's.</param>
    /// <param name="residueTemplate">The residues, in the order the mappings number them.</param>
    public MappingTemplate(
        Mapping[] mapping,
        IResidueTemplate[] residueTemplate)
    {
        Mapping = mapping;
        ResidueTemplate = residueTemplate;
    }

    /// <inheritdoc/>
    public Mapping[] Mapping { get; }
    /// <inheritdoc/>
    public IResidueTemplate[] ResidueTemplate { get; }
}

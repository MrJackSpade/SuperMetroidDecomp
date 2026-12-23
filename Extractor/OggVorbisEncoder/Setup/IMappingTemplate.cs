namespace OggVorbisEncoder.Setup;

/// <summary>One step of quality's mappings of channels to floors and residues, with the residues they name.</summary>
public interface IMappingTemplate
{
    /// <summary>The mapping of a short block, and then a long one's.</summary>
    Mapping[] Mapping { get; }
    /// <summary>The residues, in the order the mappings number them.</summary>
    IResidueTemplate[] ResidueTemplate { get; }
}

using System.Text.Json.Serialization;

namespace PMDDesktop.Server.Assets.Data;

[AssetFileName("species")]
public sealed class Species : Asset
{

	[JsonConstructor]
	internal Species(DataIDPath path) : base(path) { }

	public SpeciesEvolutionDetails? EvolvesFrom { get; internal set; }

	private List<SpeciesVariant> variants = [];

	public IEnumerable<SpeciesVariant> GetVariants()
	{

		if (Manager is null)
			throw new NullReferenceException($"Cannot {nameof(GetVariants)} when detached from a {nameof(Manager)}.");

		return variants;

	}

	internal override void CheckAndAddRelationship(Asset asset)
	{

		base.CheckAndAddRelationship(asset);

		if (asset is SpeciesVariant variant)
			if (variant.Species.Location == Path)
				variants.Add(variant);

	}

	internal override void CheckAndRemoveRelationship(Asset asset)
	{

		base.CheckAndRemoveRelationship(asset);

		if (asset is SpeciesVariant variant)
			variants.Remove(variant);

	}

}

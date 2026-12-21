using System.Text.Json.Serialization;

namespace PMDDesktop.Server.Assets.Data;

[AssetFileName("species")]
public sealed class Species : Asset
{

	private SpeciesVariant[]? variantCache;

	[JsonConstructor]
	internal Species(DataIDPath path) : base(path) { }

	public SpeciesEvolutionDetails? EvolvesFrom { get; internal set; }

	public IEnumerable<SpeciesVariant> GetVariants()
	{

		if (Manager is null)
			throw new NullReferenceException($"Cannot {nameof(GetVariants)} when detached from a {nameof(Manager)}.");

		variantCache ??= [.. Manager.OfType<SpeciesVariant>().Where(variant => variant.Species.Location == Path)];
		return variantCache;

	}

	public override void ClearCache()
	{
		base.ClearCache();
		variantCache = null;
	}

}

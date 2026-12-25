using System.Collections.Immutable;
using System.Text.Json.Serialization;
using PMDDesktop.GameData;

namespace PMDDesktop.Server.Assets.Data;

[AssetFileName("form")]
public sealed class SpeciesForm : Asset
{

	[JsonInclude]
	public ImmutableArray<AssetReference<PokemonType>> Types { get; internal init; } = [];

	[JsonInclude]
	public BattleStats Stats { get; internal set; }

	[JsonConstructor]
	internal SpeciesForm(DataIDPath path) : base(path) { }

}

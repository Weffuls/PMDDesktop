using System.Text.Json;
using PMDDesktop.Server.Assets.Data;

namespace PMDDesktop.Server.Assets.Tests.Data;

public class BuildSpeciesTests()
{

	[Fact]
	public void SaveAndLoadSpeciesForm()
	{

		SpeciesForm form = new((DataIDPath)"test/form"u8)
		{
			Types = [new((DataIDPath)"test/type1"u8), new((DataIDPath)"test/type2"u8)],
			Stats = new(1, 2, 3, 4, 5, 6)
		};

		string json = JsonSerializer.Serialize(form);

		SpeciesForm? formOutput = JsonSerializer.Deserialize<SpeciesForm>(json);
		Assert.NotNull(formOutput);

		Assert.Equal("test/type1"u8, formOutput.Types[0].Location);
		Assert.Equal("test/type2"u8, formOutput.Types[1].Location);

		Assert.Equal(1, formOutput.Stats.Hp);
		Assert.Equal(2, formOutput.Stats.PhysicalAttack);
		Assert.Equal(3, formOutput.Stats.PhysicalDefense);
		Assert.Equal(4, formOutput.Stats.SpecialAttack);
		Assert.Equal(5, formOutput.Stats.SpecialDefense);
		Assert.Equal(6, formOutput.Stats.Speed);

	}

}

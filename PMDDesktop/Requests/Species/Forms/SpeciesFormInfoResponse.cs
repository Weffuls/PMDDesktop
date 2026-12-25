using PMDDesktop.GameData;

namespace PMDDesktop.Requests.Species.Forms;

public sealed class SpeciesFormInfoResponse : ServerJsonResponse
{

	public required DataIDPath Path { get; set; }
	public required DataIDPath[] Types { get; set; }
	public required BattleStats BattleStats { get; set; }

}

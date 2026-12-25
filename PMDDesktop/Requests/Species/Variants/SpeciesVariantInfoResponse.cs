namespace PMDDesktop.Requests.Species.Variants;

public sealed class SpeciesVariantInfoResponse : ServerJsonResponse
{

	public required DataIDPath SpeciesPath { get; set; }
	public required DataIDPath Path { get; set; }
	public required DataIDPath DefaultFormID { get; set; }
	public required DataIDPath[] OtherFormIDs { get; set; }

}

namespace PMDDesktop.Requests.Species;

public sealed class SpeciesInfoResponse : ServerJsonResponse
{

	public required DataIDPath Path { get; set; }
	public required DataIDPath[] VariantIDs { get; set; }

}

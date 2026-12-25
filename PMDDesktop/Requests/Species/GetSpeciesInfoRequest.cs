namespace PMDDesktop.Requests.Species;

[ServerRequest("/api/species/get-info")]
public sealed class GetSpeciesInfoRequest : ServerRequest<SpeciesInfoResponse>
{

	[QueryParameter]
	public required DataIDPath Path { get; set; }

}

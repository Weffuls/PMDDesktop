namespace PMDDesktop.Requests.Species;

public class ListSpeciesResponse : ServerJsonResponse
{

	public required SpeciesInfoResponse[] Species { get; init; }

}

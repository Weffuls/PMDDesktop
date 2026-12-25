using PMDDesktop.Requests.Species.Forms;

namespace PMDDesktop.Requests.Species.Forms;

[ServerRequest("/api/species/forms/get-info")]
public sealed class GetSpeciesFormInfoRequest : ServerRequest<SpeciesFormInfoResponse>
{

	[QueryParameter]
	public required DataIDPath Path { get; set; }

}

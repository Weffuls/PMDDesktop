namespace PMDDesktop.Requests.Species.Variants;

[ServerRequest("/api/species/variants/get-info")]
public sealed class GetSpeciesVariantInfoRequest : ServerRequest<SpeciesVariantInfoResponse>
{

	[QueryParameter]
	public required DataIDPath Path { get; set; }

}

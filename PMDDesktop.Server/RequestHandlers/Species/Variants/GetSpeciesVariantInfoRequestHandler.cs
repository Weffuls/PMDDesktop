using PMDDesktop.Requests.Species;
using PMDDesktop.Requests.Species.Variants;
using PMDDesktop.Server.Assets.Data;
using PMDDesktop.Server.Game;
using PMDDesktop.Server.Users;

namespace PMDDesktop.Server.RequestHandlers.Species.Variants;

public class GetSpeciesVariantInfoRequestHandler : JsonRequestHandler<GetSpeciesVariantInfoRequest, SpeciesVariantInfoResponse>
{

	protected override async Task<ResponseResult<SpeciesVariantInfoResponse, ResponseResultError>> CreateResponse(GetSpeciesVariantInfoRequest request, GameServer game, User? requestingUser)
	{

		if (!CommonResponseHandlerChecks.TryGetAsset(game, request.Path, out SpeciesVariant? variant, out ResponseResultError? error))
			return new(error);

		return new(GenericResponseCreators.CreateSpeciesVariantInfoResponse(variant));

	}

}

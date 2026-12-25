using PMDDesktop.Requests.Species;
using PMDDesktop.Server.Game;
using PMDDesktop.Server.Users;

namespace PMDDesktop.Server.RequestHandlers.Species;

public class GetSpeciesInfoRequestHandler : JsonRequestHandler<GetSpeciesInfoRequest, SpeciesInfoResponse>
{

	protected override async Task<ResponseResult<SpeciesInfoResponse, ResponseResultError>> CreateResponse(GetSpeciesInfoRequest request, GameServer game, User? requestingUser)
	{

		if (!CommonResponseHandlerChecks.TryGetAsset(game, request.Path, out Assets.Data.Species? species, out ResponseResultError? error))
			return new(error);

		return new(GenericResponseCreators.CreateSpeciesInfoResponse(species));

	}

}

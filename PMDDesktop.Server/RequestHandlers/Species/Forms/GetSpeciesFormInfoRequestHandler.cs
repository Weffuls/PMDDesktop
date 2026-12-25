using PMDDesktop.Requests.Species.Forms;
using PMDDesktop.Server.Assets.Data;
using PMDDesktop.Server.Game;
using PMDDesktop.Server.Users;

namespace PMDDesktop.Server.RequestHandlers.Species.Forms;

public class GetSpeciesFormInfoRequestHandler : JsonRequestHandler<GetSpeciesFormInfoRequest, SpeciesFormInfoResponse>
{

	protected override async Task<ResponseResult<SpeciesFormInfoResponse, ResponseResultError>> CreateResponse(GetSpeciesFormInfoRequest request, GameServer game, User? requestingUser)
	{

		if (!CommonResponseHandlerChecks.TryGetAsset(game, request.Path, out SpeciesForm? form, out ResponseResultError? error))
			return new(error);

		return new(GenericResponseCreators.CreateSpeciesFormInfoResponse(form));

	}

}

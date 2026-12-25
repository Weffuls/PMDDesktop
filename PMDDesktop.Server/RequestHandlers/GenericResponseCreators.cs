using PMDDesktop.Requests.Permissions;
using PMDDesktop.Requests.Roles;
using PMDDesktop.Requests.Species;
using PMDDesktop.Requests.Species.Forms;
using PMDDesktop.Requests.Species.Variants;
using PMDDesktop.Requests.Users;
using PMDDesktop.Server.Assets.Data;
using PMDDesktop.Server.Users;
using PMDDesktop.Server.Users.Roles;

namespace PMDDesktop.Server.RequestHandlers;

internal static class GenericResponseCreators
{

	internal static UserInfoResponse CreateUserInfoResponse(User fromPOV, User ofUser)
	{

		bool canSeeLoginInfo = fromPOV.HasPermission(UserPermission.MANAGE_USERS);

		return new()
		{

			GUID = ofUser.GUID,
			DisplayName = ofUser.Name,
			HasPassword = canSeeLoginInfo ? ofUser.HasPassword() : null,
			LoginHandle = canSeeLoginInfo ? ofUser.LoginHandle : null

		};

	}

	internal static RoleInfoResponse CreateRoleInfoResponse(User fromPOV, UserRole ofRole)
	{

		bool canSeePermissionInfo = fromPOV.HasPermission(UserPermission.MANAGE_USERS);

		Dictionary<DataID, bool?>? permissions;

		if (canSeePermissionInfo)
		{

			permissions = [];
			foreach (UserPermission permission in UserPermission.ALL)
				permissions.Add(permission.DataName, ofRole.GetPermission(permission));

		}
		else
		{

			permissions = null;

		}

		return new()
		{

			DisplayName = ofRole.Name,
			GUID = ofRole.GUID,
			Permissions = permissions,
			IndexInRoleOrder = ofRole.GetCurrentOrderIndex(),
			IsDefaultRole = ofRole.IsDefaultRole

		};

	}

	internal static PermissionInfoResponse CreatePermissionInfoResponse(UserPermission ofPermission)
	{

		return new()
		{
			DataName = ofPermission.DataName,
			FriendlyDescription = ofPermission.FriendlyDescription,
			FriendlyName = ofPermission.FriendlyName
		};

	}

	internal static SpeciesInfoResponse CreateSpeciesInfoResponse(Assets.Data.Species ofSpecies)
	{

		return new()
		{
			Path = ofSpecies.Path,
			VariantIDs = [.. ofSpecies.GetVariants().Select(variant => variant.Path)],
		};

	}

	internal static SpeciesVariantInfoResponse CreateSpeciesVariantInfoResponse(SpeciesVariant ofVariant)
	{

		return new()
		{
			Path = ofVariant.Path,
			SpeciesPath = ofVariant.Species.Location,
			DefaultFormID = ofVariant.DefaultForm.Location,
			OtherFormIDs = [.. ofVariant.OtherForms.Select(refer => refer.Location)]
		};

	}

	internal static SpeciesFormInfoResponse CreateSpeciesFormInfoResponse(SpeciesForm ofForm)
	{

		return new()
		{
			Path = ofForm.Path,
			BattleStats = ofForm.Stats,
			Types = [.. ofForm.Types.Select(refer => refer.Location)]
		};

	}

}

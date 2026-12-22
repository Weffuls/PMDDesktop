using System.Text.Json.Serialization;

namespace PMDDesktop.Server.Assets;

public abstract class Asset
{

	[JsonConstructor]
	internal Asset(DataIDPath location)
	{
		Path = location;
	}

	[JsonIgnore]
	public DataIDPath Path { get; internal set; }

	/// <summary>
	/// The AssetManager this Asset belongs to. Can be null if not yet assigned to an AssetManager.
	/// </summary>
	/// <remarks>
	/// To avoid entering an invalid state, do not interchange Assets between AssetManagers.
	/// </remarks>
	[JsonIgnore]
	public AssetManager? Manager { get; internal set; }

	public override string ToString()
	{
		return $"[Asset:{GetType().Name}:{Path}]";
	}

	/// <summary>
	/// <para>This function should be used to solve for complicated asset relationships during runtime.</para>
	/// <para>You can expect it to be called with every asset in the same manager except for itself; and if those assets relate to your asset in any way, you should add them to arrays/lists during this time to save from having to iterate over the <see cref="AssetManager"/> later.</para>
	/// <para>It's called once for every existing asset when you're added to a manager, and once for every asset added after that.</para>
	/// </summary>
	/// <param name="asset">A new/existing asset you need to check for a relationship with.</param>
	internal virtual void CheckAndAddRelationship(Asset asset)
	{

	}

	/// <summary>
	/// <para>This function should be used to solve for complicated asset relationships during runtime.</para>
	/// <para>It's called whenever you should remove a relationship with an asset, like if it was removed from the <see cref="AssetManager"/></para>
	/// </summary>
	/// <param name="asset">A new/existing asset you need to check for a relationship with.</param>
	/// <remarks>The <see cref="AssetManager"/> doesn't support removing assets yet... but I'm planning on adding it in the near future... so be sure to implement this.</remarks>
	internal virtual void CheckAndRemoveRelationship(Asset asset)
	{

	}

}

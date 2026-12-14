using PMDDesktop.Client.Engine.UI;

internal class ParentLock
{

	internal ParentLock(IElementParent creator, UIElement lockedElement)
	{
		LockCreator = creator;
		LockedElement = lockedElement;
	}

	public IElementParent LockCreator { get; init; }
	public UIElement LockedElement { get; init; }
	public bool IsLocked { get; private set; }

	public void Release()
	{
		LockedElement.ParentChanged -= LockError;
		IsLocked = false;
	}

	public void Lock()
	{
		LockedElement.ParentChanged += LockError;
		IsLocked = true;
	}

	void LockError(IElementParent? newParent)
	{
		throw new OperationCanceledException($"{LockCreator} has a {nameof(ParentLock)} on {LockedElement}, so it cannot be reparented to {newParent}");
	}

}

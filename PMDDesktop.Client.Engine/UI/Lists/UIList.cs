using System.Collections;
using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI.Lists;

public abstract class UIList : UIElement, IElementParent, IList<UIElement>
{

	public event Action<UIElement>? ChildAdded;
	public event Action<UIElement>? ChildRemoved;
	public event Action? OnListUpdated;

	public int Count => locks.Count;
	public bool IsReadOnly => false;
	private List<ParentLock> locks = [];

	public IEnumerable<UIElement> GetChildren()
	{
		return locks.Select(parentLock => parentLock.LockedElement);
	}

	protected override void RenderSelf(Renderer renderer)
	{

		foreach (UIElement child in this)
		{
			child.Render();
		}

	}

	#region List Implementation

	public UIElement this[int index] { get => locks[index].LockedElement; set => throw new NotImplementedException(); }

	public void Add(UIElement item)
	{
		locks.Add(AddParentLock(item));
		OnListUpdated?.Invoke();
	}

	public void Clear()
	{
		// Bail early so we don't call OnListUpdated.
		if (locks.Count == 0)
			return;

		foreach (ParentLock parentLock in locks)
			RemoveParentLock(parentLock);
		locks.Clear();

		OnListUpdated?.Invoke();
	}

	public bool Contains(UIElement item)
	{
		return GetChildren().Contains(item);
	}

	public void CopyTo(UIElement[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public IEnumerator<UIElement> GetEnumerator()
	{
		return GetChildren().GetEnumerator();
	}

	public int IndexOf(UIElement item)
	{
		for (int index = 0; index < locks.Count; ++index)
			if (locks[index].LockedElement == item)
				return index;
		return -1;
	}

	public void Insert(int index, UIElement item)
	{
		OnListUpdated?.Invoke();
		throw new NotImplementedException();
	}

	public bool Remove(UIElement item)
	{
		OnListUpdated?.Invoke();
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		OnListUpdated?.Invoke();
		throw new NotImplementedException();
	}

	#endregion List Implementation

	#region Lock Management

	private void RemoveParentLock(ParentLock parentLock)
	{

		parentLock.Release();
		parentLock.LockedElement.Parent = null;

		ChildRemoved?.Invoke(parentLock.LockedElement);

		return;

	}

	private ParentLock AddParentLock(UIElement element)
	{

		if (element.Parent is not null)
			throw new InvalidOperationException($"{element} is already parented to {element.Parent}, and cannot be parented to {this} without first being unparented.");

		ParentLock parentLock = new(this, element);

		element.Parent = this;
		parentLock.Lock();

		ChildAdded?.Invoke(element);

		return parentLock;

	}

	#endregion Lock Management

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}

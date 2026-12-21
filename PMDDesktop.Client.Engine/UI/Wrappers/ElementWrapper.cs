using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI.Wrappers;

public abstract class Wrapper : UIElement, IElementParent
{

	public UIElement ContainedElement { get => parentLock.LockedElement; set => SetNewContainedElement(value); }
	private ParentLock parentLock;

	public Wrapper(UIElement initalElement)
	{

		ContainedElement = initalElement;

		initalElement.Parent = this;

		Resized += OnResized;

		if (parentLock is null)
			throw new Exception($"{nameof(ParentLock)} should not be null after creating {this}");

		UpdatePreferredSize();

	}

	private void OnResized()
	{
		ResizeChild();
	}

	private void ResizeChild()
	{
		UpdateContainedRect();
	}

	protected override void RenderSelf(Renderer renderer)
	{

		ContainedElement.Render();

	}

	private void SetNewContainedElement(UIElement element)
	{
		if (parentLock != null)
		{
			parentLock.Release();
			element.Parent = null;
			element.PreferredSizeChanged -= UpdatePreferredSize;
		}

		element.Parent = this;
		parentLock = new(this, element);
		parentLock.Lock();
		UpdateContainedRect();
		element.PreferredSizeChanged += UpdatePreferredSize;
	}

	IEnumerable<UIElement> IElementParent.GetChildren()
	{
		if (ContainedElement is not null)
			yield return ContainedElement;
	}

	protected void UpdateContainedRect()
	{
		ContainedElement.Rect = CalculateContainedRect();
	}

	protected void UpdatePreferredSize()
	{
		PreferredSize = CalculatePreferredSize();
	}

	protected abstract FRect CalculateContainedRect();
	protected abstract Point CalculatePreferredSize();

}

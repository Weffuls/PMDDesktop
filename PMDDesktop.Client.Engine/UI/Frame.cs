using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI;

public class Frame : UIElement, IElementParent
{

	public static readonly int padding = 2;

	public UIElement ContainedElement { get => parentLock.LockedElement; set => SetNewContainedElement(value); }
	private ParentLock parentLock;

	public Frame(UIElement initalElement)
	{

		ContainedElement = initalElement;

		initalElement?.Parent = this;

		Resized += OnResized;

		if (parentLock is null)
			throw new Exception($"{nameof(ParentLock)} should not be null after creating {this}");

	}

	private void OnResized()
	{
		ResizeChild();
	}

	private void ResizeChild()
	{
		ContainedElement?.Rect = CalculatedContainedSize();
	}

	protected override void RenderSelf(Renderer renderer)
	{

		renderer.DrawColor = Color.Blue;
		renderer.RenderRect((FRect)GetWindowRelativeRect());

		ContainedElement?.Render();

	}

	private void SetNewContainedElement(UIElement element)
	{
		if (parentLock != null)
		{
			parentLock.Release();
			element.Parent = null;
			element.PreferredSizeChanged -= CalculatePreferredSize;
		}

		element.Parent = this;
		parentLock = new(this, element);
		parentLock.Lock();
		element.Rect = CalculatedContainedSize();
		element.PreferredSizeChanged += CalculatePreferredSize;

	}

	IEnumerable<UIElement> IElementParent.GetChildren()
	{
		if (ContainedElement is not null)
			yield return ContainedElement;
	}

	private Rect CalculatedContainedSize()
	{
		return new Rect(Point.One * padding, Rect.Size - Point.One * padding * 2);
	}

	protected void CalculatePreferredSize()
	{

		Point contained = ContainedElement?.PreferredSize ?? Point.One;
		PreferredSize = new(contained.X + padding * 2, contained.Y * padding * 2);

	}

}

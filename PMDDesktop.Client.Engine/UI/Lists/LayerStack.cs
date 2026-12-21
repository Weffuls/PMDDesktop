using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI.Lists;

public class LayerStack : UIList
{

	public LayerStack() : base()
	{

		ChildAdded += OnChildAdded;
		ChildRemoved += OnChildRemoved;
		Resized += UpdateElementSizes;

	}

	private void OnChildRemoved(UIElement element)
	{
		CalculatePreferredSize();
		element.PreferredSizeChanged -= CalculatePreferredSize;
	}

	private void OnChildAdded(UIElement element)
	{
		CalculatePreferredSize();
		SetElementSize(element);
		element.PreferredSizeChanged += CalculatePreferredSize;
	}

	private void UpdateElementSizes()
	{
		foreach (UIElement element in this)
			SetElementSize(element);
	}

	private void SetElementSize(UIElement element)
	{
		element.Rect = new(FPoint.Zero, Rect.Size);
	}

	private void CalculatePreferredSize()
	{

		int maxX = 0;
		int maxY = 0;

		foreach (UIElement child in this)
		{
			Point point = child.PreferredSize;
			maxX = Math.Max(maxX, point.X);
			maxY = Math.Max(maxY, point.Y);
		}

		PreferredSize = new(maxX, maxY);

	}

}

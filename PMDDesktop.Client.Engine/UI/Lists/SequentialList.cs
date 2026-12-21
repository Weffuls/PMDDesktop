using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI.Lists;

public class SequentialList : UIList
{

	public bool Horizontal
	{
		get;
		set
		{
			if (field == value)
				return;

			field = value;
			UpdateElementSizes();
		}
	} = false;

	public int Spacing
	{
		get;
		set
		{
			if (field == value)
				return;

			field = value;
			UpdateElementSizes();
		}
	} = 1;

	public SequentialList() : base()
	{

		Resized += OnResized;
		ChildAdded += OnChildAdded;
		ChildRemoved += OnChildRemoved;
		ListUpdated += OnListUpdated;

	}

	private void OnResized()
	{
		UpdateElementSizes();
	}

	private void OnListUpdated()
	{
		CalculatePreferredSize();
		UpdateElementSizes();
	}

	private void OnChildRemoved(UIElement element)
	{
		element.PreferredSizeChanged -= OnPreferredSizeChanged;
	}

	private void OnChildAdded(UIElement element)
	{
		element.PreferredSizeChanged += OnPreferredSizeChanged;
	}

	private void OnPreferredSizeChanged()
	{
		if (!CalculatePreferredSize())
			UpdateElementSizes();
	}

	private void UpdateElementSizes()
	{

		float currentPosition = 0;

		foreach (UIElement element in this)
		{

			FPoint start = Horizontal ? new(currentPosition, 0) : new(0, currentPosition);

			FPoint size = Horizontal ? new(element.PreferredSize.X, Rect.H) : new(Rect.W, element.PreferredSize.Y);

			element.Rect = new FRect(start, size);

			float finalAxisSize = Horizontal ? size.X : size.Y;
			currentPosition += finalAxisSize + Spacing;

		}

	}

	private bool CalculatePreferredSize()
	{

		FRect earlyRect = Rect;

		int maxX = 0;
		int maxY = 0;
		int totalX = -Spacing;
		int totalY = -Spacing;

		foreach (UIElement child in this)
		{

			Point point = child.PreferredSize;

			maxX = Math.Max(maxX, point.X);
			maxY = Math.Max(maxY, point.Y);

			totalX += child.PreferredSize.X + Spacing;
			totalY += child.PreferredSize.Y + Spacing;

		}

		if (totalX < 0)
			totalX = 0;
		if (totalY < 0)
			totalY = 0;

		PreferredSize = Horizontal ? new(totalX, maxY) : new(maxX, totalY);

		return earlyRect != Rect; // True if we got resized because of this.

	}

}

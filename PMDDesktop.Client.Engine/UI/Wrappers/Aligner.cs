using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI.Wrappers;

public class Aligner(UIElement initalElement, Aligner.HorizontalAlignment horizontal = Aligner.HorizontalAlignment.Center, Aligner.VerticalAlignment vertical = Aligner.VerticalAlignment.Center) : Wrapper(initalElement)
{

	public enum HorizontalAlignment { Left, Center, Right, Stretch }
	public enum VerticalAlignment { Top, Center, Bottom, Stretch }

	public HorizontalAlignment Horizontal { get; set; } = horizontal;
	public VerticalAlignment Vertical { get; set; } = vertical;

	protected override FRect CalculateContainedRect()
	{

		FPoint size = new(
			Math.Min(ContainedElement.PreferredSize.X, Rect.W),
			Math.Min(ContainedElement.PreferredSize.Y, Rect.H)
		);

		FPoint start = FPoint.Zero;

		switch (Horizontal)
		{
			case HorizontalAlignment.Left:
				break;
			case HorizontalAlignment.Center:
				start.X = (Rect.W - size.X) / 2;
				break;
			case HorizontalAlignment.Right:
				start.X = Rect.W - size.X;
				break;
			case HorizontalAlignment.Stretch:
				size.X = Rect.W;
				break;
		}

		switch (Vertical)
		{
			case VerticalAlignment.Top:
				break;
			case VerticalAlignment.Center:
				start.Y = (Rect.H - size.Y) / 2;
				break;
			case VerticalAlignment.Bottom:
				start.Y = Rect.H - size.Y;
				break;
			case VerticalAlignment.Stretch:
				size.Y = Rect.H;
				break;
		}

		return new FRect(start, size);

	}

	protected override Point CalculatePreferredSize()
	{
		return ContainedElement.PreferredSize;
	}

}

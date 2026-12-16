using CSDL.Video;

namespace PMDDesktop.Client.Engine.UI.Wrappers;

public class Frame(UIElement initalElement) : Wrapper(initalElement)
{
	protected override Rect CalculateContainedRect()
	{
		return new Rect(Point.One, Rect.Size - Point.One * 2);
	}

	protected override Point CalculatePreferredSize()
	{
		Point contained = ContainedElement.PreferredSize;
		return new(contained.X + 2, contained.Y + 2);
	}

	protected override void RenderSelf(Renderer renderer)
	{

		renderer.DrawColor = Color.Blue;
		renderer.RenderRect((FRect)GetWindowRelativeRect());

		base.RenderSelf(renderer);

	}

}
